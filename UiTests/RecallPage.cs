using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace UiTests;

// Page object for the lookup page. The locators are only here.
public class RecallPage
{
    private readonly IWebDriver driver;
    private readonly WebDriverWait wait;

    public RecallPage(IWebDriver driver)
    {
        this.driver = driver;
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));
    }

    public string Result => driver.FindElement(By.Id("result")).Text;

    public int RecallCount => driver.FindElements(By.CssSelector("#recalls .recall")).Count;

    public bool SpellingHintIsVisible => driver.FindElement(By.Id("empty")).Displayed;

    public string? YearError => driver.FindElement(By.Id("year")).GetDomProperty("validationMessage");

    public void Open()
    {
        string path = Path.Combine(TestContext.CurrentContext.TestDirectory, "site", "index.html");
        driver.Navigate().GoToUrl(new Uri(path));
    }

    public void Search(string year, string make, string model)
    {
        Fill("year", year);
        Fill("make", make);
        Fill("model", model);
        driver.FindElement(By.Id("search")).Click();

        // The panel has the class "checking" until the API answers.
        wait.Until(d => d.FindElements(By.CssSelector("#panel.checking")).Count == 0);
    }

    private void Fill(string id, string text)
    {
        IWebElement field = driver.FindElement(By.Id(id));
        field.Clear();
        field.SendKeys(text);
    }
}
