## Pista 1
Una plantilla con inputs tiene dos documentos YAML. El primero es `spec: { inputs: … }`, después una línea que contiene solo `---`, y después los jobs. Un input sin `default:` es obligatorio, y GitLab se niega a crear el pipeline si falta. `options:` lista los únicos valores permitidos.

## Pista 2
Dentro de los jobs, escribe `$[[ inputs.name ]]`. Se reemplaza al incluir el archivo, antes de que se ejecute ningún job, a diferencia de las `$VARIABLES`, que se expanden en tiempo de ejecución. Pon entre comillas las claves que lo usan (`"build-$[[ inputs.name ]]":`) y escribe `needs:` como lista en bloque.

## Pista 3
```yaml
include:
  - local: templates/container-image.yml
    inputs: { name: ai-gateway, context: gateway }
  - local: templates/container-image.yml
    inputs: { name: hello, context: hello, severity: CRITICAL }
```
