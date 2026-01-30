using Microsoft.Data.SqlClient;
using Gesfincas.Models;
using Gesfincas.Interfaces;

namespace Gesfincas.Repositories;
public class ProveedorRepository : IProveedorRepository {
    private readonly string _connectionString;
    public ProveedorRepository(IConfiguration config) => _connectionString = config.GetConnectionString("GesFincasDB")!;

    public async Task<IEnumerable<Proveedor>> GetByPiso(int idPiso) {
        var lista = new List<Proveedor>();
        using var conn = new SqlConnection(_connectionString);
        // JOIN entre Proveedor y la tabla intermedia PisoProveedor
        var sql = @"SELECT p.* FROM Proveedor p 
                    INNER JOIN Piso_Proveedor pp ON p.id_proveedor = pp.id_proveedor 
                    WHERE pp.id_piso = @idp";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@idp", idPiso);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) {
            lista.Add(new Proveedor {
                Id_proveedor = (int)reader["id_proveedor"],
                Nombre = reader["nombre"].ToString()!,
                Especialidad = reader["especialidad"].ToString()!
            });
        }
        return lista;
    }

    public async Task<bool> AsignarPiso(int idPiso, int idProveedor) {
        using var conn = new SqlConnection(_connectionString);
        var sql = "INSERT INTO Piso_Proveedor (id_piso, id_proveedor) VALUES (@ip, @ipro)";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ip", idPiso);
        cmd.Parameters.AddWithValue("@ipro", idProveedor);
        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}