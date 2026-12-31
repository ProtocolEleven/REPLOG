using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RepLog.Application.Auth;


namespace RepLog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(AuthService auth) : ControllerBase
    {
        [HttpPost("Register")]
        public async Task<ActionResult<UserResponse>> Register(RegisterRequest request, CancellationToken ct)
        {
            try
            {
                var user = await auth.RegisterAsync(request, ct);

                return StatusCode(StatusCodes.Status201Created, user);
            }
            catch (EmailAlreadyTakenException ex)
            {
                return Problem(ex.Message, statusCode: StatusCodes.Status409Conflict);
            }
            catch (ArgumentException ex) 
            {
                return Problem(ex.Message, statusCode: StatusCodes.Status400BadRequest);
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login(LoginRequest request, CancellationToken ct)
        {
            try
            {
                var user = await auth.LoginAsync(request, ct);

                return Ok(user);
            }
            catch (InvalidCredentialsException ex)
            {
                return Problem(ex.Message, statusCode: StatusCodes.Status401Unauthorized);
            }
        }
    }
}
