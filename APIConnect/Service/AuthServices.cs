using APIConnect.Data;
using APIConnect.Entities;
using APIConnect.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics.Metrics;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace APIConnect.Service
{
    public class AuthServices : IAuthServices
    {

        private readonly IConfiguration _configration;

        private readonly MyDbContex _contex;

        public AuthServices(IConfiguration configration, MyDbContex myDbContex)
        {
            _configration = configration;
            _contex = myDbContex;
        }


        public async Task<User?> Registerasync(Userdto request)
        {
            if (await _contex.users.AnyAsync(u => u.Username == request.Username))
                return null;

            User user = new User();
            user.Username = request.Username;
            user.PasswordHas = new PasswordHasher<User>().HashPassword(user, request.Password);
            await _contex.users.AddAsync(user);
            await _contex.SaveChangesAsync();
            return user;
        }


        public async Task<TokenResponseDto> Loginasync(Userdto request)
        {
            User? user = await _contex.users.FirstOrDefaultAsync(u => u.Username == request.Username);
            if (user == null) return null;

            if (new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHas, request.Password) == PasswordVerificationResult.Failed) return null;

            var token = new TokenResponseDto
            {
                AccessToken = CreateToken(user),
                RefreshToken =await GenrateAndSaveRefreshToken(user)

            };
            return token;
        }


        private string CreateToken(User user)
        {
            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name,user.Username),
                new Claim(ClaimTypes.Role,user.Role),
                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString())
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configration.GetValue<string>("AspSettings:Token")!));
            var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var tokenDycriptor = new JwtSecurityToken(
                issuer: _configration.GetValue<string>("AspSettings:Issuer"),
                audience: _configration.GetValue<string>("AspSettings:Audience"),
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(1),
                signingCredentials: cred
        );
            return new JwtSecurityTokenHandler().WriteToken(tokenDycriptor);
        }

        private async Task<string> GenrateAndSaveRefreshToken(User user)
        {
            var randomnumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomnumber);
            var refreshtoken = Convert.ToBase64String(randomnumber);
            user.RefreshToke = refreshtoken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddMinutes(1);
            await _contex.SaveChangesAsync();
            return refreshtoken;
        }

        public async Task<TokenResponseDto> RefreshTokenasync(RefreshTokenRequestDto request)
        {
            var user = await _contex.users.FindAsync(request.Userid);
            if (user == null || user.RefreshToke != request.RefreshToken || user.RefreshTokenExpiry>DateTime.UtcNow) 
                return null;

            var token = new TokenResponseDto
            {
                AccessToken = CreateToken(user),
                RefreshToken =await GenrateAndSaveRefreshToken(user)
            };

            return token;
        }
    }
}
