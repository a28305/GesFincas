using GesFincas.Models.Dto;

namespace GesFincas.Services;

public interface IAuthService {
    Task<string?> Login(LoginDto loginDto);
    Task<bool> Register(UserDtoIn userDto);
}