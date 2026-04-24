using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LiveOps.DTO.GameModule;
using LiveOps.GameApi;
using LiveOps.ModuleFetchData;
using LiveOps.Modules.DTO.Cards;
using Newtonsoft.Json;

namespace LiveOps.Modules.Cards
{
    public sealed class PurchaseCardHandler : IGameApiHandler<PurchaseCardRequest, PurchaseCardResponse>
    {
        private sealed class CardPurchaseGold : IGameModuleData
        {
            [JsonProperty]
            public long Amount { get; set; }

            public string Key => nameof(CardPurchaseGold);
        }

        public async Task<PurchaseCardResponse> HandleAsync(GameApiSession session, PurchaseCardRequest request)
        {
            CardConfig config = await session.RemoteConfig.Get(session.Context, CardsModule.ConfigKey, new CardConfig());
            CardPersistence persistence = await session.Player.Get(session.Context, CardsModule.PersistenceKey, new CardPersistence());

            long cost = config.CostFor(persistence.Unlocked.Count);
            List<string> available = config.Catalog
                .Where(id => !string.IsNullOrEmpty(id) && !persistence.Unlocked.Contains(id))
                .ToList();
            if (available.Count == 0)
            {
                return new PurchaseCardResponse { Success = false, NextCost = cost, Cost = cost };
            }

            CardPurchaseGold wallet = await session.Player.Get(session.Context, new CardPurchaseGold { Amount = 10_000 });
            if (wallet.Amount < cost)
            {
                return new PurchaseCardResponse { Success = false, NextCost = cost, Cost = cost };
            }

            wallet.Amount -= cost;
            await session.Player.Set(session.Context, wallet);

            string newId = available[new Random().Next(available.Count)];
            persistence.Unlocked.Add(newId);
            await session.Player.Set(session.Context, CardsModule.PersistenceKey, persistence);

            return new PurchaseCardResponse
            {
                Success = true,
                UnlockedCardId = newId,
                Cost = cost,
                NextCost = config.CostFor(persistence.Unlocked.Count),
            };
        }
    }
}
