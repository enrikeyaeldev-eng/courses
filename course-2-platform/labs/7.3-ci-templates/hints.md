## Hint 1
A template with inputs has two YAML documents. The first is `spec: { inputs: … }`, then a line containing only `---`, then the jobs. An input without `default:` is required, and GitLab refuses to create the pipeline if it is missing. `options:` lists the only values allowed.

## Hint 2
Inside the jobs, write `$[[ inputs.name ]]`. This is replaced when the file is included, before any job runs, unlike `$VARIABLES`, which are expanded at run time. Quote keys that use it (`"build-$[[ inputs.name ]]":`) and write `needs:` as a block list.

## Hint 3
```yaml
include:
  - local: templates/container-image.yml
    inputs: { name: ai-gateway, context: gateway }
  - local: templates/container-image.yml
    inputs: { name: hello, context: hello, severity: CRITICAL }
```
