using GesFincas.Models;
using GesFincas.Repositories;

namespace GesFincas.Services;

public class AnuncioService : IAnuncioService {
    private readonly IAnuncioRepository _repo;
    public AnuncioService(IAnuncioRepository repo) => _repo = repo;

    public async Task<IEnumerable<Anuncio>> ObtenerTodos() => await _repo.GetAll();
    public async Task<IEnumerable<Anuncio>> ObtenerPorPiso(int idPiso) => await _repo.GetByPiso(idPiso);  // NUEVO
    public async Task<Anuncio?> ObtenerPorId(int id) => await _repo.GetById(id);
    public async Task<int> CrearAnuncio(Anuncio anuncio) => await _repo.Create(anuncio);
    public async Task<bool> EliminarAnuncio(int id) => await _repo.Delete(id);
}