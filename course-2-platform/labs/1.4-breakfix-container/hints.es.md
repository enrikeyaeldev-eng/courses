## Pista 1
Constrúyela y ejecútala en segundo plano con un nombre: `docker build -f workspace/1.4/Dockerfile -t lab14 gateway/` y luego `docker run -d --name lab14 -p 8080:8080 lab14`. Ahora `docker ps -a`: ¿sigue corriendo? ¿Qué dice `docker logs lab14`?

## Pista 2
Un contenedor que termina de inmediato normalmente explica por qué en sus logs. Cuando ya se mantenga arriba, busca la línea "Now listening on:": ¿qué puerto usa realmente la app y qué puerto publicaste?

## Pista 3
Hay dos líneas mal: el nombre de la DLL en ENTRYPOINT (el ensamblado es `Gateway.dll`) y `ENV ASPNETCORE_HTTP_PORTS=80` (bórrala; las imágenes de .NET ya usan 8080).
