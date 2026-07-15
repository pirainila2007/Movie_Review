using Microsoft.IdentityModel.Tokens;
using Movie_Review_API.DTOs;
using Movie_Review_API.Models;
using Movie_Review_API.Services;
using MovieReviewAPI.DTOs;
using MovieReviewAPI.Repositories.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Movie_Review_API.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;


        public AuthService(
            IUserRepository userRepository,
            IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }


        // ==========================
        // REGISTER
        // ==========================

        public async Task<string> RegisterAsync(RegisterDto dto)
        {
            var existingUser =
                await _userRepository.GetByEmailAsync(dto.Email);


            if (existingUser != null)
            {
                return "Email already exists";
            }


            var user = new User
            {
                FullName = dto.FullName,

                Email = dto.Email,

                PasswordHash =
                    BCrypt.Net.BCrypt.HashPassword(dto.Password),

                Role = "User"
            };


            await _userRepository.AddUserAsync(user);


            return "User Registered Successfully";
        }



        // ==========================
        // LOGIN
        // ==========================

        public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
        {
            var user =
                await _userRepository.GetByEmailAsync(dto.Email);


            if (user == null)
            {
                throw new Exception("Invalid Email");
            }


            bool passwordValid =
                BCrypt.Net.BCrypt.Verify(
                    dto.Password,
                    user.PasswordHash);



            if (!passwordValid)
            {
                throw new Exception("Invalid Password");
            }



            var accessToken =
                GenerateAccessToken(user);



            var refreshToken =
                GenerateRefreshToken();



            user.RefreshToken = refreshToken;

            user.RefreshTokenExpiryTime =
                DateTime.Now.AddDays(7);



            await _userRepository.UpdateUserAsync(user);



            return new LoginResponseDto
            {
                AccessToken = accessToken,

                RefreshToken = refreshToken
            };
        }



        // ==========================
        // REFRESH TOKEN
        // ==========================

        public async Task<LoginResponseDto> RefreshTokenAsync(string refreshToken)
        {

            var user =
                await _userRepository
                .GetUserByRefreshTokenAsync(refreshToken);



            if (user == null)
            {
                throw new Exception("Invalid Refresh Token");
            }



            if (user.RefreshTokenExpiryTime < DateTime.Now)
            {
                throw new Exception("Refresh Token Expired");
            }



            var newAccessToken =
                GenerateAccessToken(user);



            var newRefreshToken =
                GenerateRefreshToken();



            user.RefreshToken = newRefreshToken;

            user.RefreshTokenExpiryTime =
                DateTime.Now.AddDays(7);



            await _userRepository.UpdateUserAsync(user);



            return new LoginResponseDto
            {
                AccessToken = newAccessToken,

                RefreshToken = newRefreshToken
            };
        }




        // ==========================
        // JWT TOKEN
        // ==========================

        private string GenerateAccessToken(User user)
        {

            var claims = new[]
            {
                new Claim(
                    ClaimTypes.Email,
                    user.Email),


                new Claim(
                    ClaimTypes.Role,
                    user.Role),


                new Claim(
                    ClaimTypes.NameIdentifier,
                    user.Id.ToString())
            };



            var key =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(
                        _configuration["Jwt:Key"]!));



            var credentials =
                new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256);



            var token =
                new JwtSecurityToken(

                    issuer:
                    _configuration["Jwt:Issuer"],


                    audience:
                    _configuration["Jwt:Audience"],


                    claims: claims,


                    expires:
                    DateTime.Now.AddHours(1),


                    signingCredentials:
                    credentials
                );



            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }




        private string GenerateRefreshToken()
        {
            return Guid.NewGuid().ToString();
        }

    }
}