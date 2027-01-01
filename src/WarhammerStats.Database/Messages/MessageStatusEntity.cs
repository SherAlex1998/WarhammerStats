namespace WarhammerStats.Database.Messages;

public sealed class MessageStatusEntity
{
    public MessageStatus Id { get; set; }

    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
}
