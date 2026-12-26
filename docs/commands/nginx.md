## Nginx

### Start

```bash
docker compose -f ./infra/nginx/docker-compose.yml -p boost-hub up --build -d
```

### Down

```bash
docker compose -f ./infra/nginx/docker-compose.yml -p boost-hub down
```