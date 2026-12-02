# Tasks

## 1. Preparar pruebas de integración

- [x] 1.1 Crear `PlatformService.Tests/PlatformService.Tests.csproj` con xUnit, `Microsoft.AspNetCore.Mvc.Testing`, referencias de test aprobadas y referencia al proyecto de servicio; verificar que `dotnet test` descubre el proyecto.
- [x] 1.2 Preparar `WebApplicationFactory` para el servicio y un mecanismo de reemplazo de dependencias en pruebas; verificar que una prueba de arranque inicia la aplicación sin errores.

## 2. Implementar slices de lectura y contratos

- [x] 2.1 Convertir `PlatformCreateDto` y `PlatformReadDto` en records inmutables manteniendo los miembros JSON y los campos requeridos; verificar serialización y deserialización con pruebas.
- [x] 2.2 Implementar `PlatformService/Features/Platforms/ListPlatforms/Endpoint.cs` y `PlatformService/Features/Platforms/GetPlatformById/Endpoint.cs` con TypedResults y el repositorio asíncrono que acepta `CancellationToken`; verificar con pruebas `200 OK`, lista vacía, lectura por id y `404 Not Found`.
- [x] 2.3 Registrar los endpoints de lectura en `Program.cs`; verificar que `GET /Api/Platforms` y `GET /Api/Platforms/{id}` responden desde `WebApplicationFactory`.

## 3. Implementar creación sin integración de comandos

- [x] 3.1 Retirar del controlador la inyección, el `using` y la llamada a `ICommandDataClient`; verificar que el tipo ya no se referencia y que el servicio compila.
- [x] 3.2 Implementar `PlatformService/Features/Platforms/CreatePlatform/Endpoint.cs` con validación del cuerpo, TypedResults y `201 Created` nombrado `GetPlatformById`; verificar cuerpo incompleto/mal formado (`400`), respuesta exitosa (`201`), payload y cabecera `Location`.
- [x] 3.3 Verificar con una prueba de integración que la creación guarda y responde correctamente sin registrar ni requerir un cliente de comandos.
- [x] 3.4 Registrar el endpoint POST en `Program.cs`; verificar la creación completa a través de `WebApplicationFactory`.

## 4. Retirar MVC y validar integración final

- [x] 4.1 Retirar `PlatformsController` y `AddControllers()` una vez mapeados y probados los tres endpoints; verificar que las pruebas no dependen de MVC.
- [x] 4.2 Ejecutar `dotnet build` y `dotnet test`; verificar que ambos finalizan sin advertencias ni errores.
