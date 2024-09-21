namespace Feng_Shui_Koi.API.Constants
{
    public static class MessageConstant
    {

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
        }
        public static class FengShuiMessage
        {
            public const string InvalidLifePathNumber = "Số bản mệnh không hợp lệ";
            public const string FengShuiNotFound = "Không tìm thấy bản mệnh";
        }
    }
}
