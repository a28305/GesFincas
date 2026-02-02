using GesFincas.Models;
using GesFincas.Repositories;

namespace GesFincas.Services;

public class PagoService : IPagoService {
    private readonly IPagoRepository _repo;
    public PagoService(IPagoRepository repo) => _repo = repo;

    public async Task<IEnumerable<Pago>> ObtenerPagosUsuario(int userId) => await _repo.GetByUser(userId);
    public async Task<bool> PagarCuota(int idPago) => await _repo.MarcarComoPagado(idPago);
}