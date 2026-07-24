# docuchat-dotnet

The .NET twin of [docuchat-rag](https://github.com/Amirgh8080/docuchat-rag) — the
same cited, grounded document Q&A product, rebuilt idiomatically on **.NET 8** with
**Semantic Kernel** instead of LangChain/FastAPI.

🚧 **Status: milestones 1–2 done.** The solution skeleton (Semantic Kernel wired
into DI, `/healthz`, CI) is in place, and the document ingestion pipeline —
parsing, chunking, embeddings, and vector storage behind `POST /documents` — is
now implemented. There is still no retrieval or chat endpoint; grounded,
cited answers land in milestone 3 (see Roadmap).

## Architecture

Clean Architecture, mirroring the layering used in
[Eshop-Api](https://github.com/Amirgh8080/Eshop-Api):

```
src/
  DocuChat.Domain           Document, Chunk, Citation, Conversation models
  DocuChat.Application      Ingestion orchestration (DocumentIngestionService),
                            chunking (500/50 sliding window), and the
                            IDocumentParser / IEmbeddingService / IChunkVectorStore
                            abstractions. Chat orchestration is still 🚧 — milestone 3+.
  DocuChat.Infrastructure   Semantic Kernel setup (OpenAI / Azure OpenAI connector);
                            document parsers (PDF via PdfPig, TXT, DOCX via
                            DocumentFormat.OpenXml); an OpenAI/Azure OpenAI embedding
                            service; a Qdrant-backed chunk vector store
                            (CommunityToolkit.VectorData.Qdrant).
  DocuChat.Api              minimal API host; exposes /healthz and POST /documents
                            (document upload + ingestion).
tests/
  DocuChat.Tests            xUnit — unit and integration tests, including a
                            Testcontainers-based Qdrant test.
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

The embedding service used during ingestion (`Embedding` section in
`appsettings.json`: `ModelId`, default `text-embedding-3-small`, and
`Dimensions`, default `1536`, which must match the Qdrant collection's vector
size) reuses the **same** `AiProvider:OpenAI:ApiKey` /
`AiProvider:AzureOpenAI:{Endpoint,ApiKey}` credentials configured above — there
is no separate embedding API key to set. For Azure OpenAI, `Embedding:ModelId`
is used as the embedding *deployment* name.

## Document ingestion

`POST /documents` accepts a `multipart/form-data` upload with the file in a
form field named `file`. Validation, in order:

1. File required and non-empty → otherwise `400`.
2. File size over 10 MB → `413` (also enforced at the Kestrel level, so very
   large uploads may be rejected with an empty body before reaching the handler).
3. Filename is sanitized to its basename (path traversal is stripped).
4. Extension must be one of `.pdf`, `.txt`, `.docx` → otherwise `400`.

On success the file is parsed page-by-page (real page numbers are preserved for
PDFs, for later use in citations), split into 500-char chunks with 50-char
overlap (the same `chunk_size`/`chunk_overlap` contract shared with the Python
twin, docuchat-rag), embedded, and upserted into Qdrant. Response:

- `200 OK` — `{ "documentId": "<guid>", "fileName": "<string>", "chunkCount": <int> }`
- `400 Bad Request` — missing/empty file, missing filename, disallowed extension,
  or an internally unsupported file type — `{ "error": "<message>" }`
- `413 Payload Too Large` — file exceeds 10 MB
- `502 Bad Gateway` — any other ingestion failure (e.g. embedding provider or
  Qdrant unreachable) — `{ "error": "Ingestion failed unexpectedly." }`

## Running locally

Qdrant must be running for ingestion to actually store anything (the API still
starts and serves `/healthz` without it):

```bash
docker run -p 6333:6333 -p 6334:6334 qdrant/qdrant
```

Then, with an embedding-capable API key configured via user-secrets (see above):

```bash
dotnet build
dotnet test
dotnet run --project src/DocuChat.Api
curl http://localhost:5000/healthz
curl -F "file=@sample.txt" http://localhost:5000/documents
```

## Roadmap

- [x] Milestone 1 — solution skeleton, Semantic Kernel wired to DI, `/healthz`, CI
- [x] Milestone 2 — ingestion pipeline (PDF/TXT/DOCX parsing, chunking 500/50, embeddings, Qdrant upsert), `POST /documents`
- [ ] Milestone 3 — retrieval + grounded streaming chat with citations, `POST /chat`
- [ ] Milestone 4 — conversation memory
- [ ] Milestone 5 — one agentic feature (SK function-calling tool) beyond the Python twin
- [ ] Milestone 6 — Docker Compose (api + Qdrant), deploy, architecture diagram, Python-vs-.NET comparison table
