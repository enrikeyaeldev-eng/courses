## Hint 1
`kapp deploy -a lab64 -n lab-6-4 -f app/ -f old/ --kubeconfig-context kind-course --yes`. Here `-n` is where kapp keeps its record of the app. The objects keep the namespace written in their files.

## Hint 2
Version 2 is the same command with only `-f app/` and `--diff-changes`. In the diff, kapp marks `legacy-config` as `delete`. `kubectl apply -f app/` would have left it running forever.

## Hint 3
`kapp inspect -a lab64 -n lab-6-4 --kubeconfig-context kind-course` lists what the app owns. `kapp app-change list …` shows the history.
