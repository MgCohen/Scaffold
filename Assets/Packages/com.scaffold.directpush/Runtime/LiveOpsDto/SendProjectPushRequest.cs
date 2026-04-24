using LiveOps.DTO.GameApi;
using LiveOps.DTO.ModuleRequest;

namespace LiveOps.Modules.DTO.ModuleRequests
{
    [UsesGameApi]
    [GameApiKey("SendProjectPush")]
    public class SendProjectPushRequest : ModuleRequest<SendPushResponse>
    {
        public string Message { get; set; } = string.Empty;
        public string MessageType { get; set; } = string.Empty;
        public string Guid { get; set; } = string.Empty;
    }
}
