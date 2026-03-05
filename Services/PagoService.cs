using GesFincas.Models;
using GesFincas.Repositories;

namespace GesFincas.Services;

public class PagoService : IPagoService {
    private readonly IPagoRepository _repo;
    public PagoService(IPagoRepository repo) => _repo = repo;

    public async Task<IEnumerable<Pago>> ObtenerPorUsuario(int userId) => await _repo.GetByUsuario(userId);
    public async Task<IEnumerable<object>> ObtenerPorPiso(int idPiso) => await _repo.GetByPiso(idPiso);
    public async Task<int> CrearPago(Pago pago) => await _repo.Create(pago);
    public async Task<bool> MarcarPagado(int idPago) => await _repo.MarcarPagado(idPago);
    public async Task<bool> EliminarPago(int idPago) => await _repo.Delete(idPago);
}