. "$COURSE_ROOT/bin/lib.sh"; $TF init -input=false >/dev/null && $TF apply -input=false -auto-approve && eval "$($TF output -raw kubeconfig_command)"
