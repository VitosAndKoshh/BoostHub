## Frontend

### Start Frontend

```bash
docker compose -f ./frontend/infra/docker-compose.yml -p boost-hub up --build -d
```

## Docker Compose Management

### Stop Frontend Stack

```bash
docker compose -f ./frontend/infra/docker-compose.yml -p boost-hub --env-file ./frontend/infra/.env down
```

### View Running Services

```bash
docker compose -f ./frontend/infra/docker-compose.yml -p boost-hub --env-file ./frontend/infra/.env ps
```

---