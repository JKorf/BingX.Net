using BingX.Net.Enums;
using BingX.Net.Interfaces.Clients.SpotApi;
using BingX.Net.Objects.Models;
using CryptoExchange.Net;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace BingX.Net.Clients.SpotApi
{
    internal partial class BingXSocketClientSpotSharedApi
    {
        #region Subscribe Incremental Order Book

        public SubscribeIncrementalOrderBookOptions SubscribeIncrementalOrderBookOptions { get; } = new SubscribeIncrementalOrderBookOptions(_exchangeName, false, [], true, SharedOrderBookSubscriptionType.SnapshotThenIncremental);
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToIncrementalOrderBookUpdatesAsync(SubscribeOrderBookRequest request, Action<DataEvent<SharedIncrementalOrderBook>> handler, CancellationToken ct)
        {
            var validationError = SubscribeIncrementalOrderBookOptions.ValidateRequest(request, this);
            if (validationError != null)
                return WebSocketResult.Fail<UpdateSubscription>(Exchange, validationError);

            var symbol = request.Symbol!.GetSymbol(FormatSymbol);
            var result = await _api.SubscribeToIncrementalOrderBookUpdatesAsync(
                symbol,
                update => handler(update.ToType(
                    new SharedIncrementalOrderBook(
                        SharedQuantityType.BaseAsset,
                        null,
                        update.Data.LastUpdateId,
                        update.Data.Asks.Select(x => new BingXOrderBookEntry { Price = x.Key, Quantity = x.Value }).ToArray(),
                        update.Data.Bids.Select(x => new BingXOrderBookEntry { Price = x.Key, Quantity = x.Value }).ToArray()
                        )
                    {
                    })), ct).ConfigureAwait(false);

            return result;
        }

        #endregion
    }
}
