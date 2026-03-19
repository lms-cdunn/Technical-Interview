using Reqnroll;
using Microsoft.Playwright;
using SauceDemoTests.Pages;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;

namespace SauceDemoTests.Steps
{
    [Binding]
    public class LoginSteps
    {
        private readonly ScenarioContext _scenarioContext;
        private IPage _page;
        private LoginPage _loginPage;
        private InventoryPage _inventoryPage;

        public LoginSteps(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
        }

        [Given(@"I am on the login page")]
        public async Task GivenIAmOnTheLoginPage()
        {
            _page = (IPage)_scenarioContext["Page"];
            _loginPage = new LoginPage(_page);
            _inventoryPage = new InventoryPage(_page);
            await _loginPage.NavigateAsync();
        }

        [When(@"I login with username ""(.*)"" and password ""(.*)""")]
        public async Task WhenILogin(string username, string password)
        {
            await _loginPage.LoginAsync(username, password);
        }

        [Then(@"I should see all product names on the inventory page")]
        public async Task ThenIShouldSeeAllProductNames()
        {
            var productNames = await _inventoryPage.GetProductNamesAsync();
            Assert.That(productNames.Any(), Is.True, "No products found on inventory page.");
        }

        [Then(@"I should see an error message ""(.*)""")]
        public async Task ThenIShouldSeeErrorMessage(string expectedMessage)
        {
            var actualMessage = await _loginPage.GetErrorMessageAsync();
            Assert.That(actualMessage, Is.EqualTo(expectedMessage));
        }
    }
}