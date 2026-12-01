---
title: "1 · Containers"
module: M1
minutes: 300
---

# 1 · Containers: package the gateway once, run it anywhere

**English** · [Español](../es/01-containers.md)

## Warm-up (from Course 1 and Module 0)

1. Which port does the gateway listen on inside a container, and which endpoint says "I'm alive"?
2. What is the first thing you do in every study session?

<details><summary>Answers</summary>

1. 8080 (the .NET 10 container default). `/healthz` (this course's gateway) or `/health/live` (the Course 1 gateway).
2. `course review`, then the warm-up.

</details>

## Why this matters

"It works on my machine" stops being a joke when the gateway runs on many machines. A **container image** is a sealed box holding your compiled app, the .NET runtime and the OS files it needs, so the gateway behaves the same on your laptop, in CI and in the cluster. Every later module (Compose, Kubernetes, Helm, CI) moves this same image around.

## Concepts

- **Image**: a read-only template, made of stacked **layers** (one per Dockerfile instruction that changes files). **Container**: a running process started from an image, with its own filesystem view and network.
- **Dockerfile**: the recipe. `FROM` picks a base image, `COPY` adds files, `RUN` executes a build step, and `ENTRYPOINT` sets what runs.
- **Build cache**: Docker reuses a layer if its instruction *and everything before it* are unchanged. So copy the project file and restore packages *before* copying the source code: a code edit then reuses the slow `dotnet restore` layer.
- **Multi-stage build**: build in a big SDK image, then copy only the published output into a small runtime image. The compiler never ships.
- **Chiseled images** (Ubuntu "chiseled" .NET images): a runtime image with no shell and no package manager, running as a non-root user (UID 1654) by default. They are smaller and have far fewer CVEs (known vulnerabilities).
- **Registry, tag, digest**: a registry stores images. A **tag** (`:1.3`) is a movable label. A **digest** (`@sha256:…`) is the hash of the content and can never point to anything else.

```mermaid
flowchart LR
  subgraph build["stage 1: sdk:10.0 (≈900 MB)"]
    A[COPY *.csproj] --> B[RUN dotnet restore] --> C[COPY src] --> D[RUN dotnet publish]
  end
  subgraph final["stage 2: aspnet:10.0-noble-chiseled (≈120 MB)"]
    E[COPY --from=build /app] --> F[USER app · ENTRYPOINT]
  end
  D --> E
```

<a id="lab-11"></a>

## Lab 1.1: your first image (1.5 h) ★

**Worked example.** Here is a complete Dockerfile for a *different* tiny ASP.NET app. Read every line. Your lab has the same shape.

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0-noble
WORKDIR /src
COPY . .
RUN dotnet publish Hello/Hello.csproj -c Release -o /app
WORKDIR /app
ENTRYPOINT ["dotnet", "Hello.dll"]
```

**Your turn:** `course start 1.1`, then complete `workspace/1.1/Dockerfile` (the build context is `gateway/`).

- **Predict:** about how big will this image be? Write a number down, then check with `docker images`.
- `course check 1.1` builds the image, runs it and calls `/healthz` and the chat endpoint.

<a id="lab-12"></a>

## Lab 1.2: slim and harden it (2 h) ★ gate

Turn the 1.1 image into a production image: two stages, restore in its own layer, a chiseled runtime, non-root, and a `.dockerignore` that keeps `bin/` and `obj/` out of the build context.

- **Predict:** you change one line in `Program.cs` and rebuild. Which steps run again, and which come from the cache?
- The checker also runs **hadolint** (a Dockerfile linter) and **Trivy** (a vulnerability scanner), and fails on HIGH or CRITICAL CVEs that have a fix available. Read their output: they explain *why* each rule exists.

<a id="lab-13"></a>

## Lab 1.3: registries, tags and digests (1 h) ★

The course runs a local registry at `localhost:5001`. Push `1.3.0`, then `1.3.1`, and move the tag `1.3` from one to the other. Then answer, *in a file the checker reads*, what `1.3` and the digest of `1.3.0` point to now.

- **Predict:** after you move `1.3`, does a server that pulled `ai-gateway:1.3` yesterday run the new code?
- **Rule for the rest of the course:** deploy by digest (or by an immutable version tag). Never deploy `latest`.

<a id="lab-14"></a>

## Lab 1.4: break-fix, a container that will not start (0.5 h) ★

The image builds but the container exits at once. Use the evidence, in this order: `docker ps -a` (exit code), then `docker logs`, then `docker inspect` (Entrypoint, Env, ExposedPorts). Then write `diagnosis.md`: *symptom → evidence → cause → fix*. There are two faults.

## Retrieval check

1. Why is `COPY *.csproj` followed by `RUN dotnet restore` placed *before* `COPY . .`?
2. What two things does a multi-stage build remove from the final image?
3. Name two properties of a chiseled image that improve security.
4. A tag and a digest both identify an image. Which one can change, and why does that matter for deploys?
5. A container exits with code 139, and another with 0 right after starting. Which `docker` commands do you reach for first?
6. Why does a `.dockerignore` make builds both faster and safer?

<details><summary>Answers</summary>

1. So the slow restore layer is cached and only re-runs when the project or package versions change, not on every code edit.
2. The SDK/compiler (hundreds of MB) and the intermediate build files.
3. No shell or package manager (less to exploit), non-root by default, and fewer packages, so fewer CVEs.
4. A tag can be moved to another image; a digest is the content hash and cannot. Deploying a tag means "whatever it points to now", so two nodes may run different code.
5. `docker ps -a` for the exit code, then `docker logs <name>`, then `docker inspect`.
6. It shrinks the context sent to the builder (faster), and keeps secrets, `.git`, `bin/obj` and local settings out of the image (safer).

</details>

## Flashcards for this module

`course review` adds them automatically: Dockerfile layer caching, multi-stage builds, chiseled images, tag vs digest, exit codes, `.dockerignore`.

**Further reading (short):** [Docker build best practices](https://docs.docker.com/build/building/best-practices/) · [.NET container images](https://learn.microsoft.com/dotnet/core/docker/container-images)
