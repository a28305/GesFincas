using GesFincas.Models;
using GesFincas.Repositories;

namespace GesFincas.Services;

public class MensajeService : IMensajeService {
    private readonly IMensajeRepository _repo;
    public MensajeService(IMensajeRepository repo) => _repo = repo;

    public async Task<IEnumerable<Mensaje>> ObtenerPorPiso(int idPiso) => await _repo.GetByPiso(idPiso);
    public async Task<int> EnviarMensaje(Mensaje msg) => await _repo.Create(msg);
}