namespace School_Automation.Shared.Services;

using System.Net.Http.Json;

public class SchoolApiClient(HttpClient http)
{
    private string? _token;

    public void SetToken(string? token) => _token = token;
    public bool IsLoggedIn => !string.IsNullOrEmpty(_token);

    private HttpRequestMessage CreateRequest(HttpMethod method, string url)
    {
        var req = new HttpRequestMessage(method, url);
        if (!string.IsNullOrEmpty(_token))
            req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);
        return req;
    }

    public async Task<(bool Ok, string Role, int? RefId, string? Error)> LoginAsync(string username, string password)
    {
        var res = await http.PostAsJsonAsync("api/auth/login", new { Username = username, Password = password });
        if (!res.IsSuccessStatusCode)
            return (false, "", null, "Invalid credentials");

        var data = await res.Content.ReadFromJsonAsync<LoginResponse>();
        if (data?.Token == null) return (false, "", null, "No token returned");

        _token = data.Token;
        return (true, data.Role ?? "", data.ReferenceId, null);
    }

    public async Task<T?> GetAsync<T>(string path)
    {
        using var req = CreateRequest(HttpMethod.Get, path);
        var res = await http.SendAsync(req);
        if (!res.IsSuccessStatusCode) return default;
        return await res.Content.ReadFromJsonAsync<T>();
    }

    private class LoginResponse
    {
        public string? Token { get; set; }
        public string? Role { get; set; }
        public int? ReferenceId { get; set; }
    }
}
