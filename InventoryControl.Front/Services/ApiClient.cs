using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace InventoryControl.Front.Services;

/// <summary>Клиент Web API: по одному методу на каждую CRUD-операцию контроллера.</summary>
public class ApiClient
{
    private readonly HttpClient _http;
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
        ReferenceHandler = ReferenceHandler.IgnoreCycles
    };

    public ApiClient(HttpClient http) => _http = http;

    public async Task<List<T>> GetAllAsync<T>(string resource)
        => await _http.GetFromJsonAsync<List<T>>($"api/{resource}", Json) ?? new();

    public async Task<T?> GetByIdAsync<T>(string resource, Guid id)
    {
        var response = await _http.GetAsync($"api/{resource}/{id}");
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return default;
        await EnsureOk(response);
        return await response.Content.ReadFromJsonAsync<T>(Json);
    }

    public async Task CreateAsync<T>(string resource, T item)
        => await EnsureOk(await _http.PostAsJsonAsync($"api/{resource}", item, Json));

    public async Task UpdateAsync<T>(string resource, Guid id, T item)
        => await EnsureOk(await _http.PutAsJsonAsync($"api/{resource}/{id}", item, Json));

    public async Task DeleteAsync(string resource, Guid id)
        => await EnsureOk(await _http.DeleteAsync($"api/{resource}/{id}"));

    private static async Task EnsureOk(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        var text = await response.Content.ReadAsStringAsync();
        throw new InvalidOperationException(string.IsNullOrWhiteSpace(text)
            ? $"Ошибка API: {(int)response.StatusCode}" : text.Trim('"'));
    }
}
