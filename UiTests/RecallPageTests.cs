using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace UiTests;

// Tests for the lookup page. IDs match docs/test-cases.md.
public class RecallPageTests
{
    private IWebDriver driver = null!;
    private RecallPage page = null!;

    // Every test starts with a new browser.
    [SetUp]
    public void OpenPage()
    {
        ChromeOptions options = new();
        options.AddArgument("--headless=new");
        driver = new ChromeDriver(options);
        page = new RecallPage(driver);
        page.Open();
    }

    [TearDown]
    public void CloseBrowser()
    {
        driver.Quit();
    }

    [Test]
    [Category("Smoke")]
    public void TC15_VehicleWithRecalls_ShowsTheList()
    {
        page.Search("2016", "Honda", "Civic");

        Assert.That(page.RecallCount, Is.GreaterThan(0));
        Assert.That(page.Result, Is.EqualTo($"{page.RecallCount} recalls for 2016 Honda Civic"));
    }

    // The API returns 400 for this vehicle (defect #1). The page must not show an error.
    [Test]
    [Category("Regression")]
    public void TC16_VehicleWithoutRecalls_ShowsAMessage()
    {
        page.Search("2016", "Honda", "CR-Z");

        Assert.That(page.Result, Is.EqualTo("No recalls found for 2016 Honda CR-Z"));
        Assert.That(page.SpellingHintIsVisible, Is.True);
        Assert.That(page.RecallCount, Is.EqualTo(0));
    }

    // 1949 is the first year allowed.
    [Test]
    [Category("Regression")]
    public void TC17_YearBelowTheMinimum_IsNotSearched()
    {
        page.Search("1948", "Volkswagen", "Volkswagen");

        Assert.That(page.YearError, Is.Not.Empty);
        Assert.That(page.Result, Does.Not.Contain("1948"));
    }
}
