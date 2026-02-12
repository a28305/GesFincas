using GesFincas.Models.Dto;
using GesFincas.Models;

namespace GesFincas.Services;

public interface IAuthService {
    Task<string?> Login(LoginDto loginDto);
    Task<bool> Register(UserDtoIn userDto);
    Task<User?> GetUserByEmail(string email);
    
}