using Microsoft.Data.SqlClient;
using GesFincas.Models;

namespace GesFincas.Repositories;

public class ProveedorRepository : IProveedorRepository {
    private readonly string _connectionString;
    
    public ProveedorRepository(IConfiguration config) {
        _connectionString = config.GetConnectionString("GesFincasDB")!;
    }

    public async Task<IEnumerable<Proveedor>> GetAll() {
        var lista = new List<Proveedor>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT * FROM Proveedores", conn);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) {
            lista.Add(new Proveedor {
                Id_proveedor = (int)reader["id_proveedor"],
                Nombre = reader["nombre"].ToString()!,
                Telefono = reader["telefono"].ToString()!,
                Especialidad = reader["especialidad"].ToString()!,
                Calificacion = reader["calificacion"].ToString()!
            });
        }
        return lista;
    }

    public async Task<int> Create(Proveedor proveedor) {
        using var conn = new SqlConnection(_connectionString);
        var sql = @"INSERT INTO Proveedores (nombre, telefono, especialidad, calificacion) 
                    VALUES (@n, @t, @e, @c); SELECT SCOPE_IDENTITY();";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@n", proveedor.Nombre);
        cmd.Parameters.AddWithValue("@t", proveedor.Telefono);
        cmd.Parameters.AddWithValue("@e", proveedor.Especialidad);
        cmd.Parameters.AddWithValue("@c", proveedor.Calificacion);
        await conn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task<bool> AsignarPiso(int idPiso, int idProveedor) {
        using var conn = new SqlConnection(_connectionString);
        var sql = "INSERT INTO PisoProveedor (id_piso, id_proveedor) VALUES (@ip, @ipro)";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ip", idPiso);
        cmd.Parameters.AddWithValue("@ipro", idProveedor);
        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<IEnumerable<Proveedor>> GetByPiso(int idPiso) {
        var lista = new List<Proveedor>();
        using var conn = new SqlConnection(_connectionString);
        var sql = @"SELECT p.* FROM Proveedores p 
                    INNER JOIN PisoProveedor pp ON p.id_proveedor = pp.id_proveedor 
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
}