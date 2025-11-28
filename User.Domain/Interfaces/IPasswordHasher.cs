namespace User.Domain.Interfaces
{
    public interface IPasswordHasher
    {
        (string Salt, string Hash) CreatePasswordHash(string password);
        string HashPassword(string password, string salt);
        string ComputePHash(string password, string salt);
    }
}
