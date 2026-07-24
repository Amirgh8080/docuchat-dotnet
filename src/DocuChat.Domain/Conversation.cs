namespace DocuChat.Domain;

public sealed record ChatTurn(string Role, string Content, IReadOnlyList<Citation> Sources);

public sealed record Conversation(Guid Id, List<ChatTurn> Turns);
