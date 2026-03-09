using GesFincas.Models;

namespace GesFincas.Services;

public interface IAnuncioService {
    Task<IEnumerable<Anuncio>> ObtenerTodos();
    Task<Anuncio?> ObtenerPorId(int id);
    Task<int> CrearAnuncio(Anuncio anuncio);
    Task<bool> EliminarAnuncio(int id);
    Task<IEnumerable<Anuncio>> ObtenerPorPiso(int idPiso);
}