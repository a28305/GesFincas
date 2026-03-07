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
        var sql = @"SELECT id_documentacion, nombre_archivo, ISNULL(url_descarga,'') as url_descarga,
                           ISNULL(tipo,'General') as tipo, ISNULL(descripcion,'') as descripcion,
                           fecha_subida, id_piso
                    FROM Documentacion WHERE id_piso = @pid ORDER BY fecha_subida DESC";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@pid", idPiso);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) {
            lista.Add(new Documentacion {
                Id_documentacion = (int)reader["id_documentacion"],
                Nombre_archivo = reader["nombre_archivo"]?.ToString() ?? "",
                Tipo = reader["tipo"]?.ToString() ?? "General",
                Descripcion = reader["descripcion"]?.ToString() ?? "",
                Url_descarga = reader["url_descarga"]?.ToString() ?? "",
                Fecha_subida = reader["fecha_subida"] == DBNull.Value ? null : (DateTime)reader["fecha_subida"],
                Id_piso = reader["id_piso"] == DBNull.Value ? null : (int)reader["id_piso"]
            });
        }
        return lista;
    }

    public async Task<int> Create(Documentacion doc) {
        using var conn = new SqlConnection(_connectionString);
        var sql = @"INSERT INTO Documentacion (nombre_archivo, tipo, descripcion, url_descarga, fecha_subida, id_piso)
                    VALUES (@n, @t, @d, @u, @f, @pid); SELECT SCOPE_IDENTITY();";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@n", doc.Nombre_archivo);
        cmd.Parameters.AddWithValue("@t", doc.Tipo);
        cmd.Parameters.AddWithValue("@d", doc.Descripcion ?? "");
        cmd.Parameters.AddWithValue("@u", doc.Url_descarga ?? "");
        cmd.Parameters.AddWithValue("@f", (object?)doc.Fecha_subida ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@pid", (object?)doc.Id_piso ?? DBNull.Value);
        await conn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task<bool> Delete(int id) {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("DELETE FROM Documentacion WHERE id_documentacion = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}