# Golden path feedback (hello team)

- **Slowed me down:** I had to find out myself that the probe path must answer 200. My service had no `/healthz`, so I guessed `/`.
- **Improvement:** the scaffold could ask for the probe path (with a default of `/`) and run `helm template` once to show me the result.
- **Worked well:** I never touched YAML for Kubernetes. Build, scan and deploy took three commands.
