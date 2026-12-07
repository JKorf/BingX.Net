using BingX.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace BingX.Net.Objects.Models
{
    /// <summary>
    /// Trading statistics chart metadata
    /// </summary>
    public abstract record BingXTradingStatisticsChart
    {
        /// <summary>
        /// ["<c>symbol</c>"] Trading pair
        /// </summary>
        [JsonPropertyName("symbol")]
        public string Symbol { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>source</c>"] Data source
        /// </summary>
        [JsonPropertyName("source")]
        public string Source { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>updateTime</c>"] Publication time of the data
        /// </summary>
        [JsonPropertyName("updateTime")]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// ["<c>refreshSeconds</c>"] Suggested refresh interval in seconds
        /// </summary>
        [JsonPropertyName("refreshSeconds")]
        public long RefreshSeconds { get; set; }
    }

    /// <summary>
    /// Trading statistics chart covering a time range
    /// </summary>
    public abstract record BingXTradingStatisticsHistory : BingXTradingStatisticsChart
    {
        /// <summary>
        /// ["<c>interval</c>"] Query time range
        /// </summary>
        [JsonPropertyName("interval")]
        public TradingStatisticsInterval Interval { get; set; }
        /// <summary>
        /// ["<c>startTime</c>"] Start of the returned time range
        /// </summary>
        [JsonPropertyName("startTime")]
        public DateTime StartTime { get; set; }
        /// <summary>
        /// ["<c>endTime</c>"] End of the returned time range
        /// </summary>
        [JsonPropertyName("endTime")]
        public DateTime EndTime { get; set; }
    }
}
