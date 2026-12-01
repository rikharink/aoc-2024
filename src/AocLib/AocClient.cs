namespace AocLib;

public class AocClient
{
    public static AocClient Shared { get; } = new();

    // Pas aanmaken als er echt gedownload moet worden; meestal staat de input al lokaal.
    private readonly Lazy<HttpClient> _httpClient = new(() => new HttpClient());

    /// <summary>Input als bytes in een geleende buffer; lokaal gecachet bestand of anders downloaden.</summary>
    public InputLease Load(int year, int day)
    {
        var path = GetPath(day);
        try
        {
            // Direct openen: een losse File.Exists kost een extra OS-call (~10 µs).
            return InputLease.FromFile(path);
        }
        catch (Exception e) when (e is FileNotFoundException or DirectoryNotFoundException)
        {
            CacheInput(day, DownloadInput(year, day));
            return InputLease.FromFile(path);
        }
    }

    public string GetInput(int year, int day)
    {
        var path = GetPath(day);
        if (File.Exists(path)) return File.ReadAllText(path);

        var input = DownloadInput(year, day);
        CacheInput(day, input);
        return input;
    }

    private static string GetPath(int day) => Path.Combine("input", $"{day}.txt");

    private static string GetSessionToken()
    {
        var token = Environment.GetEnvironmentVariable("AOC_SESSION_TOKEN");
        if (!string.IsNullOrWhiteSpace(token)) return token;

        if (!File.Exists(".token"))
        {
            throw new InvalidOperationException("Session token not found");
        }

        token = File.ReadAllText(".token");
        if (!string.IsNullOrWhiteSpace(token)) return token;
        throw new InvalidOperationException("Session token not found");
    }

    private string DownloadInput(int year, int day)
    {
        var url = $"https://adventofcode.com/{year}/day/{day}/input";
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Add("Cookie", $"session={GetSessionToken()}");
        var response = _httpClient.Value.Send(request);
        response.EnsureSuccessStatusCode();
        using var reader = new StreamReader(response.Content.ReadAsStream());
        return reader.ReadToEnd();
    }

    private static void CacheInput(int day, string input)
    {
        Directory.CreateDirectory("input");
        File.WriteAllText(GetPath(day), input);
    }
}
