using System.Net;

namespace HomeTask.Front.Services;

public sealed class ApiProblemException : HttpRequestException
{
    public ApiProblemException(HttpStatusCode statusCode)
        : base(CreateStatusMessage(statusCode), null, statusCode)
    {
    }

    public ApiProblemException(HttpStatusCode statusCode, string message)
        : base(message, null, statusCode)
    {
    }

    private static string CreateStatusMessage(HttpStatusCode statusCode)
    {
        var reasonPhrase = statusCode switch
        {
            HttpStatusCode.BadRequest => "Bad Request",
            HttpStatusCode.NotFound => "Not Found",
            HttpStatusCode.Conflict => "Conflict",
            _ => statusCode.ToString()
        };

        return $"Response status code does not indicate success: {(int)statusCode} ({reasonPhrase}).";
    }
}
