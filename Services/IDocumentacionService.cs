using GesFincas.Models;

namespace GesFincas.Services;

public interface IDocumentacionService {
    Task<IEnumerable<Documentacion>> ObtenerDocumentosPiso(int idPiso);
    Task<int> SubirArchivo(Documentacion doc);
}