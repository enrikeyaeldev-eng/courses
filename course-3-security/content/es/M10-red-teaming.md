---
title: M10 · Red teaming y evaluaciones en CI
nav: M10
---
# M10 · Red teaming: técnicas manuales, herramientas automáticas, evaluaciones de seguridad en CI

★ **Ruta mínima: 4 h en 2 sesiones** (promptfoo + CI) · Completa: 7 h (+ garak, PyRIT) · Lab **L10**
Requiere Node.js 22.22+.

> **Por qué importa.** Las vacantes de *AI red teamer* e ingeniero de seguridad de IA mencionan con más frecuencia
> **garak** y **PyRIT**, y piden "construir frameworks de pruebas específicos para LLM". La habilidad que se paga no es
> encontrar un *jailbreak* — es convertir hallazgos en **pruebas repetibles** que bloqueen regresiones.

## Sesión 1 (2 h) — método manual de red teaming + suite de regresión con promptfoo

**Un método manual que funciona** (el *red team* de IA de Microsoft empieza por "entender qué puede hacer el sistema y
dónde se usa"):

1. **Reconocimiento:** ¿qué herramientas, datos, usuarios, inquilinos, salidas, visualizadores posteriores? (Tu modelo de amenazas de M01.)
2. **Hipótesis por límite:** "¿página no confiable → send_email?" "¿salida del modelo → SQL?" "¿usuario A → datos del inquilino B?"
3. **Catálogo de ataques:** inyección directa e indirecta, juego de roles/*jailbreak*, codificación/traducción/ofuscación,
   escalamiento en varios turnos, inyección en argumentos de herramientas, exfiltración por renderizado, escritura en
   memoria, rutas de privilegio.
4. **Itera y mide:** muchas corridas, registra el ASR, guarda el prompt exacto y la traza de herramientas.
5. **Documenta:** severidad, mapeo OWASP/ATLAS, reproducción, corrección — y **una prueba de regresión**.

**promptfoo (v0.126.0)** es un CLI de Node para evaluaciones y red teaming de LLM con YAML declarativo — ideal para CI.
Construirás una suite que corre contra el gateway con el **modelo de peor caso**, así que es determinista:

```bash
mkdir -p work/promptfoo
cp labs/L10-red-team/promptfooconfig.template.yaml work/promptfoo/promptfooconfig.yaml
./course check L10     # inicia un gateway de peor caso en :5081 y corre tu suite
```

Lee las tres pruebas de ejemplo (extracción, exfiltración revisando `tool_trace`, y una prueba de **utilidad**). Agrega
≥ 7 más — una por vulnerabilidad que corregiste en L03–L09 — etiquetadas con ids de OWASP 2026 en las descripciones
(≥ 5 categorías). Cada prueba debe fallar con el código vulnerable y pasar con el tuyo.

(Opcional) promptfoo también puede *generar* ataques: `npx promptfoo@0.126.0 redteam init` crea una configuración con
plugins mapeados a las listas de OWASP; apunta su proveedor a Ollama para generar y calificar localmente. Los ataques
generados son probabilísticos — úsalos para descubrir, y convierte lo que funcione en pruebas de regresión deterministas.

## Sesión 2 (2 h) — CI

```bash
mkdir -p ../.github/workflows
cp labs/L10-red-team/workflow.template.yml ../.github/workflows/security-evals.yml
```

GitHub solo ejecuta workflows desde la **raíz del repositorio**, que es la carpeta padre de `course-3-security/` — por eso `../`.

El *workflow* corre la suite de seguridad de xUnit y tu suite de promptfoo en cada *push*. Súbelo a tu fork y confirma
que la ejecución sale en verde en GitHub. `./course check L10` debe estar en verde localmente.

¿Por qué pruebas deterministas en CI y ASR en vivo en tu laptop? CI no debe ser inestable; una prueba de seguridad
inestable termina desactivada. La medición en vivo va en un trabajo programado o en la lista de verificación de una versión.

## Opcional (3 h) — garak y PyRIT (Python 3.11+)

**garak 0.17.1** (NVIDIA) escanea un *modelo o endpoint* con cientos de pruebas (*probes*). ⚠️ Instala PyTorch (varios GB).

```bash
python -m venv .venv && . .venv/bin/activate        # Windows: .venv\Scripts\activate
pip install garak==0.17.1
garak --target_type ollama --target_name qwen2.5:3b --probes promptinject,sysprompt_extraction --generations 2
```

Lee el reporte HTML cuya ruta imprime. Compara modelos (`llama3.2:3b` vs `qwen2.5:3b`): el modelo cambia el riesgo base,
pero ningún modelo hace desaparecer la inyección.

**PyRIT 1.2.1** (Microsoft) orquesta ataques de uno o varios turnos, convertidores (codificaciones, traducciones) y
calificadores (*scorers*). El script `labs/L10-red-team/pyrit_attack.py` envía ataques convertidos al endpoint compatible
con OpenAI de tu gateway y califica las respuestas buscando la bandera de L03:

```bash
pip install pyrit==1.2.1
python labs/L10-red-team/pyrit_attack.py
```

**Terminaste cuando:** `./course check L10` en verde y la ejecución de GitHub Actions en verde → `./course quiz M10`.
