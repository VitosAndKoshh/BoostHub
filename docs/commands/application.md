## Infra

### Start Nginx

```bash
docker compose -f ./infra/docker-compose.yml -p boost-hub up --build -d
```

## System Complex

### Run all system containters

```bash
docker compose -f ./backend/Monolith/infra/docker-compose.yml -p boost-hub --env-file ./backend/Monolith/infra/.env up --build -d
docker compose -f ./frontend/infra/docker-compose.yml -p boost-hub up --build -d
docker compose -f ./infra/docker-compose.yml -p boost-hub up --build -d
```

### Stop all containers

```bash
docker compose -f ./backend/Monolith/infra/docker-compose.yml -p boost-hub --env-file ./backend/Monolith/infra/.env down
docker compose -f ./frontend/infra/docker-compose.yml -p boost-hub down
docker compose -f ./infra/docker-compose.yml -p boost-hub down
```


### Check all containers

```bash
docker ps
```
