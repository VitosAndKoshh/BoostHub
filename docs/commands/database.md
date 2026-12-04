## Database

### Start

```bash
docker compose -f ./infra/database/docker-compose.yml -p boost-hub --env-file ./infra/database/.env up --build -d
```

### Down
```bash
docker compose -f ./infra/database/docker-compose.yml -p boost-hub --env-file ./infra/database/.env down
```

## PgAdmin

### Start PgAdmin

```bash
docker compose -f ./infra/database/docker-compose.dev.yml -f ./infra/database/docker-compose.override.yml -p boost-hub --env-file ./infra/database/.env up --build -d
```

### Start Database and PgAdmin

```bash
docker compose -f ./infra/database/docker-compose.yml -p boost-hub --env-file ./infra/database/.env up --build -d
docker compose -f ./infra/database/docker-compose.dev.yml -f ./infra/database/docker-compose.override.yml -p boost-hub --env-file ./infra/database/.env up --build -d
```

### Stop all
```bash
docker compose -f ./infra/database/docker-compose.yml -p boost-hub --env-file ./infra/database/.env down
docker compose -f ./infra/database/docker-compose.dev.yml -f ./infra/database/docker-compose.override.yml -p boost-hub --env-file ./infra/database/.env down
```

---