using Microsoft.Data.SqlClient;
using GesFincas.Models;

namespace GesFincas.Repositories;

public class PisoRepository : IPisoRepository {
    private readonly string _connectionString;

    public PisoRepository(IConfiguration config) {
        _connectionString = config.GetConnectionString("GesFincasDB")!;
    }

    // Renombrado de GetAllPisos a GetAll para el Service
    public async Task<IEnumerable<Piso>> GetAll() {
        var lista = new List<Piso>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT * FROM Pisos", conn);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) {
            lista.Add(new Piso {
                Id_piso = (int)reader["id_piso"],
                Nombre = reader["nombre"].ToString()!,
                Direccion = reader["direccion"].ToString()!
            });
        }
        return lista;
    }

    public async Task<Piso?> GetById(int idPiso) {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT * FROM Pisos WHERE id_piso = @id", conn);
        cmd.Parameters.AddWithValue("@id", idPiso);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync()) {
            return new Piso {
                Id_piso = (int)reader["id_piso"],
                Nombre = reader["nombre"].ToString()!,
                Direccion = reader["direccion"].ToString()!
            };
        }
        return null;
    }

    // LÓGICA N:M - Usando el objeto UserPiso que espera el Service
    public async Task<bool> AddUserToPiso(UserPiso relacion) {
        using var conn = new SqlConnection(_connectionString);
        // Asegúrate que la tabla en SQL se llama UserPiso o User_Piso
        var sql = "INSERT INTO UserPiso (id_user, id_piso) VALUES (@uid, @pid)";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@uid", relacion.Id_user);
        cmd.Parameters.AddWithValue("@pid", relacion.Id_piso);
        
        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // LÓGICA N:M - Obtener los vecinos de un piso específico
    public async Task<IEnumerable<User>> GetUsersByPiso(int idPiso) {
        var lista = new List<User>();
        using var conn = new SqlConnection(_connectionString);
        var sql = @"SELECT u.* FROM Users u 
                    INNER JOIN UserPiso up ON u.id_user = up.id_user 
                    WHERE up.id_piso = @pid";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@pid", idPiso);
        
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) {
            lista.Add(new User {
                Id_user = (int)reader["id_user"],
                Name = reader["name"].ToString()!,
                Email = reader["email"].ToString()!,
                Role = reader["role"].ToString()!
            });
        }
        return lista;
    }
}