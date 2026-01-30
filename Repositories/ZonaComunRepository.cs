using Microsoft.Data.SqlClient;
using GesFincas.Models;

namespace Gesfincas.Repositories;

public class ZonaComunRepository : IZonaComunRepository {
    private readonly string _connectionString;

    public ZonaComunRepository(IConfiguration config) {
        _connectionString = config.GetConnectionString("GesFincasDB")!; //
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
                Descripcion = reader["descripcion"]?.ToString() ?? string.Empty,
                Capacidad_max = (int)reader["capacida_max"] // Nombre exacto de tu DB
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
                Capacidad_max = (int)reader["capacida_max"]
            };
        }
        return null;
    }
}