using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using R1Test.Model;
using R1TestAPI.Model;
using R1TestAPI.Tokan;

namespace R1TestAPI.Controllers
{
    [Route("api/Auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly JWTgenret _jwt;
        private readonly ApplicationDBcontext _db;

        public AuthController(JWTgenret jwt, ApplicationDBcontext db)
        {
            _jwt = jwt;
            _db = db;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(Loginmodel model)
        {
            var user = await _db.Users
                .FirstOrDefaultAsync(x => x.UserName == model.Username);

            if (user == null)
            {
                return Unauthorized(new LoginRemodel
                {
                    Flag = false,
                    Tokan = null,
                    Message = "Invalid Username"
                });
            }

            var passwordHasher = new PasswordHasher<User>();

            var result = passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                model.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                return Unauthorized(new LoginRemodel
                {
                    Flag = false,
                    Tokan = null,
                    Message = "Invalid Password"
                });
            }

            var token = _jwt.GenerateToken(user.UserName);

            return Ok(new LoginRemodel
            {
                Flag = true,
                Tokan = token,
                Message = "Login Successfully"
            });
        }
    }
}