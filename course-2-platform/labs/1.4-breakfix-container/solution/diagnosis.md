# Diagnosis

## Problem 1
- Symptom: the container exits immediately; `docker ps -a` shows "Exited (1)".
- Evidence (command + output line): `docker logs lab14` → "The application '/app/AiGateway.dll' does not exist."
- Cause: ENTRYPOINT names AiGateway.dll, but the project's assembly is Gateway.dll.

## Problem 2
- Symptom: after fixing the DLL name the container runs, but port 8080 does not answer.
- Evidence (command + output line): `docker logs lab14` → "Now listening on: http://[::]:80"
- Cause: ENV ASPNETCORE_HTTP_PORTS=80 overrides the image default (8080), so the app listens on 80 while 8080 is published.
