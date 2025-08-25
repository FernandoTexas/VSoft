using API.Domain.Entities;
using API.Notifications;
using Application.Dto;
using Application.Interfaces.Services;
using Application.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace API.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(UserManager<AppUser> u, IJwtTokenService jwt) : ControllerBase
    {        

        [HttpPost("login")]
        public async Task<ActionResult<LoginResultDto>> Login(LoginDto dto)
        {
            var user = await u.FindByNameAsync(dto.UserName);
            if (user == null) return Unauthorized();
            if (!await u.CheckPasswordAsync(user, dto.Password)) 
               return BadRequest("Usuário ou senha inválidos.");

            var token = jwt.Generate(user);
            return new LoginResultDto(token, user.Id, user.UserName!);
        }
    }

    [Route("debug")]
    public class DebugController : ControllerBase
    {
        private readonly IHubContext<TaskHub> _hub;
        public DebugController(IHubContext<TaskHub> hub) => _hub = hub;

        [HttpPost("broadcast")]
        public async Task<IActionResult> Broadcast([FromBody] object payload)
        {
            await _hub.Clients.All.SendAsync("taskAssigned", payload);
            return Ok(new { sent = true });
        }
    }
}