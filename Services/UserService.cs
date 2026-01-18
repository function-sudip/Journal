using Microsoft.EntityFrameworkCore;
using OnePiece.Data;
using OnePiece.Models;
using OnePiece.Entities;

namespace OnePiece.Services;
public class UserService : IUserService
{
    private readonly AppDbContext _context;

    public UserService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<UserDetailModel?> RegisterAsync(UserRegisterModel data)
    {
        try
        {
            var email = data.Email.ToLower().Trim();

            if (!await IsEmailUniqueAsync(email))
            {
                return new UserDetailModel
                {
                    Message = "Email is already registered."
                };
            }

            var newUser = new User
            {
                FullName = data.FullName,
                Email = email,
                Password = data.Password,
                DateOfBirth = data.DateOfBirth,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return new UserDetailModel
            {
                Id = newUser.Id,
                FullName = newUser.FullName,
                Email = newUser.Email,
                DateOfBirth = newUser.DateOfBirth,
                CreatedAt = newUser.CreatedAt,
                UpdatedAt = newUser.UpdatedAt,
                Message = "Registration successful!"
            };
        }
        catch (DbUpdateException dbEx)
        {
            return new UserDetailModel
            {
                Message = "Database error: " + dbEx.Message
            };
        }
        catch (Exception ex)
        {
            return new UserDetailModel
            {
                Message = "An error occurred: " + ex.Message
            };
        }
    }

    public async Task<bool> IsEmailUniqueAsync(string email)
    {
        try
        {
            return !await _context.Users.AnyAsync(u => u.Email == email.ToLower().Trim());
        }
        catch
        {
            return false;
        }
    }

    public async Task<UserDetailModel?> LoginAsync(UserLoginModel loginData)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == loginData.Email.ToLower().Trim());

        if (user == null || !loginData.Password.Equals(user.Password))
        {
            return new UserDetailModel { Message = "Invalid email or password." };
        }

        return new UserDetailModel
        {
            Id = user.Id,
            FullName = user.FullName,
            CreatedAt = user.CreatedAt,
            Email = user.Email,
            Message = "Login successful!"
        };
    }
}
