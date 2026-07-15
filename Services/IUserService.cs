// Services/IUserService.cs
using Movie_Review_API.DTOs;
using Movie_Review_API.Models;
using MovieReviewAPI.DTOs;

namespace MovieReviewAPI.Services.Interfaces
{
    public interface IUserService
    {
        Task<string> RegisterAsync(RegisterDto dto);
        Task<LoginResponseDto> LoginAsync(LoginDto dto);
        Task<LoginResponseDto> RefreshTokenAsync(string refreshToken);
        Task<User> GetByEmailAsync(string email);
    }
}