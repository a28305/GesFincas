using GesFincas.Models;

namespace GesFincas.Services;

public interface IDocumentacionService {
    Task<IEnumerable<Documentacion>> ObtenerPorPiso(int idPiso);
    Task<int> CrearDocumento(Documentacion doc);
    Task<bool> EliminarDocumento(int id);
}