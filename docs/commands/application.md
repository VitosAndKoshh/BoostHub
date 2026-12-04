## System Complex

### Run system

```bash
docker compose -f ./infra/database/docker-compose.yml -p boost-hub --env-file ./infra/database/.env up --build -d
docker compose -f ./backend/Monolith/infra/service/docker-compose.yml -p boost-hub up --build -d
docker compose -f ./frontend/infra/docker-compose.yml -p boost-hub up --build -d
docker compose -f ./infra/nginx/docker-compose.yml -p boost-hub up --build -d
```

### Run system and db migrations
```bash
docker compose -f ./infra/database/docker-compose.yml -p boost-hub --env-file ./infra/database/.env up --build -d
docker compose -f ./backend/Monolith/infra/migrator/docker-compose.yml -p boost-hub run --build --rm migrator
docker compose -f ./backend/Monolith/infra/service/docker-compose.yml -p boost-hub up --build -d
docker compose -f ./frontend/infra/docker-compose.yml -p boost-hub up --build -d
docker compose -f ./infra/nginx/docker-compose.yml -p boost-hub up --build -d
```

### Stop all containers

```bash
docker compose -f ./infra/database/docker-compose.yml -p boost-hub --env-file ./infra/database/.env down
docker compose -f ./backend/Monolith/infra/migrator/docker-compose.yml -p boost-hub down
docker compose -f ./backend/Monolith/infra/service/docker-compose.yml -p boost-hub down
docker compose -f ./frontend/infra/docker-compose.yml -p boost-hub down
docker compose -f ./infra/nginx/docker-compose.yml -p boost-hub down
```


### Check all containers

```bash
docker ps
```
