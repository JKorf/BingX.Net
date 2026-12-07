using BingX.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace BingX.Net.Objects.Models
{
    /// <summary>
    /// Long and short liquidation statistics
    /// </summary>
    public record BingXLiquidationStatistics : BingXTradingStatisticsHistory
    {
        /// <summary>
        /// ["<c>pointInterval</c>"] Sampling interval of the history points, if supplied
        /// </summary>
        [JsonPropertyName("pointInterval")]
        public string? PointInterval { get; set; }
        /// <summary>
        /// ["<c>overview</c>"] Liquidation totals over preset time ranges
        /// </summary>
        [JsonPropertyName("overview")]
        public BingXLiquidationOverview[] Overview { get; set; } = [];
        /// <summary>
        /// ["<c>points</c>"] Historical liquidation amounts
        /// </summary>
        [JsonPropertyName("points")]
        public BingXLiquidationStatisticsPoint[] Points { get; set; } = [];
    }

    /// <summary>
    /// Liquidation totals over a preset time range
    /// </summary>
    public record BingXLiquidationOverview
    {
        /// <summary>
        /// ["<c>interval</c>"] Preset time range
        /// </summary>
        [JsonPropertyName("interval")]
        public TradingStatisticsInterval Interval { get; set; }
        /// <summary>
        /// ["<c>longLiquidation</c>"] Long liquidation amount, if available
        /// </summary>
        [JsonPropertyName("longLiquidation")]
        public decimal? LongLiquidation { get; set; }
        /// <summary>
        /// ["<c>shortLiquidation</c>"] Short liquidation amount, if available
        /// </summary>
        [JsonPropertyName("shortLiquidation")]
        public decimal? ShortLiquidation { get; set; }
        /// <summary>
        /// ["<c>totalLiquidation</c>"] Total liquidation amount, if available
        /// </summary>
        [JsonPropertyName("totalLiquidation")]
        public decimal? TotalLiquidation { get; set; }
    }

    /// <summary>
    /// Historical liquidation amounts at a point in time
    /// </summary>
    public record BingXLiquidationStatisticsPoint
    {
        /// <summary>
        /// ["<c>time</c>"] Point timestamp
        /// </summary>
        [JsonPropertyName("time")]
        public DateTime Timestamp { get; set; }
        /// <summary>
        /// ["<c>longLiquidation</c>"] Long liquidation amount
        /// </summary>
        [JsonPropertyName("longLiquidation")]
        public decimal LongLiquidation { get; set; }
        /// <summary>
        /// ["<c>shortLiquidation</c>"] Short liquidation amount
        /// </summary>
        [JsonPropertyName("shortLiquidation")]
        public decimal ShortLiquidation { get; set; }
        /// <summary>
        /// ["<c>price</c>"] Corresponding price, if available
        /// </summary>
        [JsonPropertyName("price")]
        public decimal? Price { get; set; }
    }
}
