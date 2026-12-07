using BingX.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace BingX.Net.Objects.Models
{
    /// <summary>
    /// Long/short ratio history
    /// </summary>
    public record BingXLongShortRatioHistory : BingXTradingStatisticsHistory
    {
        /// <summary>
        /// ["<c>pointInterval</c>"] Sampling interval of the history points, if supplied
        /// </summary>
        [JsonPropertyName("pointInterval")]
        public string? PointInterval { get; set; }
        /// <summary>
        /// ["<c>series</c>"] Historical series grouped by ratio type
        /// </summary>
        [JsonPropertyName("series")]
        public BingXLongShortRatioSeries[] Series { get; set; } = [];
    }

    /// <summary>
    /// Historical series for one long/short ratio type
    /// </summary>
    public record BingXLongShortRatioSeries
    {
        /// <summary>
        /// ["<c>sourceScope</c>"] Source scope identifier, if supplied
        /// </summary>
        [JsonPropertyName("sourceScope")]
        public int? SourceScope { get; set; }
        /// <summary>
        /// ["<c>exchange</c>"] Exchange identifier, if supplied
        /// </summary>
        [JsonPropertyName("exchange")]
        public string? Exchange { get; set; }
        /// <summary>
        /// ["<c>ratioType</c>"] Ratio type
        /// </summary>
        [JsonPropertyName("ratioType")]
        public LongShortRatioType RatioType { get; set; }
        /// <summary>
        /// ["<c>points</c>"] Historical ratio points
        /// </summary>
        [JsonPropertyName("points")]
        public BingXLongShortRatioPoint[] Points { get; set; } = [];
    }

    /// <summary>
    /// Historical long/short ratio point
    /// </summary>
    public record BingXLongShortRatioPoint
    {
        /// <summary>
        /// ["<c>time</c>"] Point timestamp
        /// </summary>
        [JsonPropertyName("time")]
        public DateTime Timestamp { get; set; }
        /// <summary>
        /// ["<c>ratio</c>"] Long/short ratio
        /// </summary>
        [JsonPropertyName("ratio")]
        public decimal Ratio { get; set; }
    }
}
