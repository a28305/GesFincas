using Microsoft.Data.SqlClient;
using GesFincas.Models;
using GesFincas.Repositories; 

namespace GesFincas.Repositories;

public class IncidenciaRepository : IIncidenciaRepository {
    private readonly string _connectionString;
    
    public IncidenciaRepository(IConfiguration config) {
        _connectionString = config.GetConnectionString("GesFincasDB")!;
    }

    public async Task<IEnumerable<Incidencia>> GetAll() {
        var lista = new List<Incidencia>();
        using var conn = new SqlConnection(_connectionString);
        var sql = "SELECT i.* FROM Incidencias i";
        using var cmd = new SqlCommand(sql, conn);
        
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) {
            lista.Add(new Incidencia {
                Id_incidencias = (int)reader["id_incidencias"],
                Titulo = reader["Nombre"].ToString()!, // Mapeo de DB a Modelo
                Descripcion = reader["Descripcion"].ToString()!,
                Estado = reader["Estado"].ToString()!,
                Prioridad = reader["Prioridad"].ToString()!,
                Id_user = (int)reader["id_user"],
                Id_proveedor = reader["id_proveedor"] != DBNull.Value ? (int)reader["id_proveedor"] : null,
                Id_piso = reader["id_piso"] != DBNull.Value ? (int)reader["id_piso"] : null
            });
        }
        return lista;
    }

    public async Task<int> Create(Incidencia incidencia) {
        using var conn = new SqlConnection(_connectionString);
        var sql = @"INSERT INTO Incidencias (Nombre, Descripcion, Estado, Prioridad, id_user, id_proveedor,id_piso) 
                    VALUES (@nom, @desc, @est, @prio, @uid, @pid,@idp); 
                    SELECT SCOPE_IDENTITY();";
        
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@nom", incidencia.Titulo); // Usamos Titulo del modelo
        cmd.Parameters.AddWithValue("@desc", incidencia.Descripcion);
        cmd.Parameters.AddWithValue("@est", incidencia.Estado);
        cmd.Parameters.AddWithValue("@prio", incidencia.Prioridad);
        cmd.Parameters.AddWithValue("@uid", incidencia.Id_user);
        cmd.Parameters.AddWithValue("@pid", (object?)incidencia.Id_proveedor ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@idp", (object?)incidencia.Id_piso ?? DBNull.Value); // NUEVO

        await conn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task<bool> UpdateEstado(int id, string nuevoEstado) {
        using var conn = new SqlConnection(_connectionString);
        var sql = "UPDATE Incidencias SET Estado = @est WHERE id_incidencias = @id";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@est", nuevoEstado);
        cmd.Parameters.AddWithValue("@id", id);
        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}                                                                                                                                           