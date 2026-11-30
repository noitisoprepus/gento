namespace gento;

public class OllamaApiClientOptions
{
    public const string DefaultBaseUrl = "http://localhost:11434";
    public const string DefaultModel = "";  // None

    public required string BaseUrl { get; init; }
    public required string Model { get; init; }

    internal static bool IsValidBaseUrl(string? value)
    {
        return Uri.TryCreate(value, UriKind.Absolute, out var uri)
            && uri.Scheme is "http" or "https"
            && uri.UserInfo.Length == 0
            && uri.Query.Length == 0
            && uri.Fragment.Length == 0;
    }
}
