using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Price.Models
{
    public class AzurePriceResponse
    {
        [JsonPropertyName("BillingCurrency")]
        public string BillingCurrency { get; set; }

        [JsonPropertyName("CustomerEntityId")]
        public string CustomerEntityId { get; set; }

        [JsonPropertyName("CustomerEntityType")]
        public string CustomerEntityType { get; set; }

        [JsonPropertyName("Items")]
        public List<PriceItem> Items { get; set; }

        [JsonPropertyName("NextPageLink")]
        public string NextPageLink { get; set; }

        [JsonPropertyName("Count")]
        public int Count { get; set; }

        public void Merge(AzurePriceResponse other)
        {
            if (other == null) throw new ArgumentNullException(nameof(other));

            if (Items == null) Items = new List<PriceItem>();
            if (String.IsNullOrEmpty(BillingCurrency)) BillingCurrency = other.BillingCurrency;
            if (String.IsNullOrEmpty(CustomerEntityId)) CustomerEntityId = other.CustomerEntityId;
            if (String.IsNullOrEmpty(CustomerEntityType)) CustomerEntityType = other.CustomerEntityType;

            Items.AddRange(other.Items);
            Count += other.Count;
            NextPageLink = other.NextPageLink;
        }

        public AzurePriceProductsResponse ConvertToProductsResponse()
        {
            var other = new AzurePriceProductsResponse
            {
                Items = new List<ProductItem>()
            };
            foreach (var item in Items)
            {
                other.Items.Add(new ProductItem
                {
                    SkuId = item.SkuId,
                    ProductName = item.ProductName,
                    SkuName = item.SkuName
                });
            }
            other.Count = Count;
            other.NextPageLink = NextPageLink;
            return other;
        }

    }

    public class PriceItem
    {
        [JsonPropertyName("currencyCode")]
        public string CurrencyCode { get; set; }

        [JsonPropertyName("tierMinimumUnits")]
        public double TierMinimumUnits { get; set; }

        [JsonPropertyName("retailPrice")]
        public double RetailPrice { get; set; }

        [JsonPropertyName("unitPrice")]
        public double UnitPrice { get; set; }

        [JsonPropertyName("armRegionName")]
        public string ArmRegionName { get; set; }

        [JsonPropertyName("location")]
        public string Location { get; set; }

        [JsonPropertyName("effectiveStartDate")]
        public DateTimeOffset EffectiveStartDate { get; set; }

        [JsonPropertyName("meterId")]
        public Guid MeterId { get; set; }

        [JsonPropertyName("meterName")]
        public string MeterName { get; set; }

        [JsonPropertyName("productId")]
        public string ProductId { get; set; }

        [JsonPropertyName("skuId")]
        public string SkuId { get; set; }

        [JsonPropertyName("productName")]
        public string ProductName { get; set; }

        [JsonPropertyName("skuName")]
        public string SkuName { get; set; }

        [JsonPropertyName("serviceName")]
        public string ServiceName { get; set; }

        [JsonPropertyName("serviceId")]
        public string ServiceId { get; set; }

        [JsonPropertyName("serviceFamily")]
        public string ServiceFamily { get; set; }

        [JsonPropertyName("unitOfMeasure")]
        public string UnitOfMeasure { get; set; }

        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("isPrimaryMeterRegion")]
        public bool IsPrimaryMeterRegion { get; set; }

        [JsonPropertyName("armSkuName")]
        public string ArmSkuName { get; set; }
    }
}
