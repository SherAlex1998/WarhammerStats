using Npgsql;

namespace WarhammerStats.Api.Repositories;

public static class DatabaseErrors
{
    public static bool IsDuplicate(Exception exception)
    {
        var databaseError = exception as PostgresException;
        if (databaseError is null) databaseError = exception.InnerException as PostgresException;

        return databaseError?.SqlState == PostgresErrorCodes.UniqueViolation;
    }
}
