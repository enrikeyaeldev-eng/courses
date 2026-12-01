## Hint 1
Build and run it detached with a name: `docker build -f workspace/1.4/Dockerfile -t lab14 gateway/` then `docker run -d --name lab14 -p 8080:8080 lab14`. Now `docker ps -a` — is it still running? What does `docker logs lab14` say?

## Hint 2
A container that exits at once usually prints why in its logs. Once it stays up, look for the line "Now listening on:" — which port does the app actually use, and which port did you publish?

## Hint 3
Two lines are wrong: the ENTRYPOINT DLL name (the assembly is `Gateway.dll`) and `ENV ASPNETCORE_HTTP_PORTS=80` (delete it; the .NET images already use 8080).
