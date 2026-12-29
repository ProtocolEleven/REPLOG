using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RepLog.Application.Auth;
using static RepLog.Application.Auth.AuthContracts;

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
    }
}
