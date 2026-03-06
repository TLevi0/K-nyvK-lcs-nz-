using Microsoft.AspNetCore.Mvc;
using BookApi.Data;
using BookApi.Models;

namespace BookApi.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private AppDbContext _context;
        public AuthController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost("login")]
        public IActionResult Login(User login)
        {
        var user = _context.Users
                .FirstOrDefault(x => x.Username==login.Username&& x.PasswordHash==login.PasswordHash);
            if (user==null)
            {
             return Unauthorized();
            }
            return Ok("Login successful");
        }
    }
}