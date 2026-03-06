using GesFincas.Models;
using GesFincas.Models.Dto;


namespace GesFincas.Repositories;

public interface IPisoRepository {
    Task<IEnumerable<Piso>> GetAll(); // Para ListarTodos()
    Task<Piso?> GetById(int id);      // Para ObtenerPorId()
    Task<bool> AddUserToPiso(UserPiso relacion); // Para AsignarVecinoAPiso()
    Task<IEnumerable<User>> GetUsersByPiso(int idPiso); // Para ObtenerVecinosDePiso()
    Task<IEnumerable<Piso>> GetPisosByUser(int idUser);
    Task<bool> CrearPiso(Piso piso); 
    Task<MiPisoDto?>GetDetallesPisoByUser(int userId);
    Task<bool> Delete(int id);

    
}