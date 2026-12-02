# Proposal

## Why

`PlatformsController` mantiene acciones MVC aunque las convenciones del proyecto establecen Minimal APIs y slices verticales. Además, `Program.cs` no llama a `MapControllers`, por lo que las rutas declaradas no se exponen actualmente; migrarlas permitirá usar la API prevista sin cambiar el contrato HTTP definido por el controlador.

## What Changes

- Exponer como endpoints Minimal API las tres acciones de plataformas: listar, obtener por id y crear.
- Conservar métodos, rutas, formatos de respuesta y códigos HTTP existentes, incluida la respuesta `201 Created` con ubicación al recurso creado.
- Retirar el controlador y el registro MVC que deje de ser necesario, manteniendo el acceso al repositorio y el mapeo DTO. Eliminar toda referencia a `ICommandDataClient` y el envío al servicio de comandos, cuya implementación no existe en el workspace y que el usuario indicó retirar.

## Fuera de alcance

- Cambiar rutas, payloads, reglas de validación o códigos de respuesta.
- Modificar persistencia, modelos de dominio o añadir una integración de reemplazo con el servicio de comandos.
- Cambiar los nombres JSON o miembros requeridos de los DTOs existentes; su conversión a records mantendrá el contrato actual.
- Añadir paquetes NuGet de producción o nuevas capacidades de negocio. Se autorizan únicamente las dependencias necesarias para el proyecto de pruebas de integración.

## Capabilities

### New Capabilities

- `platforms-api`: endpoints HTTP para listar plataformas, consultar una por id y crearla, siguiendo el contrato definido en el controlador actual.

### Modified Capabilities

Ninguna.

## Impact

- Slices nuevos de plataformas bajo `PlatformService/Features/` (el proyecto inspeccionado aún no contiene esa estructura).
- `PlatformService/Program.cs`, `PlatformService/Controllers/PlatformsController.cs`, `PlatformService/Dtos/PlatformCreateDto.cs`, `PlatformService/Dtos/PlatformReadDto.cs` y `PlatformService/Profiles/Platformsprofile.cs`.
- El contrato de rutas declarado es `Api/Platforms` y `Api/Platforms/{id}`; no hay `MapControllers()` en el arranque actual.
- No se identificaron en el workspace una implementación ni un registro de `ICommandDataClient`; se eliminarán su inyección y llamada del controlador.
