namespace User.Domain.Interfaces
{
    public interface ITokenService
    {
        (string Token, string Jti, DateTime Expiration) GenerateToken(string username, int? isAdmin);
    }
}
