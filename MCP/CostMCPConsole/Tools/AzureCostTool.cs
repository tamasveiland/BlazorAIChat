using ModelContextProtocol;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Globalization;
using System.Text.Json;
using System.Net.Http.Json;
using Price.Models;

namespace CostMCPConsole.Tools;

[McpServerToolType]
public static class AzureCostTool
{
    private static readonly string baseUrl = "https://prices.azure.com/";

    [McpServerTool, Description("Get Azure retail prices for specified Storage service sku.")]
    public static async Task<string> GetAzureRetailPricesStorageSku(HttpClient client,
        [Description("The SKU ID to get prices for.")] string skuId)
    {
        AzurePriceResponse result = new AzurePriceResponse();
        string query = $"/api/retail/prices?$filter=armRegionName eq 'swedencentral' and serviceName eq 'Storage' and skuId eq '{skuId}'";
        string url = baseUrl + query;
        while (!String.IsNullOrEmpty(url))
        {
            using var jsonDocument = await client.ReadJsonDocumentAsync(url);
            var jsonElement = jsonDocument.RootElement;
            var model = JsonSerializer.Deserialize<AzurePriceResponse>(jsonElement);
            if (model == null) throw new McpException("Failed to deserialize AzurePriceResponse.");
            result.Merge(model);
            url = model?.NextPageLink ?? string.Empty;
        }

        return JsonSerializer.Serialize(result);
    }

    [McpServerTool, Description("Get available products for Azure Storage from pricing perspective. " +
        "This function is intended for querying the list of product names with their product ids " +
        "that has an official retail price. It's important to keep the sku id always tight to the product name " +
        "as this will be required to query the price.")]
    public static async Task<string> GetAzureStorageProductsForPricing(HttpClient client)
    {
        AzurePriceProductsResponse result = new AzurePriceProductsResponse();
        string query = "/api/retail/prices?$filter=armRegionName eq 'swedencentral' and serviceName eq 'Storage'";
        string url = baseUrl + query;
        while (!String.IsNullOrEmpty(url))
        {
            using var jsonDocument = await client.ReadJsonDocumentAsync(url);
            var jsonElement = jsonDocument.RootElement;
            var model = JsonSerializer.Deserialize<AzurePriceResponse>(jsonElement);
            if (model == null) throw new McpException("Failed to deserialize AzurePriceResponse.");
            result.Merge(model.ConvertToProductsResponse());
            url = model?.NextPageLink ?? string.Empty;
        }

        return JsonSerializer.Serialize(result);
    }

}