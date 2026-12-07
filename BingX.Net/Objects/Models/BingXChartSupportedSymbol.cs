using System.Text.Json.Serialization;

namespace BingX.Net.Objects.Models
{
    /// <summary>
    /// Symbol supported by the trading statistics charts
    /// </summary>
    public record BingXChartSupportedSymbol
    {
        /// <summary>
        /// ["<c>symbol</c>"] Trading pair
        /// </summary>
        [JsonPropertyName("symbol")]
        public string Symbol { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>chartSupport</c>"] Supported charts
        /// </summary>
        [JsonPropertyName("chartSupport")]
        public BingXChartSupport ChartSupport { get; set; } = new();
    }

    /// <summary>
    /// Trading statistics charts supported for a symbol
    /// </summary>
    public record BingXChartSupport
    {
        /// <summary>
        /// ["<c>liquidationHeatmap</c>"] Whether the liquidation heatmap is supported
        /// </summary>
        [JsonPropertyName("liquidationHeatmap")]
        public bool LiquidationHeatmap { get; set; }
        /// <summary>
        /// ["<c>liquidationLevels</c>"] Whether liquidation levels are supported
        /// </summary>
        [JsonPropertyName("liquidationLevels")]
        public bool LiquidationLevels { get; set; }
        /// <summary>
        /// ["<c>openInterestHistory</c>"] Whether open interest history is supported
        /// </summary>
        [JsonPropertyName("openInterestHistory")]
        public bool OpenInterestHistory { get; set; }
        /// <summary>
        /// ["<c>liquidationStatistics</c>"] Whether liquidation statistics are supported
        /// </summary>
        [JsonPropertyName("liquidationStatistics")]
        public bool LiquidationStatistics { get; set; }
        /// <summary>
        /// ["<c>longShortRatio</c>"] Whether long/short ratio history is supported
        /// </summary>
        [JsonPropertyName("longShortRatio")]
        public bool LongShortRatio { get; set; }
    }
}
