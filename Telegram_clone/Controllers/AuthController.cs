using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace Telegram_clone.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        // список користувачів у пам’яті
        private static List<User> _users = new List<User>();

        // модель користувача 
        public class User
        {
            public string Username { get; set; }
            public string Password { get; set; }
        }

        // auth/register
        [HttpPost("register")]
        public IActionResult Register([FromBody] User user)
        {
            if (_users.Any(u => u.Username == user.Username))
                return BadRequest("User already exists");

            _users.Add(user);
            return Ok($"User {user.Username} registered");
        }

        // auth/login
        [HttpPost("login")]
        public IActionResult Login([FromBody] User user)
        {
            var existingUser = _users.FirstOrDefault(u =>
                u.Username == user.Username && u.Password == user.Password);

            if (existingUser == null)
                return Unauthorized("Invalid username or password");

            return Ok($"Welcome, {user.Username}!");
        }

        // auth/users — перевірка, чи є користувачі
        [HttpGet("users")]
        public IActionResult GetUsers()
        {
            return Ok(_users.Select(u => u.Username).ToList());
        }
    }
}