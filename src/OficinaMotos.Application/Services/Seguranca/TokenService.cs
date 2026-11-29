using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using OficinaMotos.Application.DTOs.Responses.Auth;
using OficinaMotos.Application.Interfaces.Seguranca;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace OficinaMotos.Application.Services.Seguranca
{
    public class TokenService : ITokenService
    {
        private const string DefaultJwtFallbackKey = "chave_super_secreta_padrao_desenvolvimento_123456";
        private readonly IConfiguration? _configuration;

        public TokenService(IConfiguration? configuration = null)
        {
            _configuration = configuration;
        }

        public string GenerateAccessToken(LoginDataResult userInfo, DateTime? expiration = null)
        {
            var configuredKey = _configuration?["Jwt:Key"];
            var jwtKey = !string.IsNullOrWhiteSpace(configuredKey) && configuredKey.Length >= 32
                ? configuredKey
                : DefaultJwtFallbackKey;

            var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiresAt = expiration ?? (userInfo.ExpiresAt != default ? userInfo.ExpiresAt : DateTime.UtcNow.AddHours(8));

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, userInfo.UserId.ToString()),
                new(JwtRegisteredClaimNames.Email, userInfo.Email ?? string.Empty),
                new(JwtRegisteredClaimNames.UniqueName, userInfo.Login ?? string.Empty),
                new(ClaimTypes.Name, userInfo.Nome ?? string.Empty),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            if (userInfo.Roles != null)
            {
                foreach (var role in userInfo.Roles)
                {
                    if (!string.IsNullOrWhiteSpace(role))
                    {
                        claims.Add(new Claim(ClaimTypes.Role, role));
                    }
                }
            }

            if (userInfo.Permissions != null)
            {
                foreach (var permissao in userInfo.Permissions)
                {
                    if (!string.IsNullOrWhiteSpace(permissao))
                    {
                        claims.Add(new Claim("permissao", permissao));
                    }
                }
            }

            var jwtIssuer = _configuration?["Jwt:Issuer"];
            var jwtAudience = _configuration?["Jwt:Audience"];

            var token = new JwtSecurityToken(
                issuer: string.IsNullOrWhiteSpace(jwtIssuer) ? null : jwtIssuer,
                audience: string.IsNullOrWhiteSpace(jwtAudience) ? null : jwtAudience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GenerateRefreshToken()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        }

        public string HashToken(string token)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(token));
            return Convert.ToHexString(bytes);
        }
    }
}
