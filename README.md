# docuchat-dotnet

The .NET twin of [docuchat-rag](https://github.com/Amirgh8080/docuchat-rag) — the
same cited, grounded document Q&A product, rebuilt idiomatically on **.NET 8** with
**Semantic Kernel** instead of LangChain/FastAPI.

🚧 **Status: milestone 1 only.** This is the solution skeleton — project layout,
Semantic Kernel wired into DI, a health check endpoint, and CI. There is no
ingestion, retrieval, or chat endpoint yet; those land in later milestones (see
Roadmap).

## Architecture

Clean Architecture, mirroring the layering used in
[Eshop-Api](https://github.com/Amirgh8080/Eshop-Api):

```
src/
  DocuChat.Domain           Document, Chunk, Citation, Conversation models
  DocuChat.Application      ingestion + chat orchestration services (🚧 empty — milestone 2+)
  DocuChat.Infrastructure   Semantic Kernel setup (OpenAI / Azure OpenAI connector)
  DocuChat.Api              minimal API host; currently exposes only /healthz
tests/
  DocuChat.Tests            xUnit; WebApplicationFactory-based integration test for /healthz
```

## Configuring the AI provider

Both OpenAI and Azure OpenAI are supported via configuration
(`AiProvider:Provider` = `"OpenAI"` or `"AzureOpenAI"` in `appsettings.json`).
No key ships in the repo. Set your own locally with .NET user secrets (never
committed):

```bash
cd src/DocuChat.Api
dotnet user-secrets init
dotnet user-secrets set "AiProvider:OpenAI:ApiKey" "sk-..."
```

If no key is configured, the app still starts (useful for CI/build checks) — the
Kernel is built without a registered chat completion service, since nothing calls
it yet at this milestone.

## Running locally

```bash
dotnet build
dotnet test
dotnet run --project src/DocuChat.Api
curl http://localhost:5xxx/healthz
```

## Roadmap

- [x] Milestone 1 — solution skeleton, Semantic Kernel wired to DI, `/healthz`, CI
- [ ] Milestone 2 — ingestion pipeline (PDF parsing, chunking 500/50, embeddings, Qdrant upsert), `POST /documents`
- [ ] Milestone 3 — retrieval + grounded streaming chat with citations, `POST /chat`
- [ ] Milestone 4 — conversation memory
- [ ] Milestone 5 — one agentic feature (SK function-calling tool) beyond the Python twin
- [ ] Milestone 6 — Docker Compose (api + Qdrant), deploy, architecture diagram, Python-vs-.NET comparison table
