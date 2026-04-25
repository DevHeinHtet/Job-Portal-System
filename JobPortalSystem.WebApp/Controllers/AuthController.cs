using JobPortalSystem.Application.Common.Dtos.Auth;
using JobPortalSystem.Application.Features.Auth.Commands.Login;
using JobPortalSystem.Application.Features.Auth.Commands.Registeration;
using JobPortalSystem.Infrastructure.Configurations;
using JobPortalSystem.WebApp.ViewModels;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json.Linq;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace JobPortalSystem.WebApp.Controllers
{
    public class AuthController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IConfiguration _configuration;

        // Add IConfiguration to constructor
        public AuthController(IMediator mediator, IConfiguration configuration)
        {
            _mediator = mediator;
            _configuration = configuration;
        }

        [HttpGet("login")]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost("login")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel loginVM)
        {
            if (!ModelState.IsValid)
                return View(loginVM);

            var loginCommand = new LoginCommand
            {
                Email = loginVM.Email,
                Password = loginVM.Password
            };

            var result = await _mediator.Send(loginCommand);
            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.ErrorMessage);
                return View(loginVM);
            }

            Response.Cookies.Append("AuthToken", result.Data.Token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddMinutes(60)
            });

            return RedirectToAction("Index", "Dashboard");
        }

        [HttpGet("register")]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost("register")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel registerVM)
        {
            if (!ModelState.IsValid)
                return View(registerVM);

            var registerCommand = new RegisterCommand
            {
                Email = registerVM.Email,
                Password = registerVM.Password,
                FirstName = registerVM.FirstName,
                LastName = registerVM.LastName,
                PhoneNumber = registerVM.PhoneNumber,
                UserRole = registerVM.UserRole
            };

            var result = await _mediator.Send(registerCommand);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.ErrorMessage);
                return View(registerVM);
            }

            TempData["Success"] = "Registration successful. Please login.";

            return RedirectToAction("Login", "Auth");
        }

        [HttpGet("debug-token")]
        public IActionResult DebugToken()
        {
            var tokenCookie = Request.Cookies["jwt"];

            if (string.IsNullOrEmpty(tokenCookie))
            {
                return Ok(new { hasToken = false, message = "No JWT cookie found" });
            }

            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();

                var jwtSecret = _configuration["JwtSettings:Secret"]; // If you injected IConfiguration
                var jwtIssuer = _configuration["JwtSettings:Issuer"];
                var jwtAudience = _configuration["JwtSettings:Audience"];

                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtIssuer,
                    ValidAudience = jwtAudience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
                };

                var principal = tokenHandler.ValidateToken(tokenCookie, validationParameters, out var validatedToken);

                return Ok(new
                {
                    isValid = true,
                    message = "Token is valid",
                    claims = principal.Claims.Select(c => new { c.Type, c.Value }),
                    token = tokenCookie.Substring(0, Math.Min(50, tokenCookie.Length)) + "..."
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    isValid = false,
                    error = ex.Message,
                    errorType = ex.GetType().Name,
                    token = tokenCookie.Substring(0, Math.Min(50, tokenCookie.Length)) + "..."
                });
            }
        }
    }
}
