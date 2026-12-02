# PlatformService Dockerfile Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Add a multistage Dockerfile that builds and runs PlatformService on .NET 10.

**Architecture:** Keep the Dockerfile in `PlatformService` and build with that folder as the context. Publish with the .NET 10 SDK image, then run the output in the ASP.NET 10 runtime image, listening on port 8080.

**Tech Stack:** Docker, .NET 10, ASP.NET Core.

**Spec:** `docs/superpowers/specs/2026-12-02-platformservice-dockerfile-design.md`

## Global Constraints

- Preserve the project's .NET 10 target.
- Listen on container port 8080.
- Keep this change limited to the service Dockerfile; compose files, Kubernetes manifests, and application behavior are out of scope.

## Review Focus

- Build context must contain the project and source files: run the Docker build from the repository root with `PlatformService` as context.
- SDK and runtime stages must both target .NET 10: successful image build validates framework compatibility.
- Published entry point must be present in the final image: start the image and verify the service responds.
- Container port must be reachable from the host on 8080: map port 8080 and send an HTTP request.
- The runtime image should not need the SDK: confirm the final stage uses the ASP.NET runtime image.

---

### Task 1: Add and verify the PlatformService Dockerfile

**Files:**
- Create: `PlatformService/Dockerfile`

**Interfaces:**
- Consumes: `PlatformService/PlatformService.csproj` and the `PlatformService` build context.
- Produces: a runnable ASP.NET Core image listening on port 8080.

- [ ] **Step 1: Add a multistage Dockerfile**

  Restore, build, and publish `PlatformService.csproj` using the .NET 10 SDK image. Copy the publish output into the .NET 10 ASP.NET runtime image, configure the application to listen on port 8080, expose that port, and run the published service.

- [ ] **Step 2: Build the image**

  Run from the repository root:

  ```powershell
  docker build -f .\PlatformService\Dockerfile -t platformservice:local .\PlatformService
  ```

  Expected: build succeeds and the final stage is based on the ASP.NET runtime image.

- [ ] **Step 3: Run a container smoke check**

  Run the image with host port 8080 mapped to container port 8080 and verify `http://localhost:8080/Api/Platforms` responds. Stop and remove the test container afterward.

  Expected: the service starts and the endpoint returns an HTTP response.
