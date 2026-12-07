using BingX.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace BingX.Net.Objects.Models
{
    /// <summary>
    /// Open interest history
    /// </summary>
    public record BingXOpenInterestHistory : BingXTradingStatisticsHistory
    {
        /// <summary>
        /// ["<c>pointInterval</c>"] Sampling interval of the history points, if supplied
        /// </summary>
        [JsonPropertyName("pointInterval")]
        public string? PointInterval { get; set; }
        /// <summary>
        /// ["<c>openInterest</c>"] Latest open interest, if available
        /// </summary>
        [JsonPropertyName("openInterest")]
        public decimal? OpenInterest { get; set; }
        /// <summary>
        /// ["<c>openInterestValue</c>"] Latest open interest value, if available
        /// </summary>
        [JsonPropertyName("openInterestValue")]
        public decimal? OpenInterestValue { get; set; }
        /// <summary>
        /// ["<c>changes</c>"] Changes over preset time ranges
        /// </summary>
        [JsonPropertyName("changes")]
        public BingXOpenInterestChange[] Changes { get; set; } = [];
        /// <summary>
        /// ["<c>points</c>"] Historical open interest points
        /// </summary>
        [JsonPropertyName("points")]
        public BingXOpenInterestHistoryPoint[] Points { get; set; } = [];
    }

    /// <summary>
    /// Open interest change over a preset time range
    /// </summary>
    public record BingXOpenInterestChange
    {
        /// <summary>
        /// ["<c>interval</c>"] Preset time range
        /// </summary>
        [JsonPropertyName("interval")]
        public TradingStatisticsInterval Interval { get; set; }
        /// <summary>
        /// ["<c>changeRate</c>"] Open interest change rate, if available
        /// </summary>
        [JsonPropertyName("changeRate")]
        public decimal? ChangeRate { get; set; }
    }

    /// <summary>
    /// Historical open interest point
    /// </summary>
    public record BingXOpenInterestHistoryPoint
    {
        /// <summary>
        /// ["<c>time</c>"] Point timestamp
        /// </summary>
        [JsonPropertyName("time")]
        public DateTime Timestamp { get; set; }
        /// <summary>
        /// ["<c>openInterest</c>"] Historical open interest
        /// </summary>
        [JsonPropertyName("openInterest")]
        public decimal OpenInterest { get; set; }
        /// <summary>
        /// ["<c>price</c>"] Corresponding price, if available
        /// </summary>
        [JsonPropertyName("price")]
        public decimal? Price { get; set; }
    }
}
