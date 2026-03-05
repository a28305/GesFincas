using GesFincas.Models;
using GesFincas.Repositories;

namespace GesFincas.Services;

public class DocumentacionService : IDocumentacionService {
    private readonly IDocumentacionRepository _repo;
    public DocumentacionService(IDocumentacionRepository repo) => _repo = repo;

    public async Task<IEnumerable<Documentacion>> ObtenerPorPiso(int idPiso) => await _repo.GetByPiso(idPiso);
    public async Task<int> CrearDocumento(Documentacion doc) => await _repo.Create(doc);
    public async Task<bool> EliminarDocumento(int id) => await _repo.Delete(id);
}