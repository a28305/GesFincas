using GesFincas.Models;
using GesFincas.Repositories;

namespace GesFincas.Services;

public class ProveedorService : IProveedorService {
    private readonly IProveedorRepository _repo;
    
    public ProveedorService(IProveedorRepository repo) {
        _repo = repo;
    }

    public async Task<IEnumerable<Proveedor>> ListarProveedores() {
        return await _repo.GetAll();
    }

    public async Task<int> RegistrarProveedor(Proveedor proveedor) {
        return await _repo.Create(proveedor);
    }

    public async Task<bool> VincularAPiso(PisoProveedor relacion) {
        // Llamamos al método del repo usando los datos del objeto que viene del controlador
        return await _repo.AsignarPiso(relacion.Id_piso, relacion.Id_proveedor);
    }
}