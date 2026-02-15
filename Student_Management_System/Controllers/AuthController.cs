using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Student_Management_System.DTO;
using Student_Management_System.Services;

namespace Student_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ITokenRepository _tokenRepository;

        public AuthController(UserManager<IdentityUser> userManager, ITokenRepository tokenRepository)
        {
            _userManager = userManager;
            _tokenRepository = tokenRepository;
        }

        // POST: /api/auth/register
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerRequestDto)
        {
            if (registerRequestDto == null || string.IsNullOrEmpty(registerRequestDto.UserName) || string.IsNullOrEmpty(registerRequestDto.Password))
                return BadRequest(new { Message = "Username and password are required" });

            var existingUser = await _userManager.FindByEmailAsync(registerRequestDto.UserName);
            if (existingUser != null)
                return BadRequest(new { Message = "User already exists" });

            var identityUser = new IdentityUser
            {
                UserName = registerRequestDto.UserName,
                Email = registerRequestDto.UserName
            };

            var identityResult = await _userManager.CreateAsync(identityUser, registerRequestDto.Password);
            if (!identityResult.Succeeded)
                return BadRequest(new { Errors = identityResult.Errors.Select(e => e.Description) });

            // Assign roles
            if (registerRequestDto.Roles != null && registerRequestDto.Roles.Any())
            {
                var roleResult = await _userManager.AddToRolesAsync(identityUser, registerRequestDto.Roles);
                if (!roleResult.Succeeded)
                    return BadRequest(new { Errors = roleResult.Errors.Select(e => e.Description) });
            }

            return Ok(new { Message = "User registered successfully" });
        }

        // POST: /api/auth/login
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequestDto)
        {
            if (loginRequestDto == null || string.IsNullOrEmpty(loginRequestDto.UserName) || string.IsNullOrEmpty(loginRequestDto.Password))
                return BadRequest(new { Message = "Username and password are required" });

            var user = await _userManager.FindByEmailAsync(loginRequestDto.UserName);
            if (user == null)
                return BadRequest(new { Message = "User not found" });

            var passwordValid = await _userManager.CheckPasswordAsync(user, loginRequestDto.Password);
            if (!passwordValid)
                return BadRequest(new { Message = "Invalid password" });

            // Get roles
            var roles = await _userManager.GetRolesAsync(user);
            if (roles == null || !roles.Any())
                return BadRequest(new { Message = "User has no assigned roles" });

            if (_tokenRepository == null)
                return StatusCode(500, new { Message = "Token service not available" });

            // Generate JWT token
            var jwtToken = _tokenRepository.CreateJWTToken(user, roles.ToList());
            var response = new LoginResponseDto
            {
                JwtToken = jwtToken
            };

            return Ok(response);
        }
    }
}
