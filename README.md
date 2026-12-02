# .NET 8 on Cloudflare Containers

A minimal ASP.NET Core 8 Razor Pages app that runs as a Cloudflare Container, fronted by a Worker.

```
Request -> Worker (src/index.ts) -> Durable Object (Container) -> Kestrel :8080
```

## Endpoints
- `/` home page
- `/Runtime` runtime info
- `/Contact` sample form (server-side validation)
- `/health` health check (JSON)

## Local run
```bash
npm install
npx wrangler dev        # requires Docker running
```

## Auto-deploy on every commit (Workers Builds)
1. Push this repo to GitHub.
2. Cloudflare dashboard -> Workers & Pages -> Create application -> Import a repository.
3. Select the repo and the production branch (e.g. `main`).
4. Settings -> Builds:
   - Build command: `npm ci`
   - Deploy command: `npx wrangler deploy`
   - Root directory: `/` (wrangler.jsonc and Dockerfile are here)
5. Push a commit. Workers Builds builds the Docker image, pushes it to Cloudflare's
   registry and rolls out the container.

The Worker name in `wrangler.jsonc` (`dotnet-container-app`) must match the Worker
name in the dashboard.

## Manual deploy
```bash
npx wrangler login
npx wrangler deploy
```

## Notes
- Containers require the Workers Paid plan.
- Image architecture follows the build host: arm64 locally on Apple Silicon, amd64 on Cloudflare.
- Container disk is ephemeral; use R2/KV/an external DB for persistence.
- The first request after idle triggers a cold start.
