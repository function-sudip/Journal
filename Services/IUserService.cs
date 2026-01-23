using OnePiece.Models;

namespace OnePiece.Services;
public interface IUserService
{
    Task<UserDetailModel?> RegisterAsync(UserRegisterModel registrationData);
    Task<bool> IsEmailUniqueAsync(string email);
    Task<UserDetailModel?> LoginAsync(UserLoginModel loginData);
}

