using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GesFincas.Services;
using GesFincas.Models;
using GesFincas.Models.Dto;
using GesFincas.Repositories;


public class AuthService : IAuthService {
    private readonly IUserRepository _userRepo;
    private readonly IConfiguration _config;

    public AuthService(IUserRepository userRepo, IConfiguration config) {
        _userRepo = userRepo;
        _config = config;
    }

    public async Task<string?> Login(LoginDto loginDto) {
        var user = await _userRepo.GetByEmail(loginDto.Email);
        
        // En un TFG real, aquí usarías BCrypt para comparar contraseñas encriptadas
        if (user == null || user.Password != loginDto.Password) return null;

        return GenerarToken(user);
    }

    public async Task<bool> Register(UserDtoIn userDto) {
        var existingUser = await _userRepo.GetByEmail(userDto.Email);
        if (existingUser != null) return false;

        var newUser = new User {
            Name=userDto.Name,
            Email = userDto.Email,
            Password = userDto.Password, // Deberías encriptarla antes de guardar
            Role = "vecino" // Rol por defecto
        };

        return await _userRepo.AddUser(newUser) > 0;
    }

    private string GenerarToken(User user) {
        var jwtSettings = _config.GetSection("JWT");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!));
        
        var claims = new[] {
            new Claim(ClaimTypes.NameIdentifier, user.Id_user.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.Now.AddHours(8),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    public async Task<User?> GetUserByEmail(string email) {
    // Llama a tu repositorio de usuarios para buscar en la tabla 'Users'
    return await _userRepo.GetByEmail(email);

}
}