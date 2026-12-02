# Self-test only: a learner spends minutes on the lab, so Prometheus has data by then. Here, send the traffic now and wait for two scrapes.
bash traffic.sh >/dev/null 2>&1; sleep 45
