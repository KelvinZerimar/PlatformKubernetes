# Design

## Context

Consulta [proposal.md](./proposal.md) para la motivación y [specs/platforms-api/spec.md](./specs/platforms-api/spec.md) para el contrato. El proyecto es ASP.NET Core .NET 10; `Program.cs` registra MVC pero no ejecuta `MapControllers()`. Las acciones actuales usan `IPlatformRepo`, AutoMapper y DTOs mutables. `ICommandDataClient` solo aparece como referencia en el controlador: no hay implementación ni registro en el workspace. Tampoco existe un proyecto de pruebas.

## Goals / Non-Goals

**Goals:**
- Mapear las tres rutas del contrato desde slices verticales y usar `TypedResults`.
- Mantener nombres JSON y miembros requeridos de los DTOs, convirtiéndolos a records inmutables.
- Eliminar la inyección y el envío al servicio de comandos; la API no dependerá de `ICommandDataClient`.
- Añadir pruebas de integración con `WebApplicationFactory`; el usuario autorizó incorporar los paquetes NuGet necesarios para pruebas.

**Non-Goals:**
- Cambiar persistencia, semántica de validación o contrato HTTP definido en la especificación.
- Diseñar una integración de reemplazo con el servicio de comandos.
- Añadir paquetes NuGet de producción.

## Decisions

### Organización en slices

Crear un endpoint por caso de uso:

- `PlatformService/Features/Platforms/ListPlatforms/Endpoint.cs`
- `PlatformService/Features/Platforms/GetPlatformById/Endpoint.cs`
- `PlatformService/Features/Platforms/CreatePlatform/Endpoint.cs`

Registrar sus mapeos desde `PlatformService/Program.cs` y retirar `PlatformService/Controllers/PlatformsController.cs` junto con `AddControllers()`. Mantener los contratos de plataformas en `PlatformService/Dtos/PlatformCreateDto.cs` y `PlatformService/Dtos/PlatformReadDto.cs`, convirtiéndolos a records sin cambiar miembros ni nombres serializados; actualizar `PlatformService/Profiles/Platformsprofile.cs` si el mapeo lo requiere. Esta opción mantiene un contrato compartido entre los slices de lectura y creación sin duplicar DTOs.

### Contratos HTTP y resultados tipados

| Método y ruta | Request | Response | Códigos |
|---|---|---|---|
| `GET /Api/Platforms` | Ninguno | Colección de `PlatformReadDto` | `200` |
| `GET /Api/Platforms/{id}` | `id: int` en ruta | `PlatformReadDto` | `200`, `404` |
| `POST /Api/Platforms` | Cuerpo JSON `PlatformCreateDto` | `PlatformReadDto` | `201` con `Location`; `400` por cuerpo inválido/incompleto |

Cada handler declarará su unión concreta de `TypedResults` para respuestas OpenAPI tipadas. Nombrar la ruta GET por id `GetPlatformById` y usarla al generar la ubicación de la respuesta de creación. No se añadirán respuestas `409` o `422`: no forman parte del contrato actual.

### Persistencia

Reutilizar `IPlatformRepo` y el perfil AutoMapper existentes, adaptando sus operaciones de lectura y guardado a métodos asíncronos que acepten `CancellationToken`, de acuerdo con las convenciones del proyecto. La creación guardará la entidad, mapeará el DTO de respuesta y responderá `201`; no inyectará ni invocará `ICommandDataClient`. Esta decisión elimina el acoplamiento a una dependencia que no está implementada en el workspace, conforme a la instrucción del usuario.

### Pruebas

Crear `PlatformService.Tests/PlatformService.Tests.csproj` con xUnit y `Microsoft.AspNetCore.Mvc.Testing`, referencias aprobadas por el usuario, y pruebas `WebApplicationFactory` para los códigos, payloads, `Location`, validación y creación sin dependencia del cliente de comandos. Mantener el proyecto sin dependencias de testing en el proyecto de producción.

## Risks / Trade-offs

- [Rutas actualmente no mapeadas] → La migración hará accesibles rutas declaradas pero antes inactivas; las pruebas verificarán la ruta y los códigos previstos.
- [Se elimina el envío al servicio de comandos] → La creación ya no propagará plataformas a ese servicio; documentar y probar que la API no requiere esa dependencia.
- [Conversión de DTOs a records puede alterar binding o serialización] → Conservar nombres y miembros requeridos y comprobar request/response JSON con pruebas de integración.

## Migration Plan

1. Añadir las dependencias de pruebas autorizadas.
2. Añadir contracts y slices Minimal API, y mapearlos en el arranque.
3. Verificar pruebas de integración, `dotnet build` y `dotnet test`.
4. Retirar el controlador y el registro MVC. Si falla la verificación, revertir esos cambios de migración antes de desplegar; no cambiar datos persistidos.
