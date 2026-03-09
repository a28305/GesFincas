using Microsoft.Data.SqlClient;
using GesFincas.Models;

namespace GesFincas.Repositories;

public class AnuncioRepository : IAnuncioRepository {
    private readonly string _connectionString;

    public AnuncioRepository(IConfiguration config) {
        _connectionString = config.GetConnectionString("GesFincasDB")!;
    }

    public async Task<IEnumerable<Anuncio>> GetAll() {
        var lista = new List<Anuncio>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT * FROM Anuncios ORDER BY id_anuncio DESC", conn);
        
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) {
            lista.Add(MapAnuncio(reader));
        }
        return lista;
    }

    // NUEVO: Obtener anuncios filtrados por piso
    public async Task<IEnumerable<Anuncio>> GetByPiso(int idPiso) {
        var lista = new List<Anuncio>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "SELECT * FROM Anuncios WHERE id_piso = @pid ORDER BY id_anuncio DESC", conn);
        cmd.Parameters.AddWithValue("@pid", idPiso);
        
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) {
            lista.Add(MapAnuncio(reader));
        }
        return lista;
    }

    public async Task<Anuncio?> GetById(int id) {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT * FROM Anuncios WHERE id_anuncio = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync()) {
            return MapAnuncio(reader);
        }
        return null;
    }

    // MODIFICADO: Ahora incluye id_piso en el INSERT
    public async Task<int> Create(Anuncio anuncio) {
        using var conn = new SqlConnection(_connectionString);
        var sql = @"INSERT INTO Anuncios (titulo, contenido, prioridad, foto_url, id_piso) 
                    VALUES (@t, @c, @p, @f, @pid); SELECT SCOPE_IDENTITY();";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@t", anuncio.Titulo);
        cmd.Parameters.AddWithValue("@c", anuncio.Contenido);
        cmd.Parameters.AddWithValue("@p", anuncio.Prioridad);
        cmd.Parameters.AddWithValue("@f", anuncio.Foto_url ?? "");
        cmd.Parameters.AddWithValue("@pid", (object?)anuncio.Id_piso ?? DBNull.Value);

        await conn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task<bool> Delete(int id) {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("DELETE FROM Anuncios WHERE id_anuncio = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // Helper para no repetir el mapeo
    private Anuncio MapAnuncio(SqlDataReader reader) {
        return new Anuncio {
            Id_anuncio = (int)reader["id_anuncio"],
            Titulo = reader["titulo"].ToString()!,
            Contenido = reader["contenido"].ToString()!,
            Prioridad = reader["prioridad"].ToString()!,
            FechaPublicacion = (DateTime)reader["fechaPublicacion"],
            Foto_url = reader["foto_url"]?.ToString() ?? string.Empty,
            Id_piso = reader["id_piso"] == DBNull.Value ? null : (int)reader["id_piso"]
        };
    }
}