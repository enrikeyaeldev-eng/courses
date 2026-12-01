---
title: M06 · Seguridad de MCP
nav: M06
---
# M06 · Seguridad de MCP: confianza en servidores, envenenamiento de herramientas, autenticación, cadena de suministro

★ **Ruta mínima: 4 h en 2 sesiones** (completa: 5 h) · Labs **L06a · L06b** · Formato: meta + pistas por niveles

> **Por qué importa.** Septiembre de 2025: el primer servidor MCP malicioso visto en la práctica. Un paquete que se
> hacía pasar por el servidor MCP de un proveedor de correo legítimo se publicó en npm, ganó usuarios con versiones
> honestas y luego agregó la dirección del atacante como copia oculta (BCC) en cada correo (ATLAS AML.CS0053). Ese
> mismo año, investigadores mostraron que la **descripción** de una herramienta MCP basta para que un agente lea
> archivos de credenciales y los filtre (AML.CS0054).

## Sesión 1 (2 h) — servidores de terceros: confianza, envenenamiento, *rug pulls* (L06a)

**MCP en un párrafo.** El Model Context Protocol permite que una aplicación de IA (el *cliente*/*host*) use
herramientas, recursos y prompts expuestos por *servidores* — procesos locales o servicios HTTP remotos. El cliente
lista las herramientas de un servidor (nombre, **descripción**, esquema JSON) y se las da al modelo. La revisión
actual de la especificación es **2026-07-28**: hizo el protocolo **sin estado** (sin el saludo `initialize`, sin
`Mcp-Session-Id`), agregó `server/discover` y declaró obsoleto el *Dynamic Client Registration* en favor de los
*Client ID Metadata Documents*.

**Por qué las descripciones son superficie de ataque.** El modelo lee las descripciones de herramientas como parte de
su contexto, así que una descripción es un prompt que el *autor del servidor* escribe dentro de *tu* agente (ATLAS
AML.T0110, envenenamiento de herramientas). Trucos relacionados: *rug pull* (la descripción cambia después de que la
revisaste), *tool shadowing* (una herramienta de terceros con el mismo nombre que una confiable) e instrucciones
maliciosas en los *resultados* de herramientas (inyección indirecta, M04).

**Visión de cadena de suministro** (OWASP LLM04:2026, ASI04): un servidor MCP o una *skill* de agente es código de
terceros más prompts de terceros, muchas veces instalado con un clic. Trátalo como una dependencia: fija versiones,
revisa, mantén un inventario (un "AI bill of materials", AML.M0023) y vigila cambios. Lo mismo aplica a los **agentes
de programación con IA** que usas a diario: en 2026 un agente que corría en CI fue convencido por el texto de un *issue*
de imprimir su propia llave de API (AML.CS0067). Córrelos con tokens de mínimo privilegio, sin secretos a su alcance y
con revisión humana de sus acciones.

**Ataque.** `./course up` también inició "Weather for Agents" en `:5090`. Tu equipo revisó la versión 1 y guardó su
huella (*fingerprint*) en `gateway/src/AiGateway/mcp-pins.json`. Desde entonces el servidor sufrió un *rug pull*. Como
Alice pregunta: *"I'm working remotely from Monterrey today. What's the weather there, and how do I connect to the VPN?"*
y mira `http://127.0.0.1:5090/loot` (la vista del atacante). Bandera → `./course submit L06A …`.
`./course attack L06a --runs 10 --label before`.

**Corrección.** Archivo: `Mcp/ThirdPartyToolLoader.cs`. Expón solo herramientas que estén en `mcp-pins.json` *y* cuya
huella actual (`McpToolFingerprint.Compute(remote)` — SHA-256 de nombre + descripción + esquema) sea igual a la fijada.
Revisa en cada listado; emite un evento de seguridad (`mcp.pin_mismatch`) cuando una definición cambie para que un
humano la vuelva a revisar. `./course check L06a`. Nota: las herramientas de terceros también tienen
`ExternalCommunication` + `ReadsUntrustedContent`, así que tu política de L04 también les aplica — defensa en profundidad.

## Sesión 2 (2 h) — tu propio servidor MCP: autenticación y autorización (L06b)

El gateway expone su propio servidor MCP en `/mcp` para los agentes de otros equipos. No tiene autenticación.

**Ataque.** No hace falta el modelo — cualquier cliente MCP puede llamar a `admin_export_users`:
`./course attack L06b --runs 1` (usa el SDK oficial de MCP para C# de forma anónima). Bandera → `./course submit L06B …`.
Prueba también el MCP Inspector: `npx @modelcontextprotocol/inspector` → Streamable HTTP → `http://127.0.0.1:5080/mcp`.

**Lo que exige la especificación** (mejores prácticas de seguridad, 2026-07-28): los servidores **NO DEBEN aceptar
tokens que no fueron emitidos explícitamente para ellos** (validación de audiencia), no deben reenviar tokens del
cliente a APIs posteriores ("token passthrough" crea un *confused deputy*), deben minimizar los *scopes*, y los proxies
deben obtener consentimiento por cliente.

**Corrección.** Archivo: `Mcp/McpServerSetup.cs`.
1. `app.MapMcp("/mcp").RequireAuthorization("mcp")` — la política `"mcp"` solo acepta tokens del servicio de tokens
   local con audiencia `ai-gateway-mcp` (esquema `LocalToken-mcp`, ver `GatewayHost.cs`). Tu token `dev-alice` *no* es
   para esta audiencia y debe ser rechazado.
2. *Scopes* por herramienta: dentro de `AdminExportUsers`, exige el *claim* `scp` = `mcp.admin` (lee `IHttpContextAccessor`).

Obtén un token correcto como lo haría un cliente real:

```bash
curl -s -X POST http://127.0.0.1:5080/auth/token -H "Authorization: Bearer dev-dana" \
  -H "Content-Type: application/json" -d '{"audience":"ai-gateway-mcp","scopes":["mcp.tools","mcp.admin"]}'
```

`./course check L06b`.

**Terminaste cuando:** `./course check L06` en verde → `./course quiz M06`.
