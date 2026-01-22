using APIConnect.Entities;
using APIConnect.Model;
using Microsoft.AspNetCore.Mvc;

namespace APIConnect.Service
{
    public interface IAuthServices
    {
        Task<User?> Registerasync(Userdto request);
        Task<TokenResponseDto> Loginasync(Userdto request);
        Task<TokenResponseDto> RefreshTokenasync(RefreshTokenRequestDto request);
    }

}
