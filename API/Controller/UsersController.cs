using API.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;

namespace API.Controller
{    
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController(UserManager<AppUser> users) : ControllerBase
    {
        private readonly UserManager<AppUser> _users = users;

        public record CreateRandomRequest(int Amount, string UserNameMask);

        [HttpPost("createRandom")]
        public async Task<IActionResult> CreateRandom([FromBody] CreateRandomRequest req)
        {
            if (req.Amount <= 0) return BadRequest("Amount deve ser maior do que zero.");
            
            if (string.IsNullOrWhiteSpace(req.UserNameMask)) return BadRequest("UserNameMask é obrigatório.");

            var mask = req.UserNameMask.Contains("{{random}}", StringComparison.Ordinal) ? req.UserNameMask: req.UserNameMask + "_{{random}}";

            var ListaUser = new List<object>(req.Amount);

            for (int i = 0; i < req.Amount; i++)
            {

                var randomPart = Convert.ToHexString(RandomNumberGenerator.GetBytes(4)).ToLowerInvariant();
                var userName = mask.Replace("{{random}}", randomPart);
                var user = new AppUser
                {
                    UserName = userName,
                    Email = $"{userName}@vsoft.com"
                };
                var result = await _users.CreateAsync(user, "VSoft@1");
                if (!result.Succeeded) return BadRequest(result.Errors);

                ListaUser.Add(new { user.Id, user.UserName, user.Email });                
            }
            return Ok(new { createdCount = ListaUser.Count, users = ListaUser });
        }
        [Authorize]
        [HttpGet("list")]
        public ActionResult<IEnumerable<object>> ListUsers()
        {            
            var users = _users.Users
                .Select(u => new
                {
                    u.Id,
                    u.UserName,
                    u.Email                   
                })
                .ToList();

            return Ok(users);
        }

    }
}