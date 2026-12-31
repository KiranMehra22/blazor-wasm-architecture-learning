using System.Net.Http.Json;
using System.Text.Json;

namespace BlazorArchitectureApp.Client.Common;

public class ApiClient
{
    private readonly HttpClient _http;

    public ApiClient(HttpClient http) => _http = http;

    public Task<Result<T>> GetAsync<T>(string url) => ReadAsync<T>(() => _http.GetAsync(url));

    public Task<Result<T>> PutAsync<T, TBody>(string url, TBody body) =>
        ReadAsync<T>(() => _http.PutAsJsonAsync(url, body));

    public async Task<Result> DeleteAsync(string url)
    {
        try
        {
            var response = await _http.DeleteAsync(url);
            return response.IsSuccessStatusCode ? Result.Success() : Result.Failure(Describe(response));
        }
        catch (HttpRequestException)
        {
            return Result.Failure("Unable to reach the server.");
        }
    }

    private static async Task<Result<T>> ReadAsync<T>(Func<Task<HttpResponseMessage>> send)
    {
        try
        {
            var response = await send();
            if (!response.IsSuccessStatusCode) return Result.Failure<T>(Describe(response));

            var value = await response.Content.ReadFromJsonAsync<T>();
            return value is null ? Result.Failure<T>("The server returned no data.") : Result.Success(value);
        }
        catch (HttpRequestException)
        {
            return Result.Failure<T>("Unable to reach the server.");
        }
        catch (JsonException)
        {
            return Result.Failure<T>("The server returned an invalid response.");
        }
    }

    private static string Describe(HttpResponseMessage response) =>
        $"Request failed ({(int)response.StatusCode}).";
}
