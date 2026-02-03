using Microsoft.Data.SqlClient;
using GesFincas.Models;
using System.Data;

namespace GesFincas.Repositories;

public class UserRepository : IUserRepository {
    private readonly string _connectionString;

    public UserRepository(IConfiguration configuration) {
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
                Id_user = (int)reader["id_user"],
                Name = reader["name"]?.ToString() ?? string.Empty, // Incluimos Name
                Email = reader["email"].ToString()!,
                Password = reader["password"].ToString()!,
                Role = reader["role"].ToString()!,
                Piso = reader["piso"]?.ToString() // Opcional según tu modelo
            };
        }
        return null;
    }

    public async Task<int> AddUser(User user) {
        using var conn = new SqlConnection(_connectionString);
        // Añadimos 'name' a la inserción
        var sql = "INSERT INTO Users (name, email, password, role, piso) VALUES (@name, @email, @pass, @role, @piso); SELECT SCOPE_IDENTITY();";
        using var cmd = new SqlCommand(sql, conn);
        
        cmd.Parameters.AddWithValue("@name", user.Name);
        cmd.Parameters.AddWithValue("@email", user.Email);
        cmd.Parameters.AddWithValue("@pass", user.Password);
        cmd.Parameters.AddWithValue("@role", user.Role);
        cmd.Parameters.AddWithValue("@piso", (object)user.Piso ?? DBNull.Value);

        await conn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    // --- MÉTODOS NUEVOS PARA EL USER SERVICE ---

    public async Task<IEnumerable<User>> GetAll() {
        var lista = new List<User>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT * FROM Users", conn);
        
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) {
            lista.Add(new User {
                Id_user = (int)reader["id_user"],
                Name = reader["name"]?.ToString() ?? string.Empty,
                Email = reader["email"].ToString()!,
                Role = reader["role"].ToString()!
            });
        }
        return lista;
    }

    public async Task<User?> GetById(int id) {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT * FROM Users WHERE id_user = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync()) {
            return new User {
                Id_user = (int)reader["id_user"],
                Name = reader["name"]?.ToString() ?? string.Empty,
                Email = reader["email"].ToString()!,
                Role = reader["role"].ToString()!
            };
        }
        return null;
    }

    public async Task<bool> Delete(int id) {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("DELETE FROM Users WHERE id_user = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        
        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}