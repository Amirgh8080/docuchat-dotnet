using System.Net;
using System.Net.Http.Json;
using System.Text;
using DocuChat.Application.Services;

namespace DocuChat.Tests.Api;

public class DocumentsEndpointTests : IClassFixture<DocumentsApiFactory>
{
    private readonly DocumentsApiFactory _factory;

    public DocumentsEndpointTests(DocumentsApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task PostDocuments_TxtFile_ReturnsOkWithIngestResult()
    {
        var client = _factory.CreateClient();
        using var content = BuildMultipartContent("hello world, this is a small test document.", "notes.txt");

        var response = await client.PostAsync("/documents", content);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<IngestResult>();
        Assert.NotNull(result);
        Assert.NotEqual(Guid.Empty, result!.DocumentId);
        Assert.Equal("notes.txt", result.FileName);
        Assert.True(result.ChunkCount > 0);
    }

    [Fact]
    public async Task PostDocuments_DisallowedExtension_ReturnsBadRequest()
    {
        var client = _factory.CreateClient();
        using var content = BuildMultipartContent("not a real binary, just text", "malware.exe");

        var response = await client.PostAsync("/documents", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostDocuments_NoFileField_ReturnsBadRequest()
    {
        var client = _factory.CreateClient();
        using var content = new MultipartFormDataContent();
        content.Add(new StringContent("irrelevant"), "notAFile");

        var response = await client.PostAsync("/documents", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostDocuments_OversizedFile_ReturnsPayloadTooLarge()
    {
        var client = _factory.CreateClient();
        // 10 MB limit; send 11 MB so the handler's explicit size check trips.
        var oversizedText = new string('a', 11 * 1024 * 1024);
        using var content = BuildMultipartContent(oversizedText, "big.txt");

        var response = await client.PostAsync("/documents", content);

        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, response.StatusCode);
    }

    [Fact]
    public async Task PostDocuments_PathTraversalFileName_IsSanitizedAndStillSucceeds()
    {
        var client = _factory.CreateClient();
        using var content = BuildMultipartContent("safe content", "../../evil.txt");

        var response = await client.PostAsync("/documents", content);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<IngestResult>();
        Assert.NotNull(result);
        Assert.Equal("evil.txt", result!.FileName);
    }

    [Fact]
    public async Task PostDocuments_MalformedPdfContent_ReturnsBadGateway()
    {
        // Allowed extension (.pdf) but the bytes are not a real PDF, so PdfPig's parser throws a
        // non-NotSupportedException during ingestion - this must surface as 502, not crash the app.
        var client = _factory.CreateClient();
        using var content = BuildMultipartContent("this is definitely not a valid pdf file", "fake.pdf");

        var response = await client.PostAsync("/documents", content);

        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
    }

    private static MultipartFormDataContent BuildMultipartContent(string fileText, string fileName)
    {
        var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(Encoding.UTF8.GetBytes(fileText));
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("text/plain");
        content.Add(fileContent, "file", fileName);
        return content;
    }
}
