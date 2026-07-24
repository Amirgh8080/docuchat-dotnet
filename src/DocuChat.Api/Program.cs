using DocuChat.Application.Services;
using DocuChat.Infrastructure;
using Microsoft.AspNetCore.Http.Features;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSemanticKernel(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddIngestionInfrastructure(builder.Configuration);
builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapHealthChecks("/healthz");

// Cap the raw request body at the Kestrel level for uploads, so an oversized
// body is rejected while streaming in (413) instead of being buffered in full
// before our own size check ever runs.
app.Use(async (context, next) =>
{
    if (HttpMethods.IsPost(context.Request.Method) && context.Request.Path == "/documents")
    {
        var sizeLimitFeature = context.Features.Get<IHttpMaxRequestBodySizeFeature>();
        if (sizeLimitFeature is { IsReadOnly: false })
        {
            // Small overhead allowance for multipart boundary/headers around the file part.
            sizeLimitFeature.MaxRequestBodySize = DocumentUploadLimits.MaxFileSizeBytes + 64 * 1024;
        }
    }

    await next();
});

app.MapPost("/documents", async (
        IFormFile? file,
        IDocumentIngestionService ingestionService,
        CancellationToken cancellationToken) =>
    {
        if (file is null || file.Length == 0)
        {
            return Results.BadRequest(new { error = "No file was uploaded." });
        }

        if (file.Length > DocumentUploadLimits.MaxFileSizeBytes)
        {
            return Results.Json(
                new { error = $"File exceeds the maximum allowed size of {DocumentUploadLimits.MaxFileSizeBytes / (1024 * 1024)} MB." },
                statusCode: StatusCodes.Status413PayloadTooLarge);
        }

        // Never trust the client-supplied path: keep only the basename.
        var fileName = Path.GetFileName(file.FileName);
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return Results.BadRequest(new { error = "File name is required." });
        }

        var extension = Path.GetExtension(fileName);
        if (!DocumentUploadLimits.AllowedExtensions.Contains(extension))
        {
            return Results.BadRequest(new
            {
                error = $"Unsupported file type '{extension}'. Allowed types: {string.Join(", ", DocumentUploadLimits.AllowedExtensions)}."
            });
        }

        try
        {
            await using var stream = file.OpenReadStream();
            var result = await ingestionService.IngestAsync(stream, fileName, cancellationToken);
            return Results.Ok(result);
        }
        catch (NotSupportedException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
        catch (Exception)
        {
            return Results.Json(
                new { error = "Ingestion failed unexpectedly." },
                statusCode: StatusCodes.Status502BadGateway);
        }
    })
    .DisableAntiforgery()
    .Accepts<IFormFile>("multipart/form-data")
    .Produces<IngestResult>(StatusCodes.Status200OK)
    .Produces(StatusCodes.Status400BadRequest)
    .Produces(StatusCodes.Status413PayloadTooLarge)
    .Produces(StatusCodes.Status502BadGateway);

app.Run();

internal static class DocumentUploadLimits
{
    public const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB

    public static readonly HashSet<string> AllowedExtensions =
        new(StringComparer.OrdinalIgnoreCase) { ".pdf", ".txt", ".docx" };
}

public partial class Program;
