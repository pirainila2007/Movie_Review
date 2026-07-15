// Repositories/IUserRepository.cs
using Movie_Review_API.Models;

namespace MovieReviewAPI.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User> GetByEmailAsync(string email);
        Task AddUserAsync(User user);
        Task<User?> GetUserByEmailAsync(string email);
        Task SaveRefreshTokenAsync(RefreshToken refreshToken);
        Task UpdateUserAsync(User user);
        Task<User> GetUserByRefreshTokenAsync(string refreshToken);
    }
}