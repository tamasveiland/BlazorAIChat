using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CostMCPConsole.Tools;
using Xunit;

namespace CostMCPConsole.Tests
{

    [Trait("Category", "Unit")]
    public class AzureCostToolTests
    {
        [Fact]
        public async Task GetAzureRetailPricesStorage_ReturnsProducts()
        {

            using var client = new HttpClient() { BaseAddress = new Uri("https://prices.azure.com/") };

            var result = await AzureCostTool.GetAzureStorageProductsForPricing(client);

            Assert.NotNull(result);
        }


    }
}
