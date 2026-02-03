using GesFincas.Models;
using GesFincas.Repositories;

namespace GesFincas.Services;

public class UserService : IUserService {
    private readonly IUserRepository _userRepo;

    public UserService(IUserRepository userRepo) {
        _userRepo = userRepo;
    }

    public async Task<IEnumerable<User>> ListarTodos() => await _userRepo.GetAll();
    public async Task<User?> ObtenerPorId(int id) => await _userRepo.GetById(id);
    public async Task<bool> EliminarUsuario(int id) => await _userRepo.Delete(id);
}