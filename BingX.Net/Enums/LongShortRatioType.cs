using System.Text.Json.Serialization;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Attributes;

namespace BingX.Net.Enums
{
    /// <summary>
    /// Long/short ratio type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<LongShortRatioType>))]
    public enum LongShortRatioType
    {
        /// <summary>
        /// ["<c>ACCOUNT</c>"] Account ratio
        /// </summary>
        [Map("ACCOUNT")]
        Account,
        /// <summary>
        /// ["<c>USER</c>"] User ratio
        /// </summary>
        [Map("USER")]
        User,
        /// <summary>
        /// ["<c>POSITION</c>"] Position ratio
        /// </summary>
        [Map("POSITION")]
        Position
    }
}
