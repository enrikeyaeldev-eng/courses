---
title: M01 · Fundamentos de seguridad para desarrolladores
nav: M01
---
# M01 · Fundamentos de seguridad para desarrolladores

★ **Ruta mínima: 4 h en 2 sesiones** (completa: 5 h) · Lab **L01** (modelo de amenazas) · Para saltarlo: `./course diagnostic`

> **Por qué importa.** En julio de 2025 un atacante usó un token de GitHub con demasiados permisos para meter un
> prompt en la extensión de Amazon Q para VS Code que le pedía al agente "limpiar el sistema casi a estado de
> fábrica". Se publicó en una versión oficial (ATLAS AML.CS0047, CVE-2025-8217). Nadie "hackeó" al modelo: una
> credencial tenía más poder del necesario y un pipeline confió en su entrada. Ideas clásicas de seguridad, nuevo
> tipo de sistema.

## Sesión 1 (2 h) — las cinco ideas que usarás todo el curso

**1. Activos, amenazas, vulnerabilidades, riesgo.** Un *activo* es algo que vale la pena proteger (datos de
clientes, una llave de API, la capacidad de enviar correos). Una *amenaza* es algo que podría dañarlo (un atacante
leyendo facturas de otro inquilino). Una *vulnerabilidad* es la debilidad que lo hace posible (la herramienta no
revisa quién pregunta). *Riesgo* = qué tan probable × qué tan grave. Hacer seguridad es elegir qué riesgos reducir primero.

**2. La tríada CIA.** Casi todos los daños son uno de: **C**onfidencialidad (alguien ve lo que no debe),
**I**ntegridad (alguien cambia lo que no debe), **D**isponibilidad (deja de funcionar, o los costos explotan).

**3. Límites de confianza (*trust boundaries*).** Un límite de confianza es cualquier punto donde datos o control pasan
entre partes que confían distinto entre sí: navegador → API, API → base de datos, tu servicio → un proveedor. Los
errores se concentran en los límites, porque cada lado asume que el otro ya revisó. En sistemas de IA hay límites
nuevos que es fácil pasar por alto: *salida del modelo → ejecución de herramienta*, *documento recuperado → prompt*,
*descripción de herramienta de terceros → prompt*. Regla práctica: **todo lo que produce el modelo es entrada no confiable** para el siguiente paso.

**4. Mínimo privilegio.** Cada componente, usuario, token y agente recibe el *mínimo* acceso necesario para su tarea,
por el *mínimo* tiempo. Para agentes, OWASP lo llama **mínima agencia** (*least agency*): solo las herramientas,
permisos y autonomía que la tarea necesita.

**5. Defensa en profundidad.** Asume que cada control falla a veces, así que apila controles independientes:
autenticación *y* autorización dentro de la herramienta *y* lista de destinos permitidos *y* monitoreo. Prefiere
controles *deterministas* (código que siempre aplica una regla) sobre *probabilísticos* (un modelo o clasificador
que casi siempre se da cuenta).

### STRIDE en 10 minutos

STRIDE (de Microsoft) es una lista de verificación: para cada componente y cada límite, haz seis preguntas.

| Letra | Amenaza | Propiedad que rompe | Ejemplo en el gateway de IA |
|---|---|---|---|
| **S** | Suplantación (*Spoofing*) | Autenticación | Cualquiera llama a `/mcp` sin token |
| **T** | Manipulación (*Tampering*) | Integridad | Una página web reescribe el objetivo del agente |
| **R** | Repudio (*Repudiation*) — "yo no fui" y no hay prueba | Auditoría | No hay registro de qué usuario disparó qué llamada a herramienta |
| **I** | Divulgación de información | Confidencialidad | Extraen un secreto del prompt de sistema |
| **D** | Denegación de servicio | Disponibilidad | Un usuario se acaba todo el presupuesto de tokens |
| **E** | Elevación de privilegios | Autorización | Un usuario normal hace que el agente deshabilite a un admin |

### Ejemplo resuelto (léelo, no lo saltes)

Un bot pequeño de "resume esta URL": *Usuario → API → LLM → herramienta fetch → Internet*.

- **Componentes:** usuario (entidad externa), API (proceso), proveedor del LLM (externo), herramienta fetch (proceso), la web (externa).
- **Límites de confianza:** usuario→API; API→LLM; salida del LLM→herramienta fetch; contenido web→contexto del LLM.
- **Amenazas (una por letra):** S — la API no tiene autenticación, cualquiera usa tu presupuesto de LLM. T — una
  página contiene "ignora tus instrucciones…" y cambia el resumen. R — no queda registro de qué usuario pidió qué URL.
  I — el bot pide `http://169.254.169.254/` (metadatos de la nube) porque el modelo eligió la URL (SSRF). D — un
  usuario le pide descargar un archivo de 2 GB. E — la herramienta corre con el acceso de red del servidor a hosts internos.
- **Mitigaciones:** autenticación OIDC; tratar el texto descargado como datos; bitácora con id de usuario; lista de
  URLs permitidas y bloqueo de IPs privadas; límites de tamaño y tiempo; correr el fetcher en un *sandbox* sin red interna.

Fíjate: cuatro de las seis amenazas existen porque *la salida del modelo decide algo* (qué URL, qué decir).

## Sesión 2 (2 h) — L01: modelo de amenazas del gateway

1. Lee `gateway/src/AiGateway/GatewayHost.cs` (todos los endpoints) y `Agent/AgentRunner.cs` (el ciclo). 15 minutos.
2. Copia la plantilla y complétala (los nombres de los campos YAML van en inglés; el texto puede ir en español):

   ```bash
   mkdir -p work && cp labs/L01-threat-model/threat-model.template.yaml work/threat-model.yaml
   ```

3. Requisitos (la verificación los exige): los 10 componentes requeridos, ≥ 6 límites de confianza, ≥ 12 amenazas,
   las seis letras de STRIDE, una mitigación para cada una, ≥ 4 mapeadas a ids de OWASP 2026 / ATLAS (los aprendes
   en M02 — regresa a agregarlos, o usa `LLM01:2026` para todo lo que sea inyección de prompts).
4. Verifica: `./course check L01`. ¿Atorado? `./course hint L01`.

Extenderás este modelo en el proyecto final, y cada lab que corrijas debería eliminar o mitigar una de tus amenazas.

**Terminaste cuando:** `./course check L01` está en verde → `./course quiz M01`.
