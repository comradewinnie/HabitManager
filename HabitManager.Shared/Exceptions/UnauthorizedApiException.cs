namespace HabitManager.Shared.Exceptions;

public sealed class UnauthorizedApiException : Exception  // saģenerēja MI
{
    public string? Detail { get; }
    public bool HasUserMessage => !string.IsNullOrWhiteSpace(Detail);

    public UnauthorizedApiException(string? detail = null) : base(string.IsNullOrWhiteSpace(detail) ? "Request failed with status code 401." : detail)
    {
        Detail = detail;
    }
}