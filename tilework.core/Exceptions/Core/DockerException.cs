using System.Text.Json;
using System.Text.RegularExpressions;
using Tilework.Core.Enums;

namespace Tilework.Exceptions.Core;

public class DockerException : Exception
{
    public ContainerExceptionType? Type { get; set; } = null;

    private static readonly Dictionary<string, ContainerExceptionType> ErrorPatterns = new()
    {
        [@"failed to bind host port \S+:\d+(/\w+)?: address already in use"] = ContainerExceptionType.PORT_CONFLICT
    };

    public DockerException(string message) : base(BuildExceptionMessage(message, out var parsedMessage))
    {
        Type = DetectExceptionType(parsedMessage);
    }

    private static ContainerExceptionType? DetectExceptionType(string? message)
    {
        if (string.IsNullOrWhiteSpace(message))
            return null;

        foreach (var (pattern, type) in ErrorPatterns)
        {
            if (Regex.IsMatch(message, pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
                TimeSpan.FromMilliseconds(100)))
                return type;
        }

        return null;
    }

    private static string BuildExceptionMessage(string message, out string? parsedMessage)
    {
        parsedMessage = ParseResponseBody(message);
        return parsedMessage ?? message;
    }

    private static string? ParseResponseBody(string message)
    {
        var responseBody = JsonSerializer.Deserialize<ResponseBody>(message);
        return responseBody?.message;
    }
}


public class ResponseBody
{
    public string message { get; set; }
}
