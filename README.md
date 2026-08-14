# Lumo Photos

A runnable full-stack photographer marketplace demo for Finland.

## Start

Requirements:

- Docker Desktop
- About 4 GB of free memory

Run from this folder:

```bash
docker compose up --build
```

Open:

- Website: http://localhost:3000
- API and Swagger: http://localhost:8080/swagger
- Development email inbox: http://localhost:8025
- MinIO console: http://localhost:9001

The first start can take several minutes. PostgreSQL tables and demo data are created automatically.

## Demo accounts

| Role | Email | Password |
| --- | --- | --- |
| Customer | customer@lumo.local | Customer123! |
| Photographer | aino@lumo.local | Photographer123! |
| Admin | admin@lumo.local | Admin12345! |

These accounts are created only in Development mode.

## Test booking

1. Open **Find photographers**.
2. Open a profile.
3. Select **Book this package**.
4. Choose the event details and continue.
5. Sign in with the customer account if needed.
6. Use test card `4242 4242 4242 4242`, any future expiry, and any CVC.

The included payment service is a local test adapter. It never charges a real card.

## Services

- `web`: Next.js and TypeScript
- `api`: ASP.NET Core Web API and Identity
- `db`: PostgreSQL
- `minio`: S3-compatible image storage
- `mailpit`: local email inbox

Public browser requests use the Next.js `/api` proxy. Authentication uses secure HTTP-only cookies outside Development. Money is stored as integer cents. Booking times are stored in UTC and displayed in the Europe/Helsinki timezone.

## Useful commands

```bash
# Stop
docker compose down

# Stop and delete local databases/uploads
docker compose down -v

# View logs
docker compose logs -f web api

# Rebuild one service
docker compose up --build web
```

Run the included tests after the app is running:

```bash
docker run --rm -v "$PWD/tests/e2e:/work" -w /work mcr.microsoft.com/playwright:v1.55.0-noble sh -c "npm install && npm test"
docker run --rm -v "$PWD:/src" -w /src/tests/LumoPhotos.Api.Tests mcr.microsoft.com/dotnet/sdk:9.0 dotnet test
```

## Backup

```bash
docker compose exec db pg_dump -U lumo -d lumo > lumo-backup.sql
docker run --rm -v lumo-photos_minio_data:/data -v "$PWD":/backup alpine tar czf /backup/lumo-images.tar.gz /data
```

## Production notes

- Replace every development secret.
- Put the web and API behind HTTPS.
- Use managed PostgreSQL and object storage with backups.
- Replace the local payment adapter with the Stripe adapter and validate signed webhooks.
- Configure a transactional email provider.
- Set `ASPNETCORE_ENVIRONMENT=Production`. Seeded passwords are blocked outside Development.
- Run database migrations as a deployment step.
