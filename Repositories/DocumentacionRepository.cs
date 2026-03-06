using Microsoft.Data.SqlClient;
using GesFincas.Models;

namespace GesFincas.Repositories;

public class DocumentacionRepository : IDocumentacionRepository {
    private readonly string _connectionString;

    public DocumentacionRepository(IConfiguration config) {
        _connectionString = config.GetConnectionString("GesFincasDB")!;
    }

    public async Task<IEnumerable<Documentacion>> GetByPiso(int idPiso) {
        var lista = new List<Documentacion>();
        using var conn = new SqlConnection(_connectionString);
        var sql = @"SELECT id_documento, titulo, categoria, ISNULL(descripcion,'') as descripcion,
                           ISNULL(archivo_url,'') as archivo_url, fecha_subida, id_piso
                    FROM Documentacion WHERE id_piso = @pid ORDER BY fecha_subida DESC";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@pid", idPiso);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) {
            lista.Add(new Documentacion {
                Id_documento = (int)reader["id_documento"],
                Titulo = reader["titulo"]?.ToString() ?? "",
                Categoria = reader["categoria"]?.ToString() ?? "General",
                Descripcion = reader["descripcion"]?.ToString() ?? "",
                Archivo_url = reader["archivo_url"]?.ToString() ?? "",
                Fecha_subida = reader["fecha_subida"] == DBNull.Value ? DateTime.Now : (DateTime)reader["fecha_subida"],
                Id_piso = reader["id_piso"] == DBNull.Value ? null : (int)reader["id_piso"]
            });
        }
        return lista;
    }

    public async Task<int> Create(Documentacion doc) {
        using var conn = new SqlConnection(_connectionString);
        var sql = @"INSERT INTO Documentacion (titulo, categoria, descripcion, archivo_url, fecha_subida, id_piso)
                    VALUES (@t, @c, @d, @a, @f, @pid); SELECT SCOPE_IDENTITY();";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@t", doc.Titulo);
        cmd.Parameters.AddWithValue("@c", doc.Categoria);
        cmd.Parameters.AddWithValue("@d", doc.Descripcion ?? "");
        cmd.Parameters.AddWithValue("@a", doc.Archivo_url ?? "");
        cmd.Parameters.AddWithValue("@f", doc.Fecha_subida);
        cmd.Parameters.AddWithValue("@pid", (object?)doc.Id_piso ?? DBNull.Value);
        await conn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task<bool> Delete(int id) {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("DELETE FROM Documentacion WHERE id_documento = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}