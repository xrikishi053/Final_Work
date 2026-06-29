using Final_Work.Models;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace Final_Work.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] Final_Work.Models.LoginRequest request)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.Login == request.Login && u.Password == request.Password);

            if (user == null)
            {
                return Unauthorized(new { message = "Неверный логин или пароль" });
            }

            return Ok(new
            {
                roleId = user.RoleID,
                userID = user.UserID,
                fullName = user.FullName
            });

        }
    }
}
