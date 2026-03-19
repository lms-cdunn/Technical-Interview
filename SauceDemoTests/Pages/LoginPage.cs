using Microsoft.Playwright;
using System.Threading.Tasks;
using SauceDemoTests;

namespace SauceDemoTests.Pages
{
    public class LoginPage
    {
        private readonly IPage _page;
        public LoginPage(IPage page) => _page = page;

        public async Task NavigateAsync() =>
            await _page.GotoAsync(Configuration.Settings.BaseUrl);

        public async Task LoginAsync(string username, string password)
        {
            await _page.FillAsync("#user-name", username);
            await _page.FillAsync("#password", password);
            await _page.ClickAsync("#login-button");
        }

        public async Task<string> GetErrorMessageAsync()
        {
            var error = await _page.QuerySelectorAsync("[data-test='error']");
            return error != null ? await error.InnerTextAsync() : string.Empty;
        }
    }
}