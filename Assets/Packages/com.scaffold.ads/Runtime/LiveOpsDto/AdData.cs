using LiveOps.DTO.GameModule;

namespace LiveOps.Modules.DTO.Ads
{
    public sealed class AdData : IGameModuleData
    {
        public string Key => typeof(AdData).Name;
    }
}
