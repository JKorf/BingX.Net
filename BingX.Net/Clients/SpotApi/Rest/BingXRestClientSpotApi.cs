using BingX.Net.Clients.MessageHandlers;
using BingX.Net.Interfaces.Clients.SpotApi;
using BingX.Net.Objects.Options;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using Microsoft.Extensions.Logging;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace BingX.Net.Clients.SpotApi
{
    /// <inheritdoc cref="IBingXRestClientSpotApi" />
    internal partial class BingXRestClientSpotApi : BingXRestClientApi, IBingXRestClientSpotApi
    {
        #region fields 
        private readonly Lazy<BingXRestClientSpotSharedApi> _sharedApi;

        protected override ErrorMapping ErrorMapping => BingXErrors.SpotErrors;
        #endregion

        #region Api clients
        /// <inheritdoc />
        public IBingXRestClientSpotApiAccount Account { get; }
        /// <inheritdoc />
        public IBingXRestClientSpotApiExchangeData ExchangeData { get; }
        /// <inheritdoc />
        public IBingXRestClientSpotApiTrading Trading { get; }
        #endregion

        #region constructor/destructor
        internal BingXRestClientSpotApi(ILoggerFactory? loggerFactory, HttpClient? httpClient, BingXRestOptions options)
            : base(loggerFactory, httpClient, options, options.SpotOptions)
        {
            Account = new BingXRestClientSpotApiAccount(this);
            ExchangeData = new BingXRestClientSpotApiExchangeData(_logger, this);
            Trading = new BingXRestClientSpotApiTrading(_logger, this);

            _sharedApi = new(() => new BingXRestClientSpotSharedApi(this));
        }
        #endregion

        protected override IRestMessageHandler MessageHandler => new BingXRestMessageHandler(BingXErrors.SpotErrors);

        /// <inheritdoc />
        protected override Task<HttpResult<DateTime>> GetServerTimestampAsync()
            => ExchangeData.GetServerTimeAsync();

        /// <inheritdoc />
        public IBingXRestClientSpotApiShared SharedClient => _sharedApi.Value;
        /// <inheritdoc />
        public IBingXRestClientSpotSharedApi SharedApi => _sharedApi.Value;

    }
}
