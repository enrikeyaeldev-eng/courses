# Extensión E3 — Proveedores en la nube (capa gratuita y de pago)

[English](README.md) · **Español**

**Tiempo:** ~2 h · **Requisito:** Módulo 02

Todo en la ruta principal corre en local y gratis. Esta extensión conecta el gateway a modelos en la nube con la misma `ChatClientFactory`, para que veas que solo cambia la configuración.

## Opción A — Capa gratuita de Gemini (sin costo, necesitas una cuenta de Google)

La API de Gemini de Google tiene una capa gratuita y un **endpoint compatible con OpenAI**. Los límites de la capa gratuita cambian seguido; según reportes de terceros se recortaron en diciembre de 2025. Revisa los números actuales en Google AI Studio.

1. Crea una API key en Google AI Studio.
2. Configura un proveedor. La key va en una variable de entorno, nunca en un archivo:

```bash
export Gateway__Providers__gemini__Type=openai
export Gateway__Providers__gemini__Endpoint=https://generativelanguage.googleapis.com/v1beta/openai/
export Gateway__Providers__gemini__Model=gemini-2.5-flash   # revisa los nombres actuales en AI Studio
export Gateway__Providers__gemini__ApiKey=<tu key>
export Gateway__Routes__cloud__0=gemini
export Gateway__Routes__cloud__1=local                      # usar Ollama si se acaba la cuota gratuita (429)
dotnet run --project capstone/src/AiGateway
```

3. Llama con `"model":"cloud"`. Luego agota la cuota o usa una key equivocada y observa el fallback (429 es transitorio y 401 no: ¿cuál activa el fallback?).
4. Corre las evals contra este proveedor (variable `CHAT_MODEL` + el proveedor) y compara tasa de aprobación y latencia con el modelo local.

> El proveedor puede usar los datos de la capa gratuita para mejorar sus modelos. Nunca envíes datos reales de clientes en una capa gratuita.

## Opción B — AWS Bedrock (**cuesta dinero**)

**Costo estimado de toda esta extensión: entre US$0.05 y 0.50**, si usas un modelo pequeño (por ejemplo Amazon Nova Micro o uno de la clase Claude Haiku) y corres la suite de evals una o dos veces. Bedrock cobra por token. Con inferencia bajo demanda no hay costo en reposo, así que no hay nada que eliminar al final. **Configura una alerta de AWS Budgets (por ejemplo, US$5) antes de empezar.**

1. En la consola de AWS, habilita el acceso a un modelo pequeño en Amazon Bedrock (us-east-1).
2. Configura las credenciales de la forma normal de AWS (`aws configure` o SSO; nunca en appsettings).
3. Configura:

```bash
export Gateway__Providers__bedrock__Type=bedrock
export Gateway__Providers__bedrock__Region=us-east-1
export Gateway__Providers__bedrock__Model=amazon.nova-micro-v1:0   # usa un id de modelo que hayas habilitado
export Gateway__Routes__aws__0=bedrock
export Gateway__Routes__aws__1=local
export Gateway__Prices__2__Model=amazon.nova-micro-v1:0
export Gateway__Prices__2__InputPerMillion=0.035    # revisa el precio actual de Bedrock para tu modelo y región
export Gateway__Prices__2__OutputPerMillion=0.14
```

4. Chatea con `"model":"aws"` y revisa `GET /v1/usage`: ahora `costUsd` ya no es cero.
5. Limpieza: borra las variables de entorno. Si quieres, revoca el acceso al modelo. No queda ningún recurso corriendo.

El Curso 2 despliega el gateway en AWS y usa Bedrock con roles de IAM en lugar de keys.
