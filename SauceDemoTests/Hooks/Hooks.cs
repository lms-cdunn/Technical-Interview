using Reqnroll;
using Microsoft.Playwright;
using System.Threading.Tasks;

namespace SauceDemoTests.Hooks
{
    [Binding]
    public class Hooks
    {
        private readonly ScenarioContext _scenarioContext;

        public Hooks(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [BeforeScenario]
        public async Task Setup()
        {
            var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = false });
            var page = await browser.NewPageAsync();

            _scenarioContext["Playwright"] = playwright;
            _scenarioContext["Browser"] = browser;
            _scenarioContext["Page"] = page;
        }

        [AfterScenario]
        public async Task TearDown()
        {
            if (_scenarioContext.TryGetValue("Browser", out var browserObj) && browserObj is IBrowser browser)
            {
                await browser.CloseAsync();
            }
            if (_scenarioContext.TryGetValue("Playwright", out var playwrightObj) && playwrightObj is IPlaywright playwright)
            {
                playwright.Dispose();
            }
        }
    }
}