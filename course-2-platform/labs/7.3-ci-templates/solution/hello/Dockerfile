# A second, tiny service — proof that the template works for more than one image.
FROM busybox:1.38.0
RUN mkdir -p /www && echo "hello from the golden path" > /www/index.html
USER 65534:65534
EXPOSE 8080
CMD ["httpd", "-f", "-p", "8080", "-h", "/www"]
