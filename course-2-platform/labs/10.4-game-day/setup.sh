. "$COURSE_ROOT/bin/lib.sh"
cluster_running || bash "$COURSE_ROOT/platform/kind/cluster.sh" up
ensure_gateway_image 1.0.0
ensure_edge_gateway
delete_ns lab-10-4
k apply -f "$LAB_DIR/scenario/incident.yaml" >/dev/null
cat <<'MSG'

  🔔 PAGE 03:12 — "AI gateway down: https://lab104.localhost:8088 returns errors. Customers report chat
     and document search both failing since the 02:50 deploy."

  You are on call. Start the clock. Everything is in namespace lab-10-4.
  Fix it with kubectl (edit/patch/apply), keep notes as you go, then fill in workspace/10.4/incident.md.
  Do not read labs/10.4-game-day/scenario/ — that is the incident itself.
MSG
