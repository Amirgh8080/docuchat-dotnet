namespace DocuChat.Domain;

public sealed record Document(Guid Id, string FileName, DateTimeOffset UploadedAt);
