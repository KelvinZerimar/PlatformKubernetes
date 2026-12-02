# AutoMapper Integration Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Enable the existing AutoMapper profile in PlatformService.

**Architecture:** Add the AutoMapper package to PlatformService and register the existing profile in the service container. Leave DTOs, mappings, and controller behavior unchanged.

**Tech Stack:** .NET 10, ASP.NET Core, AutoMapper.

**Spec:** Chat-approved design: add AutoMapper and register `PlatformsProfile`.

## Global Constraints

- Target framework remains `net10.0`.
- Do not change existing mappings, DTOs, or controllers.
- Use the `AutoMapper` package's service registration API; do not add the obsolete DI extension package.

## Review Focus

- Package/API compatibility with `net10.0`: verify with restore and build.
- Profile discovery and registration at startup: verify the service registration compiles and the application starts.

---

### Task 1: Install and register AutoMapper

**Files:**
- Modify: `PlatformService/PlatformService.csproj`
- Modify: `PlatformService/Program.cs`

**Interfaces:**
- Consumes: `PlatformsService.Profiles.PlatformsProfile`
- Produces: AutoMapper registered in `IServiceCollection`, scanning the assembly containing `PlatformsProfile`.

- [x] Add the `AutoMapper` package to `PlatformService.csproj`.
- [x] Register the profile in `Program.cs` with `builder.Services.AddAutoMapper(cfg => cfg.AddMaps(typeof(PlatformsProfile)));`.
- [x] Run `dotnet restore PlatformService/PlatformService.csproj` and `dotnet build PlatformService/PlatformService.csproj`; both must complete successfully.
- [x] Start the service in Development and confirm startup succeeds, demonstrating the profile is discoverable.
