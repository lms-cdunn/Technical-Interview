using Microsoft.Playwright;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SauceDemoTests.Pages
{
    public class InventoryPage
    {
        private readonly IPage _page;
        public InventoryPage(IPage page) => _page = page;

        public async Task<IEnumerable<string>> GetProductNamesAsync()
        {
            var elements = await _page.QuerySelectorAllAsync(".inventory_item_name");
            var names = new List<string>();
            foreach (var element in elements)
            {
                names.Add(await element.InnerTextAsync());
            }
            return names;
        }
    }
}