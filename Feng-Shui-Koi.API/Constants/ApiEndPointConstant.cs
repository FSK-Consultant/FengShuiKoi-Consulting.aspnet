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
            public const string ChangePassword = AuthenticationEndpoint + "/change-pw";
            public const string SendOtpEndpoint = ApiEndpoint + "/send-otp";
        }

        public static class User
        {
            public const string UsersEndpoint = ApiEndpoint + "/users";
            public const string UserEndpoint = UsersEndpoint + "/{id}";
            public const string UpdateInfoEndpoint = UserEndpoint + "/info";
            public const string UpdateImgEndPoint = UserEndpoint + "/image";
            public const string BlogsOfUserEndPoint = UserEndpoint + "/blogs";
            public const string AdvertisingOfUserEndPoint = UserEndpoint + "/advertising";
            public const string DeactivateUserEndpoint = UserEndpoint + "/deactivate";
        }
        public static class Blog
        {
            public const string BlogsEndpoint = ApiEndpoint + "/blogs";
            public const string BlogEndpoint = BlogsEndpoint + "/{id}";
            public const string ReviewBlogEndpoint = BlogEndpoint + "/status";
            public const string BlogDailyReport = BlogsEndpoint + "/daily-report";
            public const string BlogRangeReport = BlogsEndpoint + "/range-report";
        }        
        public static class Consulting
        {
            public const string ConsultingsEndpoint = ApiEndpoint + "/consultings";
            public const string ConsultingEndpoint = ConsultingsEndpoint + "/{id}";
        }
        public static class Pond
        {
            public const string PondsEndpoint = ApiEndpoint + "/ponds";
            public const string PondEndpoint = PondsEndpoint + "/{id}";
            public const string UpdateInfoEndpoint = PondEndpoint + "/info";
            public const string UpdateImgEndPoint = PondEndpoint + "/image";
        }
        public static class Fish
        {
            public const string FishEndpoint = ApiEndpoint + "/fishes";
            public const string FishesEndpoint = FishEndpoint + "/{id}";
            public const string UpdateInfoEndpoint = FishesEndpoint + "/info";
            public const string UpdateImgEndpoint = FishesEndpoint + "/image";

        }

        public static class Harmony
        {
            public const string HarmoniesEndpoint = ApiEndpoint + "/harmonies";
            public const string HarmonyEndpoint = HarmoniesEndpoint + "/{id}";
        }
        public static class PaymentPlan
        {
            public const string PaymentPlansEndpoint = ApiEndpoint + "/payment-plans";
            public const string PaymentPlanEndpoint = PaymentPlansEndpoint + "/{id}";
            public const string UpdatePaymentPlanEndpoint = PaymentPlanEndpoint + "/info";
        }
        public static class Transaction
        {
            public const string TransactionsEndpoint = ApiEndpoint + "/transactions";
            public const string TransactionEndpoint = TransactionsEndpoint + "/{id}";
            public const string TransactionReportDailyEndpoint = TransactionsEndpoint + "/report-daily";
            public const string TransactionReportWeekyEndpoint = TransactionsEndpoint + "/report-weekly";
        }
        public static class Advertising
        {
            public const string AdvertisingsEndpoint = ApiEndpoint + "/advertisings";
            public const string AdvertisingEndpoint = AdvertisingsEndpoint + "/{id}";
            public const string AdvertisingStatusEndpoint = AdvertisingEndpoint + "/status";
            public const string AdvertisingDailyReport = AdvertisingsEndpoint + "/daily-report";
            public const string AdvertisingRangeReport = AdvertisingsEndpoint + "/range-report";
        }

        public static class FengShui
        {
            public const string FengShuiElementsEndpoint = ApiEndpoint + "/feng-shui";
            public const string FengShuiElementEndpoint = FengShuiElementsEndpoint + "/{id}";
            public const string BirthInFengShuiEndpoint = FengShuiElementsEndpoint + "/birth";
            public const string ConsultingsInFengShuiEndpoint = FengShuiElementEndpoint + "/consultings";
        }
        public static class Payment
        {
            public const string PaymentEndpoint = ApiEndpoint + "/payment";
            public const string CanclePaymentEndpoint = PaymentEndpoint +"/{code}/cancle";
            public const string ConfirmWebhookEndpoint = PaymentEndpoint+ "/webhook";
            public const string HandleWebhookEndpoint = PaymentEndpoint+ "/transfer-handler";
        }
    }
}
