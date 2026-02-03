using Microsoft.Data.SqlClient;
using GesFincas.Models;

namespace GesFincas.Repositories;

public class ZonaComunRepository : IZonaComunRepository {
    private readonly string _connectionString;

    public ZonaComunRepository(IConfiguration config) {
        _connectionString = config.GetConnectionString("GesFincasDB")!;
    }

    public async Task<IEnumerable<ZonaComun>> GetAll() {
        var lista = new List<ZonaComun>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT * FROM Zonas_Comunes", conn);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) {
            lista.Add(new ZonaComun {
                Id_zona = (int)reader["id_zona"],
                Nombre = reader["nombre"].ToString()!,
                Descripcion = reader["descripcion"].ToString()!,
                Capacidad_max = (int)reader["capacida_max"] // Según tu script SQL
            });
        }
        return lista;
    }

    public async Task<ZonaComun?> GetById(int id) {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT * FROM Zonas_Comunes WHERE id_zona = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync()) {
            return new ZonaComun {
                Id_zona = (int)reader["id_zona"],
                Nombre = reader["nombre"].ToString()!,
                Descripcion = reader["descripcion"].ToString()!,
                Capacidad_max = (int)reader["capacida_max"]
            };
        }
        return null;
    }

    public async Task<int> Create(ZonaComun zona) {
        using var conn = new SqlConnection(_connectionString);
        var sql = @"INSERT INTO Zonas_Comunes (nombre, descripcion, capacida_max) 
                    VALUES (@n, @d, @c); SELECT SCOPE_IDENTITY();";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@n", zona.Nombre);
        cmd.Parameters.AddWithValue("@d", zona.Descripcion);
        cmd.Parameters.AddWithValue("@c", zona.Capacidad_max);
        await conn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task<bool> Delete(int id) {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("DELETE FROM Zonas_Comunes WHERE id_zona = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}