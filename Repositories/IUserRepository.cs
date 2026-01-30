using GesFincas.Models;

namespace GesFincas.Repositories;

public interface IUserRepository {
    Task<User?> GetByEmail(string email); // Para el Login
    Task<int> AddUser(User user); // Para el Registro
}