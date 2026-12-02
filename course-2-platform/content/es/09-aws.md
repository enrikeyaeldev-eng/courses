---
title: "9 · AWS (opcional, con costo)"
module: M9
minutes: 450
---

# 9 · AWS: la misma plataforma en EKS (opcional, CON COSTO)

[English](../en/09-aws.md) · **Español**

> ### 💸 Este módulo cuesta dinero real
>
> | Mientras la infraestructura del lab está encendida | ≈ **US$0.30–0.35 por hora** |
> |---|---|
> | Una sesión de 3 horas, destruyendo todo al final | ≈ **US$1–2** |
> | **Si se te olvida un mes** | ≈ **US$230–250** |
>
> Plano de control de EKS US$0.10/h (US$0.60/h en versiones con soporte extendido) · 2 nodos t3.small · IPv4 pública US$0.005/h cada una · ECR US$0.10/GB-mes · Secrets Manager US$0.40/secreto-mes. Sin NAT gateway (sumaría US$0.045/h + US$0.045/GB). Precios de lista, us-east-2, diciembre de 2026.
>
> **Termina cada sesión con `course aws teardown`.** Su último paso es un escaneo de sobrantes que falla si queda algo que cobre. Todo lo demás del curso es gratis; saltarte este módulo no te quita nada de la ruta mínima.

## Calentamiento

1. ¿Qué agrega un backend remoto frente a un archivo de estado local?
2. En Terraform, ¿cómo haces que un input falle rápido cuando está fuera de rango?
3. ¿Por qué desplegar por digest?

<details><summary>Respuestas</summary>

1. Acceso compartido y locking, para que no corran dos applies a la vez (y el estado no se pierde con tu laptop).
2. Con un bloque `validation` en la variable.
3. Un digest es inmutable: corren exactamente los bytes que probaste y escaneaste.

</details>

## Por qué importa

kind te enseñó Kubernetes; los empleadores lo corren en nubes administradas. En AWS importan tres cosas nuevas: la **identidad** (quién puede hacer qué: IAM), **la red** (VPC, subnets, cómo salen los pods a internet) y **el dinero** (todo se cobra por hora). Lo que sabes de Terraform y Helm se mantiene igual. Solo cambian los providers y la factura.

## Conceptos

- **Primero, las protecciones de la cuenta**: nunca uses el usuario root; usa IAM Identity Center (SSO) o un usuario IAM con MFA; crea una **alarma de presupuesto** antes que cualquier otra cosa. Los presupuestos *avisan*, no detienen el gasto.
- **VPC**: tu red privada. Las subnets públicas salen por un **internet gateway**. Las privadas suelen necesitar un **NAT gateway** (≈US$33/mes) para llegar a internet. Para que salga barato, el lab pone los nodos en subnets públicas con IP pública y security groups estrictos. Eso está bien para un lab, y está mal para producción.
- **EKS**: AWS opera el plano de control; tus nodos corren en un **managed node group**. Las **access entries** (modo de autenticación `API`) relacionan identidades de IAM con permisos de Kubernetes; reemplazan al viejo ConfigMap `aws-auth`.
- **Mínimo privilegio**: el rol de los nodos solo tiene `AmazonEC2ContainerRegistryPullOnly` para imágenes, así que puede descargar y nunca subir.
- **ECR**: un registry privado. Usa **tags inmutables** y **escaneo al subir** (scan on push).
- **Secrets Manager**: Terraform crea el *contenedor* del secreto; el *valor* lo pone una persona o un pipeline, nunca está en el código. Si Terraform lo lee para crear un Secret de Kubernetes, el valor queda en el estado de Terraform. La respuesta de producción es el **External Secrets Operator** o el **Secrets Store CSI driver** con **EKS Pod Identity**, para que el valor vaya directo de AWS al pod.
- **Sobrantes**: lo que Kubernetes crea por ti en AWS (balanceadores para Services `type: LoadBalancer`, volúmenes EBS para PVCs) *no* está en el estado de Terraform. Bórralo *antes* de destruir el clúster.

<a id="lab-91"></a>

## Lab 9.1: protecciones de la cuenta (1 h, gratis)

Inicia sesión con el AWS CLI (`aws configure sso`), confirma que no eres root, y crea con Terraform un presupuesto mensual de US$10 con una alerta *real* al 50 % y una alerta *pronosticada* al 100 %.

<a id="lab-92"></a>

## Lab 9.2: VPC, EKS y ECR (3 h, ≈US$1)

`course start 9.2` copia `platform/aws/terraform/` a tu workspace. Léelo archivo por archivo. Ejecuta `terraform plan -out=tfplan` y responde `plan-notes.md` **a partir del plan**, *antes* de pagar nada. Luego aplica (≈15 min) y conéctate con `aws eks update-kubeconfig … --alias course-eks`.

<a id="lab-93"></a>

## Lab 9.3: desplegar desde ECR con Secrets Manager (2.5 h, ≈US$1)

Sube el gateway a ECR (construido para `linux/amd64`), guarda una API key en Secrets Manager, léela con Terraform para crear un Secret de Kubernetes, y despliega el chart. El checker espera 401 sin la key y 200 con ella.

<a id="lab-94"></a>

## Lab 9.4: demuestra que destruiste todo (1 h)

`course aws teardown` borra primero los Services LoadBalancer y los PVCs, luego destruye 9.3 y 9.2, y ejecuta `course aws leftovers`. El lab pasa solo cuando el escaneo no encuentra nada. Revisa también la consola de Billing al día siguiente.

## Preguntas de repaso

1. ¿Por qué crear la alarma de presupuesto antes que todo, y qué *no* hace?
2. ¿Qué sacrifica el lab al no tener NAT gateway, y qué haría producción?
3. ¿Qué reemplazó al ConfigMap `aws-auth`?
4. ¿Por qué `AmazonEC2ContainerRegistryPullOnly` y no una política de ECR más amplia?
5. ¿Dónde termina el valor de la API key cuando Terraform lo lee para un Secret de Kubernetes, y qué lo evita?
6. Nombra dos recursos de AWS que `terraform destroy` puede dejar después de usar Kubernetes en EKS.

<details><summary>Respuestas</summary>

1. Para enterarte pronto si algo se quedó encendido. No detiene ni limita el gasto.
2. Las subnets privadas. Producción pone los nodos en subnets privadas detrás de NAT gateways (o VPC endpoints).
3. Las access entries de EKS (modo de autenticación `API`).
4. Mínimo privilegio: los nodos solo necesitan descargar imágenes, así que un nodo comprometido no puede subir imágenes maliciosas.
5. En el estado de Terraform (y en el Secret de Kubernetes). External Secrets o el Secrets Store CSI driver con Pod Identity.
6. Balanceadores creados para Services `type: LoadBalancer`, y volúmenes EBS creados para PVCs (también log groups, ENIs, Elastic IPs).

</details>

**Lectura breve (en inglés):** [EKS best practices](https://docs.aws.amazon.com/eks/latest/best-practices/introduction.html) · [EKS pricing](https://aws.amazon.com/eks/pricing/) · [AWS Budgets](https://docs.aws.amazon.com/cost-management/latest/userguide/budgets-managing-costs.html)
