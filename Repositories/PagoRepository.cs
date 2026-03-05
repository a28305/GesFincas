using Microsoft.Data.SqlClient;
using GesFincas.Models;

namespace GesFincas.Repositories;

public class PagoRepository : IPagoRepository {
    private readonly string _connectionString;

    public PagoRepository(IConfiguration config) {
        _connectionString = config.GetConnectionString("GesFincasDB")!;
    }

    public async Task<IEnumerable<Pago>> GetByUsuario(int userId) {
        var lista = new List<Pago>();
        using var conn = new SqlConnection(_connectionString);
        var sql = @"SELECT id_pago, concepto, cantidad, fechaEmision, 
                           fechaVencimiento, fechaPago, estado, id_user, id_piso
                    FROM Pagos WHERE id_user = @uid ORDER BY fechaEmision DESC";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@uid", userId);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) { lista.Add(Map(reader)); }
        return lista;
    }

    public async Task<IEnumerable<object>> GetByPiso(int idPiso) {
        var lista = new List<object>();
        using var conn = new SqlConnection(_connectionString);
        var sql = @"SELECT p.id_pago, p.concepto, p.cantidad, p.fechaEmision,
                           p.fechaVencimiento, p.fechaPago, p.estado, p.id_user,
                           u.name as nombre_usuario
                    FROM Pagos p
                    INNER JOIN Users u ON p.id_user = u.id_user
                    WHERE p.id_piso = @pid
                    ORDER BY p.fechaEmision DESC";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@pid", idPiso);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) {
            lista.Add(new {
                id_pago = (int)reader["id_pago"],
                concepto = reader["concepto"].ToString(),
                cantidad = (decimal)reader["cantidad"],
                fechaEmision = reader["fechaEmision"] == DBNull.Value ? null : ((DateTime)reader["fechaEmision"]).ToString("yyyy-MM-dd"),
                fechaVencimiento = reader["fechaVencimiento"] == DBNull.Value ? null : ((DateTime)reader["fechaVencimiento"]).ToString("yyyy-MM-dd"),
                fechaPago = reader["fechaPago"] == DBNull.Value ? null : ((DateTime)reader["fechaPago"]).ToString("yyyy-MM-dd"),
                estado = reader["estado"].ToString(),
                id_user = (int)reader["id_user"],
                nombre_usuario = reader["nombre_usuario"].ToString()
            });
        }
        return lista;
    }

    public async Task<int> Create(Pago pago) {
        using var conn = new SqlConnection(_connectionString);
        var sql = @"INSERT INTO Pagos (concepto, cantidad, fechaEmision, fechaVencimiento, estado, id_user, id_piso)
                    VALUES (@c, @cant, @fe, @fv, @e, @uid, @pid); SELECT SCOPE_IDENTITY();";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@c", pago.Concepto);
        cmd.Parameters.AddWithValue("@cant", pago.Cantidad);
        cmd.Parameters.AddWithValue("@fe", pago.FechaEmision);
        cmd.Parameters.AddWithValue("@fv", (object?)pago.FechaVencimiento ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@e", pago.Estado);
        cmd.Parameters.AddWithValue("@uid", pago.Id_user);
        cmd.Parameters.AddWithValue("@pid", (object?)pago.Id_piso ?? DBNull.Value);
        await conn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task<bool> MarcarPagado(int idPago) {
        using var conn = new SqlConnection(_connectionString);
        var sql = "UPDATE Pagos SET estado = 'Pagado', fechaPago = @fp WHERE id_pago = @id";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idPago);
        cmd.Parameters.AddWithValue("@fp", DateTime.Now);
        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> Delete(int idPago) {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("DELETE FROM Pagos WHERE id_pago = @id", conn);
        cmd.Parameters.AddWithValue("@id", idPago);
        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private Pago Map(SqlDataReader reader) {
        return new Pago {
            Id_pago = (int)reader["id_pago"],
            Concepto = reader["concepto"]?.ToString() ?? "",
            Cantidad = (decimal)reader["cantidad"],
            FechaEmision = reader["fechaEmision"] == DBNull.Value ? DateTime.Now : (DateTime)reader["fechaEmision"],
            FechaVencimiento = reader["fechaVencimiento"] == DBNull.Value ? null : (DateTime)reader["fechaVencimiento"],
            FechaPago = reader["fechaPago"] == DBNull.Value ? null : (DateTime)reader["fechaPago"],
            Estado = reader["estado"]?.ToString() ?? "Pendiente",
            Id_user = (int)reader["id_user"],
            Id_piso = reader["id_piso"] == DBNull.Value ? null : (int)reader["id_piso"]
        };
    }
}