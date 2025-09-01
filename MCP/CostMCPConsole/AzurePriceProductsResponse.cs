using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Price.Models
{
    public class AzurePriceProductsResponse
    {
        [JsonPropertyName("Items")]
        public List<ProductItem> Items { get; set; }

        [JsonPropertyName("NextPageLink")]
        public string NextPageLink { get; set; }

        [JsonPropertyName("Count")]
        public int Count { get; set; }

        public void Merge(AzurePriceProductsResponse other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));

            if (Items == null) Items = new List<ProductItem>();

            Items.AddRange(other.Items);
            Count += other.Count;
            NextPageLink = other.NextPageLink;
        }

        public void ConvertFrom(AzurePriceResponse other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));

            Items = new List<ProductItem>();
            foreach (var item in other.Items)
            {
                Items.Add(new ProductItem
                {
                    SkuId = item.SkuId,
                    ProductName = item.ProductName,
                    SkuName = item.SkuName
                });
            }
            Count = other.Count;
            NextPageLink = other.NextPageLink;
        }

    }

    public class ProductItem
    {
        [JsonPropertyName("skuId")]
        public string SkuId { get; set; }

        [JsonPropertyName("productName")]
        public string ProductName { get; set; }

        [JsonPropertyName("skuName")]
        public string SkuName { get; set; }

    }
}
