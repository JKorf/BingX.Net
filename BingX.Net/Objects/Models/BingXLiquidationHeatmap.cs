using CryptoExchange.Net.Converters;
using CryptoExchange.Net.Converters.SystemTextJson;
using System;
using System.Text.Json.Serialization;

namespace BingX.Net.Objects.Models
{
    /// <summary>
    /// Liquidation heatmap and its associated price candles
    /// </summary>
    public record BingXLiquidationHeatmap : BingXTradingStatisticsHistory
    {
        /// <summary>
        /// ["<c>klineInterval</c>"] Interval of the price candles
        /// </summary>
        [JsonPropertyName("klineInterval")]
        public string KlineInterval { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>timeAxis</c>"] Times indexed by the heatmap points
        /// </summary>
        [JsonPropertyName("timeAxis")]
        public DateTime[] TimeAxis { get; set; } = [];
        /// <summary>
        /// ["<c>priceAxis</c>"] Ascending prices indexed by the heatmap points
        /// </summary>
        [JsonPropertyName("priceAxis")]
        public decimal[] PriceAxis { get; set; } = [];
        /// <summary>
        /// ["<c>points</c>"] Liquidation heatmap points
        /// </summary>
        [JsonPropertyName("points")]
        public BingXLiquidationHeatmapPoint[] Points { get; set; } = [];
        /// <summary>
        /// ["<c>maxIntensity</c>"] Maximum intensity among the points
        /// </summary>
        [JsonPropertyName("maxIntensity")]
        public decimal MaxIntensity { get; set; }
        /// <summary>
        /// ["<c>intensityUnit</c>"] Unit of model intensity
        /// </summary>
        [JsonPropertyName("intensityUnit")]
        public string IntensityUnit { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>klines</c>"] Price candles
        /// </summary>
        [JsonPropertyName("klines")]
        public BingXLiquidationHeatmapKline[] Klines { get; set; } = [];
    }

    /// <summary>
    /// Liquidation heatmap point
    /// </summary>
    [JsonConverter(typeof(ArrayConverter<BingXLiquidationHeatmapPoint>))]
    public record BingXLiquidationHeatmapPoint
    {
        /// <summary>
        /// Zero-based index into the time axis
        /// </summary>
        [ArrayProperty(0)]
        public int TimeIndex { get; set; }
        /// <summary>
        /// Zero-based index into the price axis
        /// </summary>
        [ArrayProperty(1)]
        public int PriceIndex { get; set; }
        /// <summary>
        /// Liquidation model intensity
        /// </summary>
        [ArrayProperty(2)]
        public decimal Intensity { get; set; }
    }

    /// <summary>
    /// Price candle included with a liquidation heatmap
    /// </summary>
    public record BingXLiquidationHeatmapKline
    {
        /// <summary>
        /// ["<c>time</c>"] Candle timestamp
        /// </summary>
        [JsonPropertyName("time")]
        public DateTime Timestamp { get; set; }
        /// <summary>
        /// ["<c>open</c>"] Open price
        /// </summary>
        [JsonPropertyName("open")]
        public decimal OpenPrice { get; set; }
        /// <summary>
        /// ["<c>high</c>"] High price
        /// </summary>
        [JsonPropertyName("high")]
        public decimal HighPrice { get; set; }
        /// <summary>
        /// ["<c>low</c>"] Low price
        /// </summary>
        [JsonPropertyName("low")]
        public decimal LowPrice { get; set; }
        /// <summary>
        /// ["<c>close</c>"] Close price
        /// </summary>
        [JsonPropertyName("close")]
        public decimal ClosePrice { get; set; }
    }
}
