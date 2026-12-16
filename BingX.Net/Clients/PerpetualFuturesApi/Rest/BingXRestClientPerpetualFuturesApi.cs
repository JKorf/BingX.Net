using BingX.Net.Clients.MessageHandlers;
using BingX.Net.Interfaces.Clients.PerpetualFuturesApi;
using BingX.Net.Interfaces.Clients.SpotApi;
using BingX.Net.Objects.Options;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using Microsoft.Extensions.Logging;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace BingX.Net.Clients.PerpetualFuturesApi
{
    /// <inheritdoc cref="IBingXRestClientPerpetualFuturesApi" />
    internal partial class BingXRestClientPerpetualFuturesApi : BingXRestClientApi, IBingXRestClientPerpetualFuturesApi
    {
        #region fields 
        private readonly Lazy<BingXRestClientPerpetualFuturesSharedApi> _sharedApi;
        protected override ErrorMapping ErrorMapping => BingXErrors.FuturesErrors;
        #endregion

        #region Api clients
        /// <inheritdoc />
        public IBingXRestClientPerpetualFuturesApiAccount Account { get; }
        /// <inheritdoc />
        public IBingXRestClientPerpetualFuturesApiExchangeData ExchangeData { get; }
        /// <inheritdoc />
        public IBingXRestClientPerpetualFuturesApiTrading Trading { get; }
        #endregion

        #region constructor/destructor
        internal BingXRestClientPerpetualFuturesApi(ILoggerFactory? loggerFactory, HttpClient? httpClient, BingXRestOptions options)
            : base(loggerFactory, httpClient, options, options.FuturesOptions)
        {
            Account = new BingXRestClientPerpetualFuturesApiAccount(this);
            ExchangeData = new BingXRestClientPerpetualFuturesApiExchangeData(_logger, this);
            Trading = new BingXRestClientPerpetualFuturesApiTrading(_logger, this);

            _sharedApi = new(() => new BingXRestClientPerpetualFuturesSharedApi(this));
        }

        #endregion

        public IBingXRestClientPerpetualFuturesApiShared SharedClient => _sharedApi.Value;
        public IBingXRestClientPerpetualFuturesSharedApi SharedApi => _sharedApi.Value;

        protected override IRestMessageHandler MessageHandler => new BingXRestMessageHandler(BingXErrors.FuturesErrors);

        /// <inheritdoc />
        protected override Task<HttpResult<DateTime>> GetServerTimestampAsync()
            => ExchangeData.GetServerTimeAsync();
    }
}
