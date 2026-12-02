# PlatformService Dockerfile Design

## Intent and scope

Add a Dockerfile for the standalone ASP.NET Core .NET 10 service so it can be built and run as a container. Keep the Dockerfile in `PlatformService` and use that directory as the build context.

## Approaches

- **Multistage .NET 10 SDK/runtime images (selected):** publish in the SDK image and run the published output in the smaller ASP.NET runtime image.
- **Single-stage SDK image:** simpler, but carries the SDK in the final image without benefit for this service.
- **Repository-root build context:** useful for shared project dependencies, but none are needed by `PlatformService`.

## Design and constraints

Listen on container port 8080. Keep this change limited to the service Dockerfile; compose files, Kubernetes manifests, and application behavior are out of scope.

## Remaining implementation choices

Use the standard .NET container build/publish flow and preserve the project's current .NET 10 target.
