using System.Text.Json.Serialization;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Attributes;

namespace BingX.Net.Enums
{
    /// <summary>
    /// Trading statistics query time range
    /// </summary>
    [JsonConverter(typeof(EnumConverter<TradingStatisticsInterval>))]
    public enum TradingStatisticsInterval
    {
        /// <summary>
        /// ["<c>1h</c>"] One hour
        /// </summary>
        [Map("1h")]
        OneHour,
        /// <summary>
        /// ["<c>4h</c>"] Four hours
        /// </summary>
        [Map("4h")]
        FourHours,
        /// <summary>
        /// ["<c>12h</c>"] Twelve hours
        /// </summary>
        [Map("12h")]
        TwelveHours,
        /// <summary>
        /// ["<c>1d</c>"] One day
        /// </summary>
        [Map("1d")]
        OneDay,
        /// <summary>
        /// ["<c>1w</c>"] One week
        /// </summary>
        [Map("1w")]
        OneWeek,
        /// <summary>
        /// ["<c>1M</c>"] One month
        /// </summary>
        [Map("1M")]
        OneMonth,
        /// <summary>
        /// ["<c>3M</c>"] Three months
        /// </summary>
        [Map("3M")]
        ThreeMonths,
        /// <summary>
        /// ["<c>1y</c>"] One year
        /// </summary>
        [Map("1y")]
        OneYear
    }
}
