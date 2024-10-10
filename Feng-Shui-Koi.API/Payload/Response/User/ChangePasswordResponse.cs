namespace Feng_Shui_Koi.API.Payload.Response.User
{
    public class ChangePasswordResponse
    {
        public string Message { get; set; }
        public ChangePasswordResponse(string message)
        {
            Message = message;
        }
    }
}
