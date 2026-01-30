using Microsoft.Data.SqlClient;
using Gesfincas.Models;
using Gesfincas.Interfaces;

namespace Gesfincas.Repositories;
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
}