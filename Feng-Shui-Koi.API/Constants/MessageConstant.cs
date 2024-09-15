namespace Feng_Shui_Koi.API.Constants
{
    public static class MessageConstant
    {
        public static class LoginMessage
        {
            public const string InvalidUsernameOrPassword = "Tên đăng nhập hoặc mật khẩu không chính xác";
            public const string DeactivatedAccount = "Tài khoản đang bị vô hiệu hoá";
        }

        public static class User
        {
            public const string PhoneNumberAlreadyExist = "Số điện thoại đã tồn tại";
            public const string CreateUserFail = "Tạo tài khoản thất bại";
            public const string EmptyUserId = "User id bị trống";
            public const string UserNotFound = "Không tìm thấy người dùng nào khớp với id";
        }
    }
}
