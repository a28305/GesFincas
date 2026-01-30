using Microsoft.Data.SqlClient;
using GesFincas.Models;
using GesFincas.Repositories;

namespace GesFincas.Repositories;

public class AnuncioRepository : IAnuncioRepository {
    private readonly string _connectionString;

    public AnuncioRepository(IConfiguration config) {
        _connectionString = config.GetConnectionString("GesFincasDB")!; //
    }

    public async Task<IEnumerable<Anuncio>> GetUltimosAnuncios() {
        var lista = new List<Anuncio>();
        using var conn = new SqlConnection(_connectionString);
        // Traemos los anuncios según tu tabla Anuncios
        using var cmd = new SqlCommand("SELECT TOP 10 * FROM Anuncios ORDER BY id_anuncio DESC", conn);
        
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) {
            lista.Add(new Anuncio {
                Id_anuncio = (int)reader["id_anuncio"],
                Titulo = reader["titulo"].ToString()!,
                Contenido = reader["contenido"].ToString()!,
                Foto_url = reader["foto_url"]?.ToString() ?? string.Empty //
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
                Contenido = reader["contenido"].ToString()!
            };
        }
        return null;
    }
}