using Microsoft.Data.SqlClient;
using GesFincas.Models;
using System.Data;

namespace GesFincas.Repositories;


public class UserRepository : IUserRepository {
    private readonly string _connectionString;

    public UserRepository(IConfiguration configuration) {
        // Esto lee la frase que acabamos de poner en el appsettings
        _connectionString = configuration.GetConnectionString("GesFincasDB")!;
    }

    public async Task<User?> GetByEmail(string email) {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT * FROM Users WHERE email = @email", conn);
        cmd.Parameters.AddWithValue("@email", email);
        
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        
        if (await reader.ReadAsync()) {
            return new User {
                Id_user = (int)reader["id_user"], // Nombre exacto de tu diagrama
                Email = reader["email"].ToString()!,
                Password = reader["password"].ToString()!,
                Role = reader["role"].ToString()!
            };
        }
        return null;
    }

    public async Task<int> AddUser(User user) {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "INSERT INTO Users (email, password, role) VALUES (@email, @pass, @role); SELECT SCOPE_IDENTITY();", 
            conn);
        
        cmd.Parameters.AddWithValue("@email", user.Email);
        cmd.Parameters.AddWithValue("@pass", user.Password);
        cmd.Parameters.AddWithValue("@role", user.Role);

        await conn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }
}