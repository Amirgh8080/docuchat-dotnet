namespace DocuChat.Domain;

public sealed record Chunk(Guid Id, Guid DocumentId, int? Page, string Text, ReadOnlyMemory<float> Embedding);
