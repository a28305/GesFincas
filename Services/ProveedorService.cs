using GesFincas.Models;
using GesFincas.Repositories;

namespace GesFincas.Services;

public class ProveedorService : IProveedorService {
    private readonly IProveedorRepository _repo;

    public ProveedorService(IProveedorRepository repo) => _repo = repo;

    public async Task<IEnumerable<Proveedor>> ListarProveedores(int idUser) =>
        await _repo.GetAll(idUser);

    public async Task<int> RegistrarProveedor(Proveedor proveedor) =>
        await _repo.Create(proveedor);

    public async Task<bool> VincularAPiso(PisoProveedor relacion) =>
        await _repo.AsignarPiso(relacion.Id_piso, relacion.Id_proveedor);

    public async Task<bool> ValorarProveedor(int idProveedor, int idUser, int puntuacion) {
        if (puntuacion < 1 || puntuacion > 5)
            throw new ArgumentException("La puntuación debe estar entre 1 y 5");
        await _repo.ValorarProveedor(idProveedor, idUser, puntuacion);
        await _repo.ActualizarCalificacionPromedio(idProveedor);
        return true;
    }
}