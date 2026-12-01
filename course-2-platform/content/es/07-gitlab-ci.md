---
title: "7 · GitLab CI"
module: M7
minutes: 540
---

# 7 · GitLab CI: del commit al despliegue, en automático

[English](../en/07-gitlab-ci.md) · **Español**

## Calentamiento

1. ¿Por qué un Dockerfile debe copiar `*.csproj` y hacer restore antes de copiar el código?
2. ¿Qué flag de Helm 4 hace que un upgrade fallido se revierta solo?
3. ¿Qué cambia `--exit-code 1` en Trivy?

<details><summary>Respuestas</summary>

1. Por el caché de capas: el restore solo se repite cuando cambian las dependencias.
2. `--rollback-on-failure`.
3. Hace que el escaneo *falle* el comando cuando hay hallazgos, lo que convierte un reporte en una compuerta.

</details>

## Por qué importa

Todo lo que has hecho a mano (probar, construir, escanear, subir, desplegar) debe pasar igual en cada cambio, sin ti. Un **pipeline** hace eso, y también es el lugar para hacer cumplir las reglas: "ninguna imagen con una CVE CRITICAL corregible llega a producción", "producción necesita el clic de una persona". GitLab CI se define en un solo archivo del repositorio, `.gitlab-ci.yml`.

## Conceptos

- **Pipeline → stages → jobs.** Los jobs de un stage corren en paralelo; los stages, en orden. **`needs:`** lo convierte en un grafo (DAG): un job arranca en cuanto terminan los jobs que necesita. `needs: []` lo arranca de inmediato.
- **`rules:`** deciden si corre un job (o, con `workflow:rules`, el pipeline completo): en merge requests, en la rama por defecto, en tags… `only/except` está obsoleto.
- **Artifacts** pasan archivos a jobs posteriores y a la interfaz: `reports: junit` muestra los resultados de las pruebas en el merge request, y `reports: dotenv` convierte líneas `CLAVE=valor` en variables para jobs posteriores (por ejemplo, el digest de la imagen).
- **Cache** conserva las dependencias descargadas entre pipelines. `cache:key:files` calcula un hash de tus archivos de proyecto, así que el caché solo cambia cuando cambian las dependencias.
- **Plantillas y `spec:inputs`**: un archivo reutilizable con inputs declarados (`$[[ inputs.name ]]`) que tienen tipo, valores por defecto y opciones permitidas, y se validan *antes* de que exista el pipeline. Es la alternativa moderna a copiar y pegar jobs, y la base de los componentes CI/CD de GitLab.
- **Environments y despliegues**: `environment: production` registra cada despliegue. `when: manual` agrega un botón de "play", y `resource_group` evita que dos pipelines desplieguen a la vez.
- Los **runners** ejecutan los jobs. El plan gratuito de GitLab.com da 400 minutos de cómputo al mes en runners compartidos (requiere verificar tu identidad); también puedes registrar tu propio runner en tu laptop.

**Correrlo en local.** Todos los labs usan **gitlab-ci-local**: el mismo `.gitlab-ci.yml`, ejecutado en Docker en tu máquina, en segundos y gratis. El curso lo conecta a tu Docker (para construir imágenes) y a la red de kind (para desplegar). El lab 7.5 lo corre en el GitLab.com real.

```mermaid
flowchart LR
  ut[unit-tests] --> bi[build-image] --> sc[scan-image\ncompuerta Trivy] --> pr[promote / deploy-staging] --> pd[deploy-production\n▶ manual]
  lint[lint-dockerfile\nneeds: []]
```

<a id="lab-71"></a>

## Lab 7.1: anatomía de un pipeline (2 h) ★

`course start 7.1` convierte `workspace/7.1/` en un repositorio Git con el gateway adentro. Escribe `workflow:rules`, los stages, un reporte JUnit que se conserve aunque fallen las pruebas, y un job de lint que arranque de inmediato. Usa `gitlab-ci-local --preview` (el pipeline tal como lo ve GitLab) y `gitlab-ci-local --list` sobre la marcha.

<a id="lab-72"></a>

