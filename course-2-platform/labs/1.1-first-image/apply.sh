# What the learner does: build the image from the workspace Dockerfile.
docker build -q -f Dockerfile -t ai-gateway:dev "$COURSE_ROOT/gateway"
