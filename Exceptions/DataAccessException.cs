namespace ProductManagementTest.Exceptions;

public sealed class DataAccessException : Exception
{
    public int? SqlErrorNumber { get; }

    public DataAccessException(string message, Exception innerException, int? sqlErrorNumber = null)
        : base(message, innerException)
    {
        SqlErrorNumber = sqlErrorNumber;
    }
}
