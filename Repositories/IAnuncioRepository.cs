using GesFincas.Models;

namespace GesFincas.Repositories;

public interface IAnuncioRepository {
    Task<IEnumerable<Anuncio>> GetUltimosAnuncios();
    Task<Anuncio?> GetById(int id);
}