using GesFincas.Models;

namespace GesFincas.Repositories;
public interface IDocumentacionRepository {
    Task<IEnumerable<Documentacion>> GetByPiso(int idPiso);
    Task<int> UploadDocumento(Documentacion doc);
}