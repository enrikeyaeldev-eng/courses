# The "hello" team's service. They know Docker, not Kubernetes, Helm, Terraform or GitLab CI.
FROM busybox:1.38.0
RUN mkdir -p /www && echo "hello from the golden path" > /www/index.html
USER 65534:65534
EXPOSE 8080
CMD ["httpd", "-f", "-p", "8080", "-h", "/www"]
