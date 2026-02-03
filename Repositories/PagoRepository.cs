using Microsoft.Data.SqlClient;
using GesFincas.Models;
using GesFincas.Repositories;

namespace GesFincas.Repositories;

public class PagoRepository : IPagoRepository {
    private readonly string _connectionString;
    public PagoRepository(IConfiguration config) => _connectionString = config.GetConnectionString("GesFincasDB")!;

    public async Task<IEnumerable<Pago>> GetByUser(int userId) {
        var lista = new List<Pago>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT * FROM Pagos WHERE id_user = @uid", conn);
        cmd.Parameters.AddWithValue("@uid", userId);
        
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) {
            lista.Add(new Pago {
                Id_pago = (int)reader["id_pago"],
                Concepto = reader["concepto"].ToString()!,
                Cantidad = (decimal)reader["Cantidad"],
                Estado = reader["estado"].ToString()!,
                Id_user = (int)reader["id_user"]
            });
        }
        return lista;
    }

    public async Task<bool> MarcarComoPagado(int idPago) {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("UPDATE Pagos SET estado = 'Pagado' WHERE id_pago = @id", conn);
        cmd.Parameters.AddWithValue("@id", idPago);
        
        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}