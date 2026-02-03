using GesFincas.Models;

namespace GesFincas.Services;

public interface IProveedorService {
    Task<IEnumerable<Proveedor>> ListarProveedores();
    Task<int> RegistrarProveedor(Proveedor proveedor);
    Task<bool> VincularAPiso(PisoProveedor relacion);
}