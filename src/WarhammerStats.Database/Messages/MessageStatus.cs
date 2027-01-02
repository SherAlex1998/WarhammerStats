namespace WarhammerStats.Database.Messages;

public enum MessageStatus
{
    Received,
    Processing,
    Processed,
    NeedsReview,
    NotRegistration,
    Failed,
    Confirmed,
    Rejected,
    TableTaken,
}
