using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace BomgadoPrice.Pages;

public class Index_Tests : BomgadoPriceWebTestBase
{
    [Fact]
    public async Task Welcome_Page()
    {
        var response = await GetResponseAsStringAsync("/");
        response.ShouldNotBeNull();
    }
}
