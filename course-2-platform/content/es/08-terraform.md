---
title: "8 · Terraform"
module: M8
minutes: 510
---

# 8 · Infraestructura como código con Terraform (u OpenTofu)

[English](../en/08-terraform.md) · **Español**

## Calentamiento

1. ¿Qué te permite el historial de revisiones de un release de Helm?
2. ¿Cómo mantienes un valor secreto fuera del archivo de un pipeline de GitLab?
3. Overlays de Kustomize vs values de Helm: ¿cuál usa plantillas?

<details><summary>Respuestas</summary>

1. Revertir a una revisión anterior y ver qué cambió y cuándo.
2. Guardándolo como variable CI/CD enmascarada/protegida (tipo File si es un archivo) y referenciando la variable.
3. Helm. Kustomize parchea YAML simple.

</details>

## Por qué importa

El clúster, sus namespaces, sus secretos, la red en la nube y la base de datos administrada deben ser tan reproducibles como la app. **Terraform** describe la infraestructura en código, muestra un **plan** de lo que va a cambiar antes de cambiar nada, y registra lo que administra en un archivo de **estado** (state). El mismo flujo maneja objetos de Kubernetes en local (gratis) y AWS en el módulo 9.

**¿Terraform u OpenTofu?** Terraform (HashiCorp/IBM, Business Source License) sigue siendo el que más piden las ofertas de trabajo. OpenTofu es su fork de código abierto (Linux Foundation / CNCF), con el mismo lenguaje y los mismos providers. Este curso usa `terraform` por defecto; define `TF=tofu` y todos los labs y checkers usan OpenTofu. Todo lo que aprendas sirve para ambos.

## Conceptos

- **Provider**: un plugin que habla con una API (kubernetes, helm, aws). **Resource**: algo que Terraform crea y administra. **Data source**: algo que solo lee.
- **El ciclo básico**: `init` (descarga providers y módulos, configura el backend) → `plan` (compara código vs estado vs realidad) → `apply` → `destroy`. *Lee cada plan.* `-/+` significa destruir y volver a crear.
- **Las referencias** (`kubernetes_namespace_v1.lab.metadata[0].name`) crean **dependencias implícitas**: Terraform arma un grafo y ordena las operaciones según él.
- **Variables** (con `type`, `description`, `validation`), **outputs** y **módulos**, que son carpetas de archivos `.tf` que se llaman con inputs. Un buen módulo falla en el plan con un mensaje claro.
- **Estado**: el registro de Terraform de lo que administra. Puede contener secretos, así que nunca lo subas al repo. Un **backend remoto** lo guarda en un lugar central y lo **bloquea** (lock) durante las operaciones, para que dos personas no apliquen a la vez. En local, el curso usa el backend `kubernetes` (un Secret, más un Lease como lock); en AWS, S3 con locking nativo.
- **Un estado por ambiente** (carpetas o backends separados), para que un error en dev nunca pueda destruir prod.
- **Compuertas de calidad**: `fmt -check`, `validate`, **tflint** (linter), **trivy config** (malas configuraciones) y `terraform test` con **providers simulados (mocks)**: pruebas unitarias que no necesitan nube y no cuestan nada.
- **Drift**: la realidad cambió por fuera de Terraform. `plan -refresh-only` lo muestra. Tú decides: aceptarlo (cambiar el código) o revertirlo (aplicar).

```mermaid
flowchart LR
  code[código .tf] --> plan{{terraform plan}}
  state[(estado\nbackend kubernetes)] --> plan
  real[(API real\nclúster / AWS)] --> plan
  plan -->|tú lo lees| apply{{apply}} --> real
  apply --> state
```

<a id="lab-81"></a>

## Lab 8.1: tu primera configuración (2 h) ★

Declara el Deployment y el Service del gateway (el namespace y el ConfigMap ya vienen) con el provider de kubernetes, más un output construido con atributos. Luego `init`, `plan`, `apply`, `state list`, y un plan que diga *No changes*.

- **Predice:** cambias `replicas` de 2 a 3 en el código. ¿Qué símbolo muestra el plan para el Deployment, `~` o `-/+`?

<a id="lab-82"></a>

## Lab 8.2: un módulo y dos ambientes (2 h) ★ compuerta

Escribe `modules/ai-gateway` (un release de Helm con el provider de helm) con inputs validados, para que `image_tag = "latest"` o `replicas = 0` fallen en el plan. Úsalo desde `envs/dev` y `envs/prod`.

<a id="lab-83"></a>

## Lab 8.3: estado remoto y locking (1.5 h) ★

Aplica ambos ambientes con estado local, y luego mueve cada uno al backend kubernetes con `terraform init -migrate-state`. Observa cómo aparece el lock (`kubectl -n tf-state get leases`) mientras un apply espera tu "yes".

<a id="lab-84"></a>

## Lab 8.4: compuertas de calidad y pruebas (2 h) ★ compuerta

Haz que el módulo pase `fmt`, `validate`, tflint con el preset `all` y trivy; escribe `tests/*.tftest.hcl` con un provider de helm simulado; y escribe el `gate.sh` que correrías en CI. El checker *muta* tu módulo para comprobar que tus pruebas de verdad pueden fallar.

<a id="lab-85"></a>

## Lab 8.5: drift (1 h, opcional)

Durante la noche, alguien escaló el gateway a mano y borró una label obligatoria. Encuentra ambos cambios, acepta uno, revierte el otro y escribe un breve reporte de drift.

## Preguntas de repaso

1. ¿Qué tres cosas compara `plan`?
2. ¿Por qué nunca hay que subir el estado a Git, y qué reemplaza al estado local en un equipo?
3. ¿Qué hace que una validación de variable falle en el *plan* y no en el clúster?
4. ¿Para qué sirve un provider simulado, y qué *no* puede decirte?
5. ¿Cómo evitas que dev y prod compartan estado?
6. Encontraste drift: ¿cuándo cambias el código y cuándo aplicas?
7. ¿Qué significa `-/+` en un plan, y por qué debe hacerte detenerte?

<details><summary>Respuestas</summary>

1. Tu código, el estado y la infraestructura real (refrescada desde la API).
2. Puede contener secretos y se vuelve obsoleto; se reemplaza por un backend remoto con locking (S3, el backend kubernetes, HCP Terraform…).
3. Los bloques `validation { condition … }` en la variable, que se evalúan cuando se planea el módulo.
4. Simula el provider para que las pruebas corran sin credenciales ni costo. No puede decirte si la API real acepta los valores.
5. Carpetas raíz separadas (o workspaces) con backends/claves separados; aquí, distintos `secret_suffix`.
6. Cambias el código cuando el cambio manual era correcto (lo aceptas). Aplicas cuando era incorrecto (lo reviertes).
7. Destruir y volver a crear el recurso. Eso puede significar una caída o pérdida de datos, así que averigua qué atributo obliga al reemplazo.

</details>

**Lectura breve (en inglés):** [Terraform language](https://developer.hashicorp.com/terraform/language) · [Tests and mocks](https://developer.hashicorp.com/terraform/language/tests/mocking) · [OpenTofu](https://opentofu.org/docs/)
