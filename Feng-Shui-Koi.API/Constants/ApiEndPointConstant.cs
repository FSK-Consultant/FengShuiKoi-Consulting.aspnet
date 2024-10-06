using System.Net.NetworkInformation;

namespace Feng_Shui_Koi.API.Constants
{
    public static class ApiEndPointConstant
    {
        static ApiEndPointConstant()
        {
        }

        public const string RootEndPoint = "/api";
        public const string ApiVersion = "/v1";
        public const string ApiEndpoint = RootEndPoint + ApiVersion;

        public static class Authentication
        {
            public const string AuthenticationEndpoint = ApiEndpoint + "/auth";
            public const string Login = AuthenticationEndpoint + "/login";
            public const string SendOtpEndpoint = ApiEndpoint + "/send-otp";
        }

        public static class User
        {
            public const string UsersEndpoint = ApiEndpoint + "/users";
            public const string UserEndpoint = UsersEndpoint + "/{id}";
            public const string UpdateInfoEndpoint = UserEndpoint + "/info";
            public const string UpdateImgEndPoint = UserEndpoint + "/image";
            public const string BlogsOfUserEndPoint = UserEndpoint + "/blogs";
        }
        public static class Blog
        {
            public const string BlogsEndpoint = ApiEndpoint + "/blogs";
            public const string BlogEndpoint = BlogsEndpoint + "/{id}";
            public const string ReviewBlogEndpoint = BlogEndpoint + "/status";
        }
        public static class Pond
        {
            public const string PondsEndpoint = ApiEndpoint + "/Ponds";
            public const string PondEndpoint = PondsEndpoint + "/{id}";
            public const string UpdateInfoEndpoint = PondEndpoint + "/info";
            public const string UpdateImgEndPoint = PondEndpoint + "/image";
        }
        public static class Fish
        {
            public const string FishesEndpoint = ApiEndpoint + "/fish";
            public const string FishEndpoint = FishesEndpoint + "/{id}";
            public const string UpdateInfoEndpoint = FishesEndpoint + "/info";
            public const string updateImgEndpoint = FishesEndpoint + "/image";

        }

        public static class Harmony
        {
            public const string HarmoniesEndpoint = ApiEndpoint + "/harmony";
            public const string HarmonyEndpoint = HarmoniesEndpoint + "/{id}";
            public const string UpdateInfoEndpoint = HarmoniesEndpoint + "/info";
        }
        public static class PaymentPlan
        {
            public const string PaymentPlansEndpoint = ApiEndpoint + "/payment-plans";
            public const string PaymentPlanEndpoint = PaymentPlansEndpoint + "/{id}";
            public const string UpdatePaymentPlanEndpoint = PaymentPlanEndpoint + "/info";
        }
        public static class FengShui
        {
            public const string FengShuiEndpoint = ApiEndpoint + "/feng-shui";
            public const string FengShuiElementEndpoint = FengShuiEndpoint + "/{element}";
        }
    }
}
