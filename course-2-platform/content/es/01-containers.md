---
title: "1 · Contenedores"
module: M1
minutes: 300
---

# 1 · Contenedores: empaqueta el gateway una vez, córrelo en cualquier lugar

[English](../en/01-containers.md) · **Español**

## Calentamiento (del Curso 1 y del Módulo 0)

1. ¿En qué puerto escucha el gateway dentro de un contenedor, y qué endpoint dice "estoy vivo"?
2. ¿Qué es lo primero que haces en cada sesión de estudio?

<details><summary>Respuestas</summary>

1. 8080 (el valor por defecto de los contenedores de .NET 10). `/healthz` (el gateway de este curso) o `/health/live` (el del Curso 1).
2. `course review` y luego el calentamiento.

</details>

## Por qué importa

"En mi máquina funciona" deja de ser chiste cuando el gateway corre en muchas máquinas. Una **imagen de contenedor** es una caja sellada con tu app compilada, el runtime de .NET y los archivos del sistema operativo que necesita, para que el gateway se comporte igual en tu laptop, en CI y en el clúster. Todos los módulos siguientes (Compose, Kubernetes, Helm, CI) mueven esta misma imagen.

## Conceptos

- **Imagen**: una plantilla de solo lectura, hecha de **capas** apiladas (una por cada instrucción del Dockerfile que cambia archivos). **Contenedor**: un proceso en ejecución creado a partir de una imagen, con su propia vista del sistema de archivos y su propia red.
- **Dockerfile**: la receta. `FROM` elige la imagen base, `COPY` agrega archivos, `RUN` ejecuta un paso de build y `ENTRYPOINT` define qué se ejecuta.
- **Caché de build**: Docker reutiliza una capa si su instrucción *y todo lo anterior* no cambió. Por eso se copia el archivo del proyecto y se restauran los paquetes *antes* de copiar el código: así, editar código reutiliza la capa lenta de `dotnet restore`.
- **Build multi-stage**: compilas en una imagen grande con el SDK y copias solo el resultado publicado a una imagen de runtime pequeña. El compilador nunca llega a producción.
- **Imágenes chiseled** (las imágenes .NET "chiseled" de Ubuntu): un runtime sin shell ni gestor de paquetes, que corre por defecto como usuario no root (UID 1654). Son más pequeñas y tienen muchas menos CVE (vulnerabilidades conocidas).
- **Registry, tag, digest**: un registry guarda imágenes. Un **tag** (`:1.3`) es una etiqueta que se puede mover. Un **digest** (`@sha256:…`) es el hash del contenido y nunca puede apuntar a otra cosa.

```mermaid
flowchart LR
  subgraph build["etapa 1: sdk:10.0 (≈900 MB)"]
    A[COPY *.csproj] --> B[RUN dotnet restore] --> C[COPY src] --> D[RUN dotnet publish]
  end
  subgraph final["etapa 2: aspnet:10.0-noble-chiseled (≈120 MB)"]
    E[COPY --from=build /app] --> F[USER app · ENTRYPOINT]
  end
  D --> E
```

<a id="lab-11"></a>

## Lab 1.1: tu primera imagen (1.5 h) ★

**Ejemplo resuelto.** Este es un Dockerfile completo para *otra* app ASP.NET pequeña. Lee cada línea; tu lab tiene la misma forma.

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0-noble
WORKDIR /src
COPY . .
RUN dotnet publish Hello/Hello.csproj -c Release -o /app
WORKDIR /app
ENTRYPOINT ["dotnet", "Hello.dll"]
```

**Tu turno:** `course start 1.1` y completa `workspace/1.1/Dockerfile` (el contexto de build es `gateway/`).

- **Predice:** ¿de qué tamaño será esta imagen? Anota un número y compruébalo con `docker images`.
- `course check 1.1` construye la imagen, la ejecuta y llama a `/healthz` y al endpoint de chat.

<a id="lab-12"></a>

## Lab 1.2: hazla ligera y segura (2 h) ★ compuerta

Convierte la imagen de 1.1 en una imagen de producción: dos etapas, restore en su propia capa, runtime chiseled, usuario no root y un `.dockerignore` que deje fuera `bin/` y `obj/`.

- **Predice:** cambias una línea de `Program.cs` y vuelves a construir. ¿Qué pasos se ejecutan otra vez y cuáles salen del caché?
- El checker también ejecuta **hadolint** (un linter de Dockerfiles) y **Trivy** (un escáner de vulnerabilidades), y falla si hay CVE HIGH o CRITICAL que ya tengan corrección disponible. Lee su salida: explica *por qué* existe cada regla.

<a id="lab-13"></a>

## Lab 1.3: registries, tags y digests (1 h) ★

El curso levanta un registry local en `localhost:5001`. Sube `1.3.0`, luego `1.3.1`, y mueve el tag `1.3` de una a la otra. Después responde, *en un archivo que lee el checker*, a qué apuntan ahora `1.3` y el digest de `1.3.0`.

- **Predice:** después de mover `1.3`, ¿un servidor que descargó `ai-gateway:1.3` ayer ejecuta el código nuevo?
- **Regla para el resto del curso:** despliega por digest (o por un tag de versión inmutable). Nunca despliegues `latest`.

<a id="lab-14"></a>

## Lab 1.4: break-fix, un contenedor que no arranca (0.5 h) ★

La imagen se construye pero el contenedor termina de inmediato. Usa la evidencia, en este orden: `docker ps -a` (código de salida), luego `docker logs`, luego `docker inspect` (Entrypoint, Env, ExposedPorts). Después escribe `diagnosis.md`: *síntoma → evidencia → causa → corrección*. Hay dos fallas.

## Preguntas de repaso

1. ¿Por qué `COPY *.csproj` seguido de `RUN dotnet restore` va *antes* de `COPY . .`?
2. ¿Qué dos cosas elimina un build multi-stage de la imagen final?
3. Nombra dos propiedades de una imagen chiseled que mejoran la seguridad.
4. Un tag y un digest identifican una imagen. ¿Cuál puede cambiar, y por qué importa al desplegar?
5. Un contenedor termina con código 139, y otro con 0 justo después de arrancar. ¿Qué comandos de `docker` usas primero?
6. ¿Por qué un `.dockerignore` hace los builds más rápidos y más seguros?

<details><summary>Respuestas</summary>

1. Para que la capa lenta del restore quede en caché y solo se repita cuando cambian el proyecto o las versiones de los paquetes, no en cada edición de código.
2. El SDK/compilador (cientos de MB) y los archivos intermedios del build.
3. No tiene shell ni gestor de paquetes (menos que explotar), corre como no root por defecto, y trae menos paquetes, así que menos CVE.
4. El tag se puede mover a otra imagen; el digest es el hash del contenido y no. Desplegar un tag significa "lo que apunte ahora", así que dos nodos pueden correr código distinto.
5. `docker ps -a` para el código de salida, luego `docker logs <nombre>`, luego `docker inspect`.
6. Reduce el contexto que se envía al builder (más rápido) y deja fuera secretos, `.git`, `bin/obj` y configuraciones locales (más seguro).

</details>

## Flashcards de este módulo

`course review` las agrega solas: caché de capas del Dockerfile, builds multi-stage, imágenes chiseled, tag vs digest, códigos de salida, `.dockerignore`.

**Lectura breve (en inglés):** [Docker build best practices](https://docs.docker.com/build/building/best-practices/) · [.NET container images](https://learn.microsoft.com/dotnet/core/docker/container-images)
