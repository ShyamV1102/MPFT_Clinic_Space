using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Moq;
using MPFT_Clinic_Space.Data.DBClient;
using MPFT_Clinic_Space.Data.Models;
using MPFT_Clinic_Space.Services.Services;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Xunit;

namespace MPFT_Clinic_Space.Tests
{
    public class AuthServiceTests
    {
        private const string LoginFailedMessage = "Incorrect login details. Please try again";

        private readonly Mock<IAuthDbClient> _authDbClient = new();
        private readonly PasswordHasher<User> _hasher = new();
        private readonly AuthService _service;

        public AuthServiceTests()
        {
            var jwtSettings = Options.Create(new JwtSettings
            {
                Key = "test-signing-key-that-is-at-least-32-characters",
                Issuer = "MPFT_Clinic_Space",
                Audience = "MPFT_Clinic_Space"
            });

            _service = new AuthService(_authDbClient.Object, jwtSettings, _hasher);
        }


        private User CreateUser(string password)
        {
            var user = new User
            {
                Id = 1,
                Name = "Pat Jones",
                Email = "pat.jones@example.nhs.uk",
                Role = "Admin"
            };
            user.PasswordHash = _hasher.HashPassword(user, password);
            return user;
        }

        [Fact]
        public async Task ValidateLogin_UnknownEmail_ReturnsGenericMessage()
        {
            _authDbClient.Setup(d => d.GetUserByEmailAsync("unknown@example.nhs.uk"))
                         .ReturnsAsync((User?)null);

            var result = await _service.ValidateLogin("unknown@example.nhs.uk", "AnyPassword1!");

            Assert.False(result.IsSuccess);
            Assert.Equal(LoginFailedMessage, result.Message);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task ValidateLogin_WrongPassword_ReturnsSameGenericMessage()
        {
            var user = CreateUser("AdminPass!23");
            _authDbClient.Setup(d => d.GetUserByEmailAsync(user.Email)).ReturnsAsync(user);

            var result = await _service.ValidateLogin(user.Email, "WrongPassword!");

            Assert.False(result.IsSuccess);
            Assert.Equal(LoginFailedMessage, result.Message);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task ValidateLogin_ValidCredentials_ReturnsTokenWithUserClaims()
        {
            var user = CreateUser("AdminPass!23");
            _authDbClient.Setup(d => d.GetUserByEmailAsync(user.Email)).ReturnsAsync(user);

            var result = await _service.ValidateLogin(user.Email, "AdminPass!23");

            Assert.True(result.IsSuccess);
            Assert.False(string.IsNullOrEmpty(result.Data));

            var token = new JwtSecurityTokenHandler().ReadJwtToken(result.Data);
            Assert.Equal("1", token.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
            Assert.Equal("Admin", token.Claims.First(c => c.Type == ClaimTypes.Role).Value);
            Assert.Equal("MPFT_Clinic_Space", token.Issuer);
        }
    }
}
