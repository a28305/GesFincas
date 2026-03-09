using GesFincas.Models;

namespace GesFincas.Repositories;

public interface IAnuncioRepository {
    Task<IEnumerable<Anuncio>> GetAll(); // Cambiado para coincidir con el Service
    Task<Anuncio?> GetById(int id);
    Task<int> Create(Anuncio anuncio);
    Task<bool> Delete(int id);
    Task<IEnumerable<Anuncio>> GetByPiso(int idPiso);
    
}