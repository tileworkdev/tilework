namespace Tilework.Logging.Models;

public enum LogTextOperator
{
    Contains,
    NotContains
}

public sealed record LogTextFilter(LogTextOperator Operator, string Value);
