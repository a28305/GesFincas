using Microsoft.Data.SqlClient;
using Gesfincas.Models;
using Gesfincas.Interfaces;

namespace Gesfincas.Repositories;

public class PisoRepository : IPisoRepository {
    private readonly string _connectionString;

    public PisoRepository(IConfiguration config) {
        _connectionString = config.GetConnectionString("GesFincasDB")!;
    }

    public async Task<IEnumerable<Piso>> GetAllPisos() {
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

    // LÓGICA N:M - Obtener los pisos de un vecino específico
    public async Task<IEnumerable<Piso>> GetPisosByUser(int idUser) {
        var lista = new List<Piso>();
        using var conn = new SqlConnection(_connectionString);
        var sql = @"SELECT p.* FROM Pisos p 
                    INNER JOIN User_Piso up ON p.id_piso = up.id_piso 
                    WHERE up.id_user = @uid";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@uid", idUser);
        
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

    // LÓGICA N:M - Asignar un vecino a un piso
    public async Task<bool> VincularUsuarioAPiso(int idUser, int idPiso) {
        using var conn = new SqlConnection(_connectionString);
        var sql = "INSERT INTO User_Piso (id_user, id_piso) VALUES (@uid, @pid)";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@uid", idUser);
        cmd.Parameters.AddWithValue("@pid", idPiso);
        
        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;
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
}