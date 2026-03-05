using Microsoft.Data.SqlClient;
using GesFincas.Models;

namespace GesFincas.Repositories;

public class ReservaRepository : IReservaRepository {
    private readonly string _connectionString;
    
    public ReservaRepository(IConfiguration config) {
        _connectionString = config.GetConnectionString("GesFincasDB")!;
    }

    public async Task<bool> ComprobarDisponibilidad(int idZona, DateTime fecha, string tramo) {
        using var conn = new SqlConnection(_connectionString);
        var sql = "SELECT COUNT(*) FROM Reservas WHERE id_zona = @zona AND fecha_reserva = @fecha AND hora_inicio = @tramo";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@zona", idZona);
        cmd.Parameters.AddWithValue("@fecha", fecha);
        cmd.Parameters.AddWithValue("@tramo", tramo);
        
        await conn.OpenAsync();
        return (int)await cmd.ExecuteScalarAsync() == 0;
    }

    public async Task<int> CrearReserva(Reserva reserva) {
        using var conn = new SqlConnection(_connectionString);
        var sql = "INSERT INTO Reservas (id_user, id_zona, fecha_reserva, hora_inicio, hora_fin) VALUES (@u, @z, @f, @hi, @hf); SELECT SCOPE_IDENTITY();";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@u", reserva.Id_user);
        cmd.Parameters.AddWithValue("@z", reserva.Id_zona);
        cmd.Parameters.AddWithValue("@f", reserva.Fecha_reserva);
        cmd.Parameters.AddWithValue("@hi", reserva.Hora_inicio);
        cmd.Parameters.AddWithValue("@hf", reserva.Hora_fin);
        
        await conn.OpenAsync();
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    public async Task<IEnumerable<ZonaComun>> GetZonasComunes() {
        var lista = new List<ZonaComun>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT * FROM Zonas_Comunes", conn);
        
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) {
            lista.Add(new ZonaComun {
                Id_zona = (int)reader["id_zona"],
                Nombre = reader["nombre"].ToString()!,
                Capacidad_max = (int)reader["capacida_max"]
            });
        }
        return lista;
    }

    public async Task<IEnumerable<object>> GetByUsuario(int userId) {
        var lista = new List<object>();
        using var conn = new SqlConnection(_connectionString);
        var sql = @"SELECT r.id_reserva, r.fecha_reserva, r.hora_inicio, r.hora_fin, 
                           zc.nombre as nombre_zona
                    FROM Reservas r
                    INNER JOIN Zonas_Comunes zc ON r.id_zona = zc.id_zona
                    WHERE r.id_user = @uid
                    ORDER BY r.fecha_reserva DESC";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@uid", userId);
        
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) {
            lista.Add(new {
                id_reserva = (int)reader["id_reserva"],
                fecha = ((DateTime)reader["fecha_reserva"]).ToString("yyyy-MM-dd"),
                horario = reader["hora_inicio"].ToString() + " - " + reader["hora_fin"].ToString(),
                nombre_zona = reader["nombre_zona"].ToString()
            });
        }
        return lista;
    }

    // NUEVO: Devuelve los hora_inicio ocupados para una zona y fecha
    public async Task<IEnumerable<string>> GetHorariosOcupados(int idZona, DateTime fecha) {
        var lista = new List<string>();
        using var conn = new SqlConnection(_connectionString);
        var sql = "SELECT hora_inicio FROM Reservas WHERE id_zona = @zona AND fecha_reserva = @fecha";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@zona", idZona);
        cmd.Parameters.AddWithValue("@fecha", fecha);
        
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) {
            lista.Add(reader["hora_inicio"].ToString()!);
        }
        return lista;
    }
}