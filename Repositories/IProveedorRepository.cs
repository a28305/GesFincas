using GesFincas.Models;

namespace GesFincas.Repositories;

public interface IProveedorRepository {
    Task<IEnumerable<Proveedor>> GetAll();
    Task<int> Create(Proveedor proveedor);
    Task<IEnumerable<Proveedor>> GetByPiso(int idPiso);
    
    Task<bool> AsignarPiso(int idPiso, int idProveedor); 
}