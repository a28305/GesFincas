using GesFincas.Models;

namespace GesFincas.Services;

public interface IProveedorService {
    Task<IEnumerable<Proveedor>> ListarProveedores(int idUser);
    Task<int> RegistrarProveedor(Proveedor proveedor);
    Task<bool> VincularAPiso(PisoProveedor relacion);
    Task<bool> ValorarProveedor(int idProveedor, int idUser, int puntuacion);
}