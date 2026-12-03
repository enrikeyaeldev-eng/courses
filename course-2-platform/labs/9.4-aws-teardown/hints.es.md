## Pista 1
`course aws teardown` borra los Services LoadBalancer y los PVC, destruye workspace/9.3, luego workspace/9.2 y al final ejecuta el escaneo de sobrantes. Si el destroy falla a la mitad, ejecútalo de nuevo: Terraform continúa desde el estado.

## Pista 2
Lo que el escaneo siga listando se creó fuera de Terraform (por Kubernetes o a mano). Bórralo con el comando que imprime el escaneo y vuelve a ejecutar `course check 9.4`. Termina revisando la consola de Billing al día siguiente.
