using APIConnect.Entities;
using APIConnect.Model;
using APIConnect.Service;
using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace APIConnect.Controllers
{
    

    public class AuthController : ControllerBase
    {
        IAuthServices _authServices;
        public AuthController(IAuthServices authServices)
        {
            _authServices = authServices;
        }
        private static User? user = new();

        [HttpPost("Register")]
        public async Task<ActionResult<User?>> Register(Userdto request)
        {
            var user = await _authServices.Registerasync(request);
            if (user == null) { return BadRequest("User Name Allready Exist"); }
            return Ok(user);
        }

        [HttpPost("Login")]
        public async Task< ActionResult<TokenResponseDto>> Login([FromBody] Userdto request)
        {
            var token = await _authServices.Loginasync(request);
            if (token==null)
            {
                return BadRequest("User Name Not found");
            }
            return Ok(token);
        }

        [HttpGet("Auth-endpoint")]
        [Authorize]
        public  ActionResult Authcheck()
        {
            return  Ok();
        }

        [HttpGet("Admin-endpoint")]
        [Authorize(Roles ="Admin")]
        public ActionResult Admincheck()
        {
            return Ok();
        }
        [HttpPost("refresh-token")]
        public async Task<ActionResult<TokenResponseDto>> AdmincheckAsync(RefreshTokenRequestDto request)
        {
            var token = await _authServices.RefreshTokenasync(request);
            if (token == null)
            {
                return BadRequest("Invalid refresh token");
            }
            return Ok(token);
        }

    }
}
