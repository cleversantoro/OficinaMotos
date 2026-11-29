using OficinaMotos.Application.DTOs.Responses.Auth;
using System;

namespace OficinaMotos.Application.Interfaces.Seguranca
{
    public interface ITokenService
    {
        string GenerateAccessToken(LoginDataResult userInfo, DateTime? expiration = null);
        string GenerateRefreshToken();
        string HashToken(string token);
    }
}
