using Microsoft.Data.SqlClient;
using GesFincas.Models;

namespace GesFincas.Repositories;

public class MensajeRepository : IMensajeRepository {
    private readonly string _connectionString;

    public MensajeRepository(IConfiguration config) {
        _connectionString = config.GetConnectionString("GesFincasDB")!;
    }

    public async Task<IEnumerable<Mensaje>> GetByPiso(int idPiso, int limit = 50) {
        var lista = new List<Mensaje>();
        using var conn = new SqlConnection(_connectionString);
        var sql = $@"SELECT TOP {limit} m.id_mensaje, m.contenido, m.fecha_envio, m.id_user, m.id_piso,
                            ISNULL(m.nombre_usuario, u.name) as nombre_usuario
                     FROM Mensajes m
                     LEFT JOIN Users u ON m.id_user = u.id_user
                     WHERE m.id_piso = @pid
                     ORDER BY m.fecha_envio ASC";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@pid", idPiso);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) {
            lista.Add(new Mensaje {
                Id_mensaje = (int)reader["id_mensaje"],
                Contenido = reader["contenido"]?.ToString() ?? "",
                Fecha_envio = (DateTime)reader["fecha_envio"],
                Id_user = (int)reader["id_user"],
                Id_piso = (int)reader["id_piso"],
                Nombre_usuario = reader["nombre_usuario"]?.ToString() ?? "Usuario"
            });
        }
        return lista;
    }

    public async Task<int> Create(Mensaje msg) {
        using var conn = new SqlConnection(_connectionString);
        var sql = @"INSERT INTO Mensajes (contenido, fecha_envio, id_user, id_piso, nombre_usuario)
                    VALUES (@c, @f, @uid, @pid, @n); SELECT SCOPE_IDENTITY();";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@c", msg.Contenido);
        cmd.Parameters.AddWithValue("@f", DateTime.Now);
        cmd.Parameters.AddWithValue("@uid", msg.Id_user);
        cmd.Parameters.AddWithValue("@pid", msg.Id_piso);
        cmd.Parameters.AddWithValue("@n", msg.Nombre_usuario ?? "");
        await conn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }
}