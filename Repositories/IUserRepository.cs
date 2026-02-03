using GesFincas.Models;

namespace GesFincas.Repositories;

public interface IUserRepository {
    Task<User?> GetByEmail(string email);
    Task<int> AddUser(User user);
    Task<IEnumerable<User>> GetAll(); // ¡Nuevo!
    Task<User?> GetById(int id);      // ¡Nuevo!
    Task<bool> Delete(int id);        // ¡Nuevo!
}