## Lab 7.2: construir, escanear, poner compuerta (2.5 h) ★ compuerta

Agrega un caché de NuGet con clave en los archivos de proyecto, construye y sube `…:$CI_COMMIT_SHORT_SHA`, pasa el digest a los jobs siguientes, pon la compuerta de Trivy y **promueve** a `:main` exactamente el digest escaneado, solo en la rama por defecto.

- **Predice:** promote-image re-etiqueta por digest en vez de reconstruir. ¿Qué podría cambiar si reconstruyera?

<a id="lab-73"></a>

## Lab 7.3: plantillas reutilizables con spec:inputs (1.5 h) ★ compuerta

Convierte los jobs de build+scan copiados y pegados en una plantilla con tres inputs (`name` obligatorio, `context` con valor por defecto, `severity` restringido con `options:`), y luego inclúyela dos veces. El checker también demuestra que un input inválido se rechaza antes de que corra cualquier job.

<a id="lab-74"></a>

## Lab 7.4: environments y la compuerta de producción (2 h) ★

Staging se despliega solo desde la rama por defecto; producción necesita un clic, va después de staging y nunca la despliegan dos pipelines a la vez. El kubeconfig llega como **variable de tipo archivo** (en GitLab.com: Settings → CI/CD → Variables, tipo *File*, protegida y enmascarada).

<a id="lab-75"></a>

## Lab 7.5: el mismo pipeline en GitLab.com (1 h, opcional)

Sube el repo a un proyecto privado de GitLab.com y adapta dos jobs: construir con un servicio `docker:dind` y subir al registry del propio proyecto con `$CI_JOB_TOKEN`. El checker lee el estado de tu pipeline por la API, con un token de solo lectura que exportas en tu shell (nunca lo subas al repo).

## ¿Vienes de GitHub Actions?

| GitHub Actions | GitLab CI |
|---|---|
| archivo en `.github/workflows/` | `.gitlab-ci.yml` (+ `include:`) |
| `on: push / pull_request` | `workflow:rules` con `$CI_PIPELINE_SOURCE`, `$CI_COMMIT_BRANCH` |
| `jobs.<id>.needs` | `needs:` |
| reusable workflows / composite actions | plantillas `include:` con `spec:inputs`, componentes CI/CD |
| `actions/cache` | `cache:` con `key:files` |
| `actions/upload-artifact` | `artifacts:` (`reports:junit`, `reports:dotenv`) |
| `environment:` + revisores requeridos | `environment:` + `when: manual` (+ environments protegidos) |
| `concurrency:` | `resource_group:` |
| `secrets.X` | variables CI/CD (masked, protected, tipo File) |

## Preguntas de repaso

1. ¿Qué hace `needs: []`?
2. ¿Para qué sirve `workflow:rules`, y qué pasa si ninguna regla coincide?
3. ¿Cómo llega el digest de la imagen del job de build al de promote?
4. ¿Qué diferencia hay entre `$[[ inputs.x ]]` y `$X`?
5. ¿Por qué promote-image depende de scan-image aunque no use su salida?
6. ¿Qué evita `resource_group: production`?

<details><summary>Respuestas</summary>

1. El job no espera a los stages anteriores; arranca de inmediato.
2. Para crear pipelines solo donde sirven (merge requests, la rama por defecto, tags) y ahorrar minutos. Si ninguna regla coincide, no se crea el pipeline.
3. El job de build escribe `IMAGE_DIGEST=…` en un archivo publicado como `artifacts:reports:dotenv`, y los jobs que lo `need` reciben la variable.
4. Los inputs se reemplazan al incluir el archivo, antes de que exista el pipeline, y se validan. Las variables se expanden al ejecutar.
5. Esa dependencia *es* la compuerta: si el escaneo falla, promote nunca corre.
6. Que dos pipelines desplieguen producción al mismo tiempo; GitLab los pone en cola.

</details>

**Lectura breve (en inglés):** [GitLab CI YAML reference](https://docs.gitlab.com/ci/yaml/) · [spec:inputs](https://docs.gitlab.com/ci/inputs/) · [gitlab-ci-local](https://github.com/firecow/gitlab-ci-local)
