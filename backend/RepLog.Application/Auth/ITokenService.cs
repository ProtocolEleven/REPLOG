using RepLog.Domain.Entities;

namespace RepLog.Application.Auth
{
    public interface ITokenService
    {
        string CreateAccessToken(User user);
    }
}
