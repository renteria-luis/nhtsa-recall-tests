using System.Diagnostics;
using System.Net;
using NUnit.Framework;

namespace RecallApiTests;

// GET /recalls/recallsByVehicle. IDs match docs/test-cases.md.
public class RecallsByVehicleTests
{
    [Test]
    [Category("Smoke")]
    public async Task TC01_KnownVehicle_ReturnsOnlyItsRecalls()
    {
        HttpResponseMessage response = await RecallsApi.SearchByVehicle("honda", "civic", "2016");
        RecallResponse body = await RecallsApi.ReadBody(response);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(body.Results, Is.Not.Empty);
        Assert.That(body.Count, Is.EqualTo(body.Results.Count));
        foreach (Recall recall in body.Results)
        {
            Assert.That(recall.Make, Is.EqualTo("HONDA"));
            Assert.That(recall.Model, Is.EqualTo("CIVIC"));
            Assert.That(recall.ModelYear, Is.EqualTo("2016"));
        }
    }

    [Test]
    [Category("Smoke")]
    public async Task TC02_EveryRecall_HasTheFieldsAnOwnerNeeds()
    {
        HttpResponseMessage response = await RecallsApi.SearchByVehicle("honda", "civic", "2016");
        RecallResponse body = await RecallsApi.ReadBody(response);

        Assert.That(body.Results, Is.Not.Empty);
        foreach (Recall recall in body.Results)
        {
            Assert.That(recall.NHTSACampaignNumber, Is.Not.Empty);
            Assert.That(recall.Component, Is.Not.Empty);
            Assert.That(recall.Summary, Is.Not.Empty);
            Assert.That(recall.Consequence, Is.Not.Empty);
            Assert.That(recall.Remedy, Is.Not.Empty);
        }
    }

    // Same vehicle in upper, lower and mixed case.
    [TestCase("HONDA", "CIVIC")]
    [TestCase("honda", "civic")]
    [TestCase("Honda", "Civic")]
    [Category("Regression")]
    public async Task TC03_LetterCase_DoesNotChangeTheVehicle(string make, string model)
    {
        HttpResponseMessage response = await RecallsApi.SearchByVehicle(make, model, "2016");
        RecallResponse body = await RecallsApi.ReadBody(response);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(body.Results, Is.Not.Empty);
        Assert.That(body.Results.All(recall => recall.Model == "CIVIC"), Is.True);
    }

    // 1949 is the first model year listed by the API.
    [TestCase("1949", true)]
    [TestCase("1948", false)]
    [Category("Regression")]
    public async Task TC04_FirstModelYear_IsTheLowerBoundary(string modelYear, bool hasRecalls)
    {
        HttpResponseMessage response = await RecallsApi.SearchByVehicle("volkswagen", "volkswagen", modelYear);
        RecallResponse body = await RecallsApi.ReadBody(response);

        Assert.That(body.Count > 0, Is.EqualTo(hasRecalls));
    }

    // One invalid value per row.
    [TestCase("notamake", "civic", "2016")]
    [TestCase("honda", "notamodel", "2016")]
    [TestCase("honda", "civic", "abcd")]
    [Category("Regression")]
    public async Task TC06_InvalidValue_ReturnsBadRequestAndNoRecalls(string make, string model, string modelYear)
    {
        HttpResponseMessage response = await RecallsApi.SearchByVehicle(make, model, modelYear);
        RecallResponse body = await RecallsApi.ReadBody(response);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(body.Results, Is.Empty);
    }

    // Defect #1. The status should be 200.
    // Asserts the current response, so it fails when the API is fixed.
    [Test]
    [Category("Regression")]
    public async Task TC07_RealVehicleWithoutRecalls_ReturnsBadRequest()
    {
        HttpResponseMessage response = await RecallsApi.SearchByVehicle("honda", "cr-z", "2016");
        RecallResponse body = await RecallsApi.ReadBody(response);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(body.Count, Is.EqualTo(0));
        Assert.That(body.Message, Is.EqualTo("Results returned successfully"));
    }

    [Test]
    [Category("Smoke")]
    public async Task TC13_Search_AnswersInUnder30Seconds()
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        await RecallsApi.SearchByVehicle("honda", "civic", "2016");
        stopwatch.Stop();

        Assert.That(stopwatch.Elapsed, Is.LessThan(TimeSpan.FromSeconds(30)));
    }
}
