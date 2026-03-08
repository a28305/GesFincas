using Microsoft.Data.SqlClient;
using GesFincas.Models;

namespace GesFincas.Repositories;

public class ProveedorRepository : IProveedorRepository {
    private readonly string _connectionString;

    public ProveedorRepository(IConfiguration config) {
        _connectionString = config.GetConnectionString("GesFincasDB")!;
    }

    // Devuelve todos los proveedores con el voto del usuario actual incluido
    public async Task<IEnumerable<Proveedor>> GetAll(int idUser) {
        var lista = new List<Proveedor>();
        using var conn = new SqlConnection(_connectionString);
        var sql = @"
            SELECT 
                p.id_proveedor,
                p.nombre,
                p.telefono,
                p.especialidad,
                p.calificacion,
                COUNT(v.id_valoracion)      AS total_votos,
                MAX(CASE WHEN v.id_user = @uid THEN v.puntuacion END) AS mi_valoracion
            FROM Proveedores p
            LEFT JOIN ValoracionesProveedores v ON p.id_proveedor = v.id_proveedor
            GROUP BY p.id_proveedor, p.nombre, p.telefono, p.especialidad, p.calificacion
            ORDER BY p.nombre ASC";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@uid", idUser);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) {
            lista.Add(new Proveedor {
                Id_proveedor = (int)reader["id_proveedor"],
                Nombre       = reader["nombre"].ToString()!,
                Telefono     = reader["telefono"].ToString()!,
                Especialidad = reader["especialidad"].ToString()!,
                Calificacion = reader["calificacion"] == DBNull.Value ? null : Convert.ToDecimal(reader["calificacion"]),
                TotalVotos   = Convert.ToInt32(reader["total_votos"]),
                MiValoracion = reader["mi_valoracion"] == DBNull.Value ? null : Convert.ToInt32(reader["mi_valoracion"])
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
        cmd.Parameters.AddWithValue("@c", (object?)proveedor.Calificacion ?? DBNull.Value);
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
                Nombre       = reader["nombre"].ToString()!,
                Especialidad = reader["especialidad"].ToString()!
            });
        }
        return lista;
    }

    // Inserta o actualiza el voto (UPSERT)
    public async Task<bool> ValorarProveedor(int idProveedor, int idUser, int puntuacion) {
        using var conn = new SqlConnection(_connectionString);
        var sql = @"
            MERGE ValoracionesProveedores AS target
            USING (SELECT @idp AS id_proveedor, @uid AS id_user) AS source
                ON target.id_proveedor = source.id_proveedor AND target.id_user = source.id_user
            WHEN MATCHED THEN
                UPDATE SET puntuacion = @punt, fecha = GETDATE()
            WHEN NOT MATCHED THEN
                INSERT (id_proveedor, id_user, puntuacion) VALUES (@idp, @uid, @punt);";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@idp",  idProveedor);
        cmd.Parameters.AddWithValue("@uid",  idUser);
        cmd.Parameters.AddWithValue("@punt", puntuacion);
        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
        return true;
    }

    // Recalcula y guarda el promedio en la tabla Proveedores
    public async Task ActualizarCalificacionPromedio(int idProveedor) {
        using var conn = new SqlConnection(_connectionString);
        var sql = @"
            UPDATE Proveedores
            SET calificacion = (
                SELECT AVG(CAST(puntuacion AS DECIMAL(3,2)))
                FROM ValoracionesProveedores
                WHERE id_proveedor = @idp
            )
            WHERE id_proveedor = @idp";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@idp", idProveedor);
        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }
}