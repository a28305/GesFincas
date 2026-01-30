using Microsoft.Data.SqlClient;
using GesFincas.Models;
using Gesfincas.Repositories; // Asegúrate de que la interfaz esté accesible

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
        
        // Ahora coinciden con las propiedades del modelo corregido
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
}