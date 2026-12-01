#!/usr/bin/env bash
set -eu
CTX=kind-course
kapp deploy -a lab64 -n lab-6-4 -f app/ -f old/ --kubeconfig-context $CTX --yes
kapp deploy -a lab64 -n lab-6-4 -f app/ --diff-changes --kubeconfig-context $CTX --yes
kapp inspect -a lab64 -n lab-6-4 --kubeconfig-context $CTX
kapp app-change list -a lab64 -n lab-6-4 --kubeconfig-context $CTX
