namespace Gesfincas.Repositories;

public class IncidenciaRepository : IIncidenciaRepository {
    private readonly string _connectionString;
    public IncidenciaRepository(IConfiguration config) => _connectionString = config.GetConnectionString("GesFincasDB")!;

    public async Task<IEnumerable<Incidencia>> GetAll() {
        using var conn = new SqlConnection(_connectionString);
        // Usamos INNER JOIN para saber qué usuario puso la incidencia
        var sql = "SELECT i.*, u.email FROM Incidencias i INNER JOIN Users u ON i.id_user = u.id_user";
        using var cmd = new SqlCommand(sql, conn);
        await conn.OpenAsync();
        // Aquí iría la lógica del reader similar a BebidaRepository
        return new List<Incidencia>(); // (Simplificado para el ejemplo)
    }
}