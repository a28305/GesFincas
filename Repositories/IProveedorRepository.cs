using GesFincas.Models;

namespace GesFincas.Repositories;

public interface IProveedorRepository {
    Task<IEnumerable<Proveedor>> GetAll(int idUser);
    Task<int> Create(Proveedor proveedor);
    Task<IEnumerable<Proveedor>> GetByPiso(int idPiso);
    Task<bool> AsignarPiso(int idPiso, int idProveedor);

    // Valoraciones
    Task<bool> ValorarProveedor(int idProveedor, int idUser, int puntuacion);
    Task ActualizarCalificacionPromedio(int idProveedor);
}