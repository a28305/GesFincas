using GesFincas.Models;
using GesFincas.Repositories;

namespace GesFincas.Services;

public class DocumentacionService : IDocumentacionService {
    private readonly IDocumentacionRepository _repo;
    public DocumentacionService(IDocumentacionRepository repo) => _repo = repo;

    public async Task<IEnumerable<Documentacion>> ObtenerDocumentosPiso(int idPiso) => await _repo.GetByPiso(idPiso);
    public async Task<int> SubirArchivo(Documentacion doc) => await _repo.UploadDocumento(doc);
}