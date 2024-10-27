namespace Feng_Shui_Koi.API.Constants
{
    public static class MessageConstant
    {
        public static class AuthMessage
        {
            public const string SendOTPFailed = "Gửi mã OTP thất bại";
            public const string ProcessVerifyOTPFailed = "Có lỗi xảy ra trong quá trình xác thực";
            public const string EmptyOTP = "Mã OTP bị trống";
            public const string EmptyAction = "Action bị trống";
        }

        public static class ImageMessage
        {
            public const string InvalidImgFile = "File ảnh không hợp lệ";
            public const string UploadImgFailed = "Tải ảnh lên thất bại";
        }

        public static class LoginMessage
        {
            public const string InvalidUsernameOrPassword = "Tên đăng nhập hoặc mật khẩu không chính xác";
            public const string DeactivatedAccount = "Tài khoản đang bị vô hiệu hoá";
        }

        public static class UserMessage
        {
            public const string PhoneNumberAlreadyExist = "Số điện thoại đã tồn tại";
            public const string CreateUserFailed = "Tạo tài khoản thất bại";
            public const string EmptyUserId = "User id bị trống";
            public const string UserNotFound = "Không tìm thấy người dùng";
            public const string UpdateUserInfoFailed = "Cập nhật thông tin người dùng thất bại";
            public const string InvalidOldPassword = "Mật khẩu cũ không chính xác";
            public const string PasswordsDoNotMatch = "Mật khẩu mới không khớp";
            public const string SameOldPassword = "Mật khẩu mới không thể trùng mật khẩu cũ";
        }
        public static class BlogMessage
        {
            public const string EmptyBlogId = "Blog id bị trống";
            public const string CreateBlogFailed = "Tạo bài viết thất bại";
            public const string BlogNotFound = "Không tìm thấy bài viết";
            public const string InvalidBlogStatus = "Trạng thái bài viết không hợp lệ";
            public const string UpdateStatusFailed = "Cập nhật trạng thái thất bại";
            public const string ReportDateIsInFuture = "Ngày vượt quá thời điểm hiện tại";
            public const string StartDateIsGreaterThanEndDate = "Ngày bắt đầu lớn hơn ngày kết thúc";

        }
        public static class FengShuiMessage
        {
            public const string FengShuiNotFound = "Không tìm thấy bản mệnh";
            public const string EmptyFengShui = "Bản mệnh bị trống";
        }
        public static class ConsultingMessage
        {
            public const string CreateConsultingFailed = "Tạo consulting thất bại";
            public const string ConsultingExist = "Consulting đã tồn tại, hãy update consulting";
            public const string ConsultingNotFound = "Không tìm thấy consulting";

        }

        public static class LifePathMessage
        {
            public const string LifePathNotFound = "Không tìm thấy con đường số";
        }

        public static class FishMessage
        {
            public const string CreateFishFailed = "Tạo cá thất bại";
            public const string FishNameAlreadyExist = "Tên cá đã tồn tại";
            public const string EmptyFishId = "Fish id bị trống";
            public const string FishNotFound = "Không tìm thấy cá";
            public const string ExistedInHarmony = "Không được phép xóa do cá này đã được liên kết hòa hợp với ít nhất một hồ trong bảng Harmony";
            public const string DeleteFishFailed = "Xóa cá thất bại";
        }

        public static class ItemTypeMessage
        {
            public const string ItemTypeNotFound = "Không tìm thấy loại sản phẩm";
        }

        public static class HarmonyMessage
        {
            public const string HarmonyAlreadyExist = "Chỉ số tương hợp đã tồn tại";
            public const string CreateHarmonyFailed = "Tạo chỉ số tương hợp thất bại";
            public const string EmptyHarmonyId = "Chỉ số tương hợp không tồn tại";
            public const string HarmonyNotFound = "Không tìm thấy chỉ số tương hợp";
            public const string EmptyFishId = "Id cá bị rỗng";
            public const string EmptyPondId = "Id hồ bị rỗng";
            public const string UpdateFailed = "Cập nhật thông tin hòa họp thất bại";
        }

        public static class PondMessage
        {
            public const string PondIdAlreadyExist = "Id hồ đã tồn tại";
            public const string EmptyPondId = "Pond id bị trống";
            public const string PondNotFound = "Không tìm thấy hồ";
            public const string CreatePondFailed = "Tạo Hồ thất bại";
            //public const string UpdatePondFailed = "Cập nhật hồ thất bại";
            public const string ItemtypeNotFound = "Không tìm thấy loại vật phẩm";
            public const string DeletePondFailed = "Xóa hồ thất bại";
            public const string ExistedInHarmony = "Không được phép xóa do hồ này đã được liên kết hòa hợp với ít nhất một cá trong bảng Harmony";
        }
        public static class PaymentPlanMessage
        {
            public const string PaymentPlanIdAlreadyExist = "Id gói thanh toán đã tồn tại";
            public const string EmptyPaymentPlanId = "PaymentPlan id bị trống";
            public const string PaymentPlanNotFound = "Không tìm thấy gói thanh toán";
            public const string CreatePaymentPlanFailed = "Tạo gói thanh toán thất bại";
            public const string UpdatePaymentPlanFailed = "Cập nhật gói thanh toán thất bại";
        }
        public static class TransactionMessage
        {
            public const string EmptyTransactionId = "Transaction id bị trống";
            public const string TransactionNotFound = "Không tìm thấy giao dịch";
            public const string CreateTransactionFailed = "Tạo giao dịch thất bại";
            public const string AdvertisingNotFound = "Không tìm thấy quảng cáo";
            public const string DateTimeRangeExceeded ="Vượt quá 30 ngày";
            public const string EndDateExceeded = "Ngày kết thúc vượt quá thời điểm hiện tại";
            public const string EndDateExceededStartDate ="Ngày kết thúc vượt quá ngày bắt đầu";
        }

        public static class AdvertisingMessage
        {
            public const string EmptyAdvertisingId = "Advertising id bị trống";
            public const string AdvertisingNotFound = "Không tìm thấy quảng cáo";
            public const string CreateAdvertisingFailed = "Tạo quảng cáo thất bại";
            public const string UpdateAdvertisingFailed = "Cập nhật quảng cáo thất bại";
            public const string ReportDateIsInFuture = "Ngày vượt quá thời điểm hiện tại";
            public const string StartDateIsGreaterThanEndDate = "Ngày bắt đầu lớn hơn ngày kết thúc";
            public const string EmptyUserId = "User Id bị rỗng";
            public const string PaymentAdvertisingStatusInvalid = "Trạng thái bài viết này không thể thanh toán";
            
        }        
        public static class PaymentMessage
        {
            public const string CreatePaymentFailed = "Tạo link thanh toán thất bại";
            public const string CanclePaymentFailed = "Hủy link thanh toán thất bại";
            public const string EmptyOrderCode = "Mã thanh toán bị trống";
            public const string ConfirmWebhookFailed = "Tạo webhook thất bại";
            public const string HanleWebhookFailed = "Handle webhook thất bại";
        }
    }
}
