[English](quiz.md) · **Español**

# Práctica de recuperación

Responde cada pregunta **de memoria, en voz alta o en papel**, antes de abrir la respuesta. Equivocarte primero y luego comprobar es lo que hace que se te quede.

**1. ¿Por qué el registro de uso va dentro de la caché en el pipeline?**

- A) Para no cobrar los aciertos de caché
- B) Para que corra primero
- C) No importa

<details><summary>Respuesta</summary>

A) Para no cobrar los aciertos de caché — Solo las llamadas reales al proveedor cuestan dinero.
</details>

**2. ¿Los tres pilares de la observabilidad?**

<details><summary>Respuesta</summary>

Trazas, métricas y logs (correlacionados por trace id).
</details>

**3. ¿Valor por defecto seguro para guardar el texto de prompts y respuestas en las trazas?**

- A) Activado, para depurar
- B) Desactivado; actívalo temporalmente solo en desarrollo
- C) Activado solo en producción

<details><summary>Respuesta</summary>

B) Desactivado; actívalo temporalmente solo en desarrollo — Las trazas viven mucho tiempo y mucha gente las lee; los prompts contienen datos personales.
</details>

**4. ¿Estado de las convenciones semánticas GenAI de OpenTelemetry (finales de 2026)?**

- A) Estables
- B) En desarrollo (no estables); se movieron a su propio repositorio en 2026
- C) Obsoletas

<details><summary>Respuesta</summary>

B) En desarrollo (no estables); se movieron a su propio repositorio en 2026 — Fija tus dashboards a la versión que probaste.
</details>

**5. ¿Dónde deben vivir las API keys en local y en producción?**

<details><summary>Respuesta</summary>

En local: variables de entorno o dotnet user-secrets. En producción: un almacén de secretos (AWS Secrets Manager / Azure Key Vault). Nunca en appsettings ni en Git.
</details>

[Volver al módulo](README.es.md)
