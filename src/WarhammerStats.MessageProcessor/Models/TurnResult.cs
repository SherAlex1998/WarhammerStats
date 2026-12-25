namespace WarhammerStats.MessageProcessor.Models;

public enum TurnResult
{
    MessageProcessed,

    MessageFailed,

    QueueIsEmpty,

    ModelIsNotReady,
}
