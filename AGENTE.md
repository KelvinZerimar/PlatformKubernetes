# Project Guidelines - .NET 10 Minimal API (Vertical Slices)

## Tech Stack & Language
- **Runtime & Language:** .NET 10, C# 12 (nullable reference types enabled, implicit usings enabled).
- **API Style:** ASP.NET Core Minimal APIs. Do NOT use MVC Controllers.
- **Architecture:** Vertical Slice Architecture organized by feature (`src/Features/<Domain>/<FeatureName>/`).

## Coding Standards
- **Vertical Slice Isolation:** Keep endpoint mapping, request/response records, validation, and handler logic together inside the feature folder. Never share domain models across slices unless explicitly promoted to `Shared/`.
- **Endpoint Contracts:** Always return `TypedResults` (e.g., `Results<Ok<Response>, NotFound, ValidationProblem>`) instead of `IResult` to preserve compile-time type safety and OpenAPI metadata.
- **Immutability & Modern C#:** Prefer `record` for DTOs/commands/queries, primary constructors for dependency injection, and pattern matching.
- **Async:** Always propagate `CancellationToken` through endpoints, handlers, and database calls.
- **Error Handling:** Use `ProblemDetails` (RFC 9457) for HTTP error responses.

## Verification Commands
Before marking any task complete, verify changes via terminal:
- Build: `dotnet build --no-incremental`
- Test: `dotnet test`
