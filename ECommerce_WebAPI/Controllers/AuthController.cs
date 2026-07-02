using ECommerce_WebAPI.Models.Authentication;
using ECommerce_WebAPI.Services.Cotracts;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Filters;
using System.Net;

namespace ECommerce_WebAPI.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost("registeradmin")]
        [SwaggerRequestExample(typeof(RegistrationRequestDto), typeof(RegistrationRequestDtoExample))]
        public async Task<IActionResult> RegisterAdmin(
            [FromBody] RegistrationRequestDto model,
            [FromQuery] string accountConfirmationUrl)
        {
            var result = await authService.RegisterAdminAsync(model, accountConfirmationUrl);

            var response = new CommonResponse
            {
                Message = "Admin registered successfully",
                IsSuccess = true,
                HttpStatusCode = Convert.ToInt32(HttpStatusCode.Created),
                Result = result
            };

            return StatusCode(response.HttpStatusCode, response);
        }


        [HttpPost("registersupplier")]
        [SwaggerRequestExample(typeof(RegistrationRequestDto), typeof(RegistrationRequestDtoExample))]
        public async Task<IActionResult> RegisterSupplier(
            [FromBody] RegistrationRequestDto model,
            [FromQuery] string accountConfirmationUrl)
        {
            var result = await authService.RegisterSupplierAsync(model, accountConfirmationUrl);

            var response = new CommonResponse
            {
                Message = "Supplier registered successfully",
                IsSuccess = true,
                HttpStatusCode = Convert.ToInt32(HttpStatusCode.Created),
                Result = result
            };

            return StatusCode(response.HttpStatusCode, response);
        }


        [HttpPost("login")]
        [SwaggerRequestExample(typeof(LoginRequestDto), typeof(LoginRequestDtoExample))]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto model)
        {
            var result = await authService.LoginAsync(model);

            var response = new CommonResponse
            {
                Message = "Successful authorization",
                IsSuccess = true,
                HttpStatusCode = Convert.ToInt32(HttpStatusCode.OK),
                Result = result
            };

            return StatusCode(response.HttpStatusCode, response);
        }

        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail(
            [FromQuery] string userId,
            [FromQuery] string token)
        {
            await authService.ConfirmEmailAsync(userId, token);

            var response = new CommonResponse
            {
                Message = "Email confirmed successfully",
                IsSuccess = true,
                HttpStatusCode = Convert.ToInt32(HttpStatusCode.OK),
                Result = null
            };

            return StatusCode(response.HttpStatusCode, response);
        }
    }
}