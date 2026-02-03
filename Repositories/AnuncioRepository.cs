using Microsoft.Data.SqlClient;
using GesFincas.Models;

namespace GesFincas.Repositories;

public class AnuncioRepository : IAnuncioRepository {
    private readonly string _connectionString;

    public AnuncioRepository(IConfiguration config) {
        _connectionString = config.GetConnectionString("GesFincasDB")!;
    }

    // Cambiamos el nombre de GetUltimosAnuncios a GetAll para que el Service no falle
    public async Task<IEnumerable<Anuncio>> GetAll() {
        var lista = new List<Anuncio>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT * FROM Anuncios ORDER BY id_anuncio DESC", conn);
        
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) {
            lista.Add(new Anuncio {
                Id_anuncio = (int)reader["id_anuncio"],
                Titulo = reader["titulo"].ToString()!,
                Contenido = reader["contenido"].ToString()!,
                Prioridad = reader["prioridad"].ToString()!,
                FechaPublicacion = (DateTime)reader["fechaPublicacion"],
                Foto_url = reader["foto_url"]?.ToString() ?? string.Empty
            });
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
            return new Anuncio {
                Id_anuncio = (int)reader["id_anuncio"],
                Titulo = reader["titulo"].ToString()!,
                Contenido = reader["contenido"].ToString()!,
                Prioridad = reader["prioridad"].ToString()!,
                Foto_url = reader["foto_url"]?.ToString() ?? string.Empty
            };
        }
        return null;
    }

    // Método que faltaba para Crear
    public async Task<int> Create(Anuncio anuncio) {
        using var conn = new SqlConnection(_connectionString);
        var sql = @"INSERT INTO Anuncios (titulo, contenido, prioridad, foto_url) 
                    VALUES (@t, @c, @p, @f); SELECT SCOPE_IDENTITY();";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@t", anuncio.Titulo);
        cmd.Parameters.AddWithValue("@c", anuncio.Contenido);
        cmd.Parameters.AddWithValue("@p", anuncio.Prioridad);
        cmd.Parameters.AddWithValue("@f", anuncio.Foto_url);

        await conn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    // Método que faltaba para Eliminar
    public async Task<bool> Delete(int id) {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("DELETE FROM Anuncios WHERE id_anuncio = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}