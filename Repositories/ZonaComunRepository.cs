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
        using var cmd = new SqlCommand(
            "SELECT id_zona, nombre, descripcion, capacida_max, ISNULL(foto_url,'') as foto_url, id_piso FROM Zonas_Comunes", conn);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) {
            lista.Add(Map(reader));
        }
        return lista;
    }

    // NUEVO: filtrar por piso
    public async Task<IEnumerable<ZonaComun>> GetByPiso(int idPiso) {
        var lista = new List<ZonaComun>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "SELECT id_zona, nombre, descripcion, capacida_max, ISNULL(foto_url,'') as foto_url, id_piso FROM Zonas_Comunes WHERE id_piso = @pid", conn);
        cmd.Parameters.AddWithValue("@pid", idPiso);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) {
            lista.Add(Map(reader));
        }
        return lista;
    }

    public async Task<ZonaComun?> GetById(int id) {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "SELECT id_zona, nombre, descripcion, capacida_max, ISNULL(foto_url,'') as foto_url, id_piso FROM Zonas_Comunes WHERE id_zona = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync()) return Map(reader);
        return null;
    }

    public async Task<int> Create(ZonaComun zona) {
        using var conn = new SqlConnection(_connectionString);
        var sql = @"INSERT INTO Zonas_Comunes (nombre, descripcion, capacida_max, foto_url, id_piso) 
                    VALUES (@n, @d, @c, @f, @pid); SELECT SCOPE_IDENTITY();";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@n", zona.Nombre);
        cmd.Parameters.AddWithValue("@d", zona.Descripcion ?? "");
        cmd.Parameters.AddWithValue("@c", zona.Capacidad_max);
        cmd.Parameters.AddWithValue("@f", zona.Foto_url ?? "");
        cmd.Parameters.AddWithValue("@pid", (object?)zona.Id_piso ?? DBNull.Value);
        await conn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task<bool> Delete(int id) {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();
        // Borrar reservas asociadas primero
        using var cmdRes = new SqlCommand("DELETE FROM Reservas WHERE id_zona = @id", conn);
        cmdRes.Parameters.AddWithValue("@id", id);
        await cmdRes.ExecuteNonQueryAsync();
        // Borrar zona
        using var cmd = new SqlCommand("DELETE FROM Zonas_Comunes WHERE id_zona = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private ZonaComun Map(SqlDataReader reader) {
        return new ZonaComun {
            Id_zona = (int)reader["id_zona"],
            Nombre = reader["nombre"]?.ToString() ?? "",
            Descripcion = reader["descripcion"]?.ToString() ?? "",
            Capacidad_max = reader["capacida_max"] == DBNull.Value ? 0 : (int)reader["capacida_max"],
            Foto_url = reader["foto_url"]?.ToString() ?? "",
            Id_piso = reader["id_piso"] == DBNull.Value ? null : (int)reader["id_piso"]
        };
    }
}