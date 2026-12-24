using System.Net;
using NUnit.Framework;

namespace RecallApiTests;

// GET /recalls/campaignNumber. IDs match docs/test-cases.md.
public class CampaignNumberTests
{
    // An unknown number returns 200 with no results.
    [TestCase("16V526000", true)]
    [TestCase("99V999999", false)]
    [Category("Smoke")]
    public async Task TC10_CampaignNumber_ReturnsOnlyThatCampaign(string campaignNumber, bool exists)
    {
        HttpResponseMessage response = await RecallsApi.SearchByCampaign(campaignNumber);
        RecallResponse body = await RecallsApi.ReadBody(response);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(body.Count, Is.EqualTo(body.Results.Count));
        Assert.That(body.Count > 0, Is.EqualTo(exists));
        Assert.That(body.Results.All(recall => recall.NHTSACampaignNumber == campaignNumber), Is.True);
    }
}
