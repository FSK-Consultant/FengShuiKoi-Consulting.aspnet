using Feng_Shui_Koi.API.Payload.Response.Fish;
using Feng_Shui_Koi.API.Payload.Response.Pond;

namespace Feng_Shui_Koi.API.Payload.Response.Consulting
{
    public class ConsultingResponse
    {
        public Guid Id { get; set; }
        public string Description { get; set; }
        public List<PondResponse> Ponds { get; set; } = new List<PondResponse>();
        public List<FishResponse> Fishes { get; set; } = new List<FishResponse>();
    }
}
