using LiveOps.DTO.GameApi;
using LiveOps.DTO.ModuleRequest;

namespace LiveOps.Modules.DTO.ModuleRequests
{
    [UsesGameApi]
    [GameApiKey("SendPlayerPush")]
    public class SendPlayerPushRequest : ModuleRequest<SendPushResponse>
    {
        public string Message { get; set; } = string.Empty;
        public string MessageType { get; set; } = string.Empty;
        public string PlayerId { get; set; } = string.Empty;
        public string Guid { get; set; } = string.Empty;
    }
}
