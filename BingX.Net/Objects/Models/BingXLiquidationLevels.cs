using System.Text.Json.Serialization;

namespace BingX.Net.Objects.Models
{
    /// <summary>
    /// Liquidation model intensity by price level
    /// </summary>
    public record BingXLiquidationLevels : BingXTradingStatisticsChart
    {
        /// <summary>
        /// ["<c>currentPrice</c>"] Current price
        /// </summary>
        [JsonPropertyName("currentPrice")]
        public decimal CurrentPrice { get; set; }
        /// <summary>
        /// ["<c>intensityUnit</c>"] Unit of model intensity
        /// </summary>
        [JsonPropertyName("intensityUnit")]
        public string IntensityUnit { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>points</c>"] Liquidation levels in ascending price order
        /// </summary>
        [JsonPropertyName("points")]
        public BingXLiquidationLevel[] Points { get; set; } = [];
    }

    /// <summary>
    /// Liquidation intensity at a price level
    /// </summary>
    public record BingXLiquidationLevel
    {
        /// <summary>
        /// ["<c>price</c>"] Price level
        /// </summary>
        [JsonPropertyName("price")]
        public decimal Price { get; set; }
        /// <summary>
        /// ["<c>currentIntensity</c>"] Model intensity at this price level
        /// </summary>
        [JsonPropertyName("currentIntensity")]
        public decimal CurrentIntensity { get; set; }
        /// <summary>
        /// ["<c>cumulativeLong</c>"] Cumulative long model intensity, null above the current price
        /// </summary>
        [JsonPropertyName("cumulativeLong")]
        public decimal? CumulativeLong { get; set; }
        /// <summary>
        /// ["<c>cumulativeShort</c>"] Cumulative short model intensity, null below the current price
        /// </summary>
        [JsonPropertyName("cumulativeShort")]
        public decimal? CumulativeShort { get; set; }
    }
}
