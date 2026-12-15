using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SparePackaging.Application.Dtos;
using SparePackaging.Application.Helpers;
using SparePackaging.Application.IServices;
using SparePackaging.Application.ViewModels;
using System.Text;
using System.Threading.Tasks;
using SparePackaging.Application.Helpers.Extensions;
namespace SparePackaging.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        //Post api/auth/Register
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto modelDto)
        {
            if (modelDto == null)
            {
                return BadRequest(ApiResponseBuilder.GenerateBadRequest("Registration Failed", "Invalid input"));
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState.GetModelStateError();
                if (errors != null && errors.Count > 0)
                {
                    var msgBuilder = new StringBuilder();

                    foreach (var error in errors)
                    {
                        msgBuilder.AppendLine(error.ToString());
                    }

                    return BadRequest(ApiResponseBuilder.GenerateBadRequest("Registration Failed", msgBuilder.ToString()));
                }

                return BadRequest(ApiResponseBuilder.GenerateBadRequest("Registration Failed", "Invalid model data"));
            }

            var jwtTokenVm = await _authService.Register(modelDto);

            if (jwtTokenVm == null || string.IsNullOrEmpty(jwtTokenVm.JwtToken))
            {
                return BadRequest(ApiResponseBuilder.GenerateBadRequest("Registration Failed", jwtTokenVm?.Error ?? "Registration Failed"));
            }

            return Ok(ApiResponseBuilder.GenerateOK(jwtTokenVm, 200, "Ok", "User Registered Successfully"));
        }
        //Post api/auth/Login
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            //user name--test

            // password - Test@12345  isi login se check karna hai

            //          "vendorId": 3,
            //"userName": "XYZ Components User",
            //"password": "Test@12345",
            //"confirmedPassword": "Test@12345",
            //"email": "xyzvendor@example.com",
            //"phoneNumber": "9876543210",
            //"name": "xyzvendor",
            //"profileImage": ""
            /////////////////////////////////////
            
                  //          vendorId": 4,
                  //"userName": "Admin",
                  //"password": "Admin@123",
                  //"confirmedPassword": "Admin@123",
                  //"email": "admin@gmail.com",
                  //"phoneNumber": "8366270489",
                  //"name": "Admin",
                  //"profileImage": "string"


            if (loginDto == null)
            {
                return BadRequest(ApiResponseBuilder.GenerateBadRequest("Login Failed", "Invalid input"));
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState.GetModelStateError();
                if (errors != null && errors.Count > 0)
                {
                    var msgBuilder = new StringBuilder();

                    foreach (var error in errors)
                    {
                        msgBuilder.AppendLine(error.ToString());
                    }

                    return BadRequest(ApiResponseBuilder.GenerateBadRequest("Login Failed", msgBuilder.ToString()));
                }

                return BadRequest(ApiResponseBuilder.GenerateBadRequest("Registration Failed", "Invalid model data"));
            }

            var jwtTokenVm = await _authService.Login(loginDto);

            if (jwtTokenVm == null || string.IsNullOrEmpty(jwtTokenVm.JwtToken))
            {
                return BadRequest(ApiResponseBuilder.GenerateBadRequest("Login Failed", jwtTokenVm?.Error ?? "Registration Failed"));
            }

            return Ok(ApiResponseBuilder.GenerateOK(jwtTokenVm, 200, "Ok", "User Logged Successfully"));
        }


        // POST api/Auth/RefreshJwtToken
        [HttpPost("RefreshJwtToken")]
        public async Task<IActionResult> RefreshJwtToken([FromBody] JwtTokenVM tokenVm)
        {
            if (tokenVm == null ||
                string.IsNullOrEmpty(tokenVm.JwtToken) ||
                string.IsNullOrEmpty(tokenVm.RefreshToken))
                return BadRequest(ApiResponseBuilder.GenerateBadRequest("Refresh failed", "Invalid input"));

            var jwtTokenVm = await _authService.RefreshJwtToken(tokenVm);

            if (jwtTokenVm == null || string.IsNullOrEmpty(jwtTokenVm.JwtToken) ||string.IsNullOrEmpty(jwtTokenVm.RefreshToken))
                return BadRequest(ApiResponseBuilder.GenerateBadRequest("Refresh failed", $"{jwtTokenVm?.Error ?? "Invalid Token"}"));

            return Ok(ApiResponseBuilder.GenerateOK(jwtTokenVm, 200, "OK", "Token refreshed successfully"));
        }
    }
}
