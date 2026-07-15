using Movie_Review_API.DTOs;
using MovieReviewAPI.DTOs;

namespace Movie_Review_API.Services
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(RegisterDto dto);

        Task<LoginResponseDto> LoginAsync(LoginDto dto);

        Task<LoginResponseDto> RefreshTokenAsync(string refreshToken);
    }
}