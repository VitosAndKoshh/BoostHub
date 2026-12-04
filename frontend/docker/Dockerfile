FROM nginx:alpine

COPY infra/nginx/nginx.conf /etc/nginx/conf.d/default.conf
COPY app/public/ /usr/share/nginx/html/

EXPOSE 80

CMD ["nginx", "-g", "daemon off;"]