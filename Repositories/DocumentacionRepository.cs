using Microsoft.Data.SqlClient;
using GesFincas.Models;
using GesFincas.Repositories;

namespace GesFincas.Repositories;

public class DocumentacionRepository : IDocumentacionRepository {
    private readonly string _connectionString;
    public DocumentacionRepository(IConfiguration config) => _connectionString = config.GetConnectionString("GesFincasDB")!;

    public async Task<IEnumerable<Documentacion>> GetByPiso(int idPiso) {
        var lista = new List<Documentacion>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT * FROM Documentacion WHERE id_piso = @ip", conn);
        cmd.Parameters.AddWithValue("@ip", idPiso);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) {
            lista.Add(new Documentacion {
                Id_documentacion = (int)reader["id_documentacion"],
                Nombre_archivo = reader["nombre_archivo"].ToString()!,
                Url_descarga = reader["url_descarga"].ToString()!
            });
        }
        return lista;
    }

    // Método añadido para que la interfaz no dé error
    public async Task<int> UploadDocumento(Documentacion doc) {
        using var conn = new SqlConnection(_connectionString);
        // Ajustado a los nombres de tu tabla Documentacion
        var sql = "INSERT INTO Documentacion (nombre_archivo, url_descarga, id_piso) VALUES (@nom, @url, @idp); SELECT SCOPE_IDENTITY();";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@nom", doc.Nombre_archivo);
        cmd.Parameters.AddWithValue("@url", doc.Url_descarga);
        cmd.Parameters.AddWithValue("@idp", doc.Id_piso);

        await conn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }
}