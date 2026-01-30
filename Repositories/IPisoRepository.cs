using GesFincas.Models;


public interface IPisoRepository 
{
    // Obtener todos los pisos para el administrador
    Task<IEnumerable<Piso>> GetAllPisos();

    // Obtener un piso específico por su ID
    Task<Piso?> GetById(int idPiso);

    // LÓGICA N:M - Obtener los pisos vinculados a un usuario específico
    Task<IEnumerable<Piso>> GetPisosByUser(int idUser);

    // LÓGICA N:M - Vincular un usuario (vecino) a un piso en la tabla intermedia
    Task<bool> VincularUsuarioAPiso(int idUser, int idPiso);
}