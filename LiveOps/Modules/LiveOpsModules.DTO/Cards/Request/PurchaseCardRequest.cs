using LiveOps.DTO.GameApi;
using LiveOps.DTO.ModuleRequest;

namespace LiveOpsModules.DTO.Cards
{
    [UsesGameApi]
    [GameApiKey("PurchaseCardRequest")]
    public sealed class PurchaseCardRequest : ModuleRequest<PurchaseCardResponse>
    {
    }
}
