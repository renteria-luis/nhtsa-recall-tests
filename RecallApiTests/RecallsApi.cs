using System.Text.Json;

namespace RecallApiTests;

// Sends all the requests. The base URL is only here.
public static class RecallsApi
{
    private const string BaseUrl = "https://api.nhtsa.gov/recalls";

    // Shared by all tests to reuse connections.
    private static readonly HttpClient Client = new();

    public static Task<HttpResponseMessage> SearchByVehicle(string make, string model, string modelYear)
    {
        // EscapeDataString encodes spaces and symbols like &.
        string query = $"make={Uri.EscapeDataString(make)}"
                     + $"&model={Uri.EscapeDataString(model)}"
                     + $"&modelYear={Uri.EscapeDataString(modelYear)}";
        return Client.GetAsync($"{BaseUrl}/recallsByVehicle?{query}");
    }

    public static Task<HttpResponseMessage> SearchByCampaign(string campaignNumber)
    {
        return Client.GetAsync($"{BaseUrl}/campaignNumber?campaignNumber={Uri.EscapeDataString(campaignNumber)}");
    }

    public static async Task<RecallResponse> ReadBody(HttpResponseMessage response)
    {
        string json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<RecallResponse>(json)!;
    }
}
