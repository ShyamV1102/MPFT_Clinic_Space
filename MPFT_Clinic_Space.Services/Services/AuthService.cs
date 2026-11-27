using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MPFT_Clinic_Space.Data.DBClient;
using MPFT_Clinic_Space.Data.Models;
using MPFT_Clinic_Space.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MPFT_Clinic_Space.Services.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthDbClient _authDbClient;
        private readonly IPasswordHasher<User> _hasher;
        private readonly JwtSettings _jwtSettings;
        private const string LoginFailedMessage = "Incorrect login details. Please try again";
        public AuthService(IAuthDbClient authDbClient, IOptions<JwtSettings> jwtSettings, IPasswordHasher<User> hasher)
        {
            _authDbClient = authDbClient;
            _jwtSettings = jwtSettings.Value;
            _hasher = hasher;
        }
        public async Task<ResultModel<string>> ValidateLogin(string email, string password)
        {
            var resultModel = new ResultModel<string>();
            var user = await _authDbClient.GetUserByEmailAsync(email);

            if (user == null)
            {
                resultModel.Message = LoginFailedMessage;
                return resultModel;
            }

            var verifyResult = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);

            if (verifyResult == PasswordVerificationResult.Failed)
            {
                resultModel.Message = LoginFailedMessage;
                return resultModel;
            }

            var userDetails = new UserDetails
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            };

            resultModel.IsSuccess = true;
            resultModel.Data = GenerateAuthToken(userDetails, _jwtSettings);

            return resultModel;
        }

        private static string GenerateAuthToken(UserDetails user, JwtSettings jwt)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                issuer: jwt.Issuer,
                audience: jwt.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}