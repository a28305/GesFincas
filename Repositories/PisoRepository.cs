using Microsoft.Data.SqlClient;
using GesFincas.Models;
using GesFincas.Models.Dto;


namespace GesFincas.Repositories;

public class PisoRepository : IPisoRepository {
    private readonly string _connectionString;

    public PisoRepository(IConfiguration config) {
        _connectionString = config.GetConnectionString("GesFincasDB")!;
    }

    public async Task<IEnumerable<Piso>> GetAll() {
        var lista = new List<Piso>();
        using var conn = new SqlConnection(_connectionString);
        // Seleccionamos columnas específicas por seguridad y rendimiento
        using var cmd = new SqlCommand("SELECT id_piso, nombre, direccion FROM Pisos", conn);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) {
            lista.Add(new Piso {
                Id_piso = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Direccion = reader.IsDBNull(2) ? "" : reader.GetString(2)
            });
        }
        return lista;
    }

    public async Task<Piso?> GetById(int idPiso) {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT id_piso, nombre, direccion FROM Pisos WHERE id_piso = @id", conn);
        cmd.Parameters.AddWithValue("@id", idPiso);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync()) {
            return new Piso {
                Id_piso = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Direccion = reader.IsDBNull(2) ? "" : reader.GetString(2)
            };
        }
        return null;
    }

    public async Task<bool> AddUserToPiso(UserPiso relacion) {
        using var conn = new SqlConnection(_connectionString);
        // ¡OJO! Verifica si tu tabla es 'UserPiso' o 'User_Pisos' en SQL Server
        var sql = "INSERT INTO UserPiso (id_user, id_piso) VALUES (@uid, @pid)";
        using var cmd = new SqlCommand(sql, conn);
        
        // Usamos los nombres de propiedad que definiste: Id_user e Id_piso
        cmd.Parameters.AddWithValue("@uid", relacion.Id_user);
        cmd.Parameters.AddWithValue("@pid", relacion.Id_piso);
        
        await conn.OpenAsync();
        try {
            return await cmd.ExecuteNonQueryAsync() > 0;
        } catch (SqlException ex) {
            // Esto captura si intentas insertar un duplicado o un ID que no existe
            Console.WriteLine("Error SQL: " + ex.Message);
            return false;
        }
    }

    public async Task<IEnumerable<User>> GetUsersByPiso(int idPiso) {
        var lista = new List<User>();
        using var conn = new SqlConnection(_connectionString);
        // Consulta optimizada para traer los vecinos del piso
        var sql = @"SELECT u.id_user, u.name, u.email, u.role 
                    FROM Users u 
                    INNER JOIN UserPiso up ON u.id_user = up.id_user 
                    WHERE up.id_piso = @pid";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@pid", idPiso);
        
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) {
            lista.Add(new User {
                Id_user = reader.GetInt32(0),
                Name = reader.IsDBNull(1) ? "" : reader.GetString(1), // Evita errores si el nombre es NULL
                Email = reader.GetString(2),
                Role = reader.GetString(3)
            });
        }
        return lista;
    }
    public async Task<IEnumerable<Piso>> GetPisosByUser(int idUser) {
    var lista = new List<Piso>();
    using var conn = new SqlConnection(_connectionString);
    
    // Consulta para traer los pisos asociados a Daniel (ID 7)
    var sql = @"SELECT p.id_piso, p.nombre, p.direccion 
                FROM Pisos p 
                INNER JOIN UserPiso up ON p.id_piso = up.id_piso 
                WHERE up.id_user = @uid";
                
    using var cmd = new SqlCommand(sql, conn);
    cmd.Parameters.AddWithValue("@uid", idUser);
    
    await conn.OpenAsync();
    using var reader = await cmd.ExecuteReaderAsync();
    while (await reader.ReadAsync()) {
        lista.Add(new Piso {
            Id_piso = reader.GetInt32(0),
            Nombre = reader.GetString(1),
            Direccion = reader.IsDBNull(2) ? "" : reader.GetString(2)
        });
    }
    return lista;
}
public async Task<bool> CrearPiso(Piso piso) {
    using var conn = new SqlConnection(_connectionString);
    var sql = "INSERT INTO Pisos (nombre, direccion) VALUES (@nombre, @direccion)";
    using var cmd = new SqlCommand(sql, conn);
    cmd.Parameters.AddWithValue("@nombre", piso.Nombre);
    cmd.Parameters.AddWithValue("@direccion", piso.Direccion);
    
    await conn.OpenAsync();
    return await cmd.ExecuteNonQueryAsync() > 0;
}
public async Task<MiPisoDto?> GetDetallesPisoByUser(int userId) {
    using var conn = new SqlConnection(_connectionString);
    // Unimos la tabla de Pisos con la de UserPiso para tener el nombre y la puerta juntos
    var sql = @"SELECT p.nombre as Nombre, p.direccion 
                FROM Pisos p 
                INNER JOIN UserPiso up ON p.id_piso = up.id_piso 
                WHERE up.id_user = @uid";
                
    using var cmd = new SqlCommand(sql, conn);
    cmd.Parameters.AddWithValue("@uid", userId);
    
    await conn.OpenAsync();
    using var reader = await cmd.ExecuteReaderAsync();
    
    if (await reader.ReadAsync()) {
        return new MiPisoDto {
            Nombre = reader["Nombre"].ToString() ?? "",
            Direccion = reader["direccion"].ToString() ?? ""
        };
    }
    return null;
}
}