using System.Text.Json.Serialization;

namespace RecallApiTests;

// JSON body returned by the API.
public class RecallResponse
{
    public int Count { get; set; }
    public string Message { get; set; } = "";

    // Lower case in the JSON, unlike Count and Message.
    [JsonPropertyName("results")]
    public List<Recall> Results { get; set; } = [];
}

// One recall, with only the fields used in the tests.
public class Recall
{
    public string Make { get; set; } = "";
    public string Model { get; set; } = "";
    public string ModelYear { get; set; } = "";
    public string NHTSACampaignNumber { get; set; } = "";
    public string Component { get; set; } = "";
    public string Summary { get; set; } = "";
    public string Consequence { get; set; } = "";
    public string Remedy { get; set; } = "";
}
