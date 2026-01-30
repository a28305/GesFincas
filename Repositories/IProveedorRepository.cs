using GesFincas.Models;

namespace GesFincas.Repositories; // Asegúrate de que el namespace sea coherente

public interface IProveedorRepository {
    Task<IEnumerable<Proveedor>> GetByPiso(int idPiso);
    Task<int> AddProveedor(Proveedor proveedor); // Definido en la interfaz
    Task<bool> AsignarPiso(int idPiso, int idProveedor); 
}