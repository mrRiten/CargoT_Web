using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using CargoT_Web.Domain.Entities;
using CargoT_Web.Domain.Models;
using CargoT_Web.Infrastructure.Services;
using Microsoft.Extensions.Options;

namespace CargoT_UnitTest
{
    public class JwtServiceTests
    {
        private JwtService CreateService()
        {
            var settings = Options.Create(new JwtSettings
            {
                Secret = "1234567890123456789012345678901234567890123456789012345678901234",
                Issuer = "test_issuer",
                Audience = "test_audience",
                AccessTokenExpirationMinutes = 5
            });

            return new JwtService(settings);
        }

        [Fact]
        public void GenerateAccessToken_ShouldCreateValidJwt()
        {
            var service = CreateService();

            var user = new User
            {
                Id = 1,
                Email = "test@test.com",
                Role = Role.Admin
            };

            var token = service.GenerateAccessToken(user);

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            Assert.Contains(jwt.Claims, c => c.Type == JwtRegisteredClaimNames.Sub && c.Value == "1");
            Assert.Contains(jwt.Claims, c => c.Type == JwtRegisteredClaimNames.Email && c.Value == "test@test.com");
            Assert.Contains(jwt.Claims, c => c.Type == ClaimTypes.Role && c.Value == "Admin");
        }


        [Fact]
        public void GenerateRefreshToken_ShouldReturnBase64String()
        {
            var service = CreateService();
            var token = service.GenerateRefreshToken();

            var result = Convert.TryFromBase64String(token, new Span<byte>(new byte[64]), out _);

            Assert.True(result);
        }
    }
}
