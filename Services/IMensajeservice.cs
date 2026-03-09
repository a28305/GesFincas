using GesFincas.Models;

namespace GesFincas.Services;

public interface IMensajeService {
    Task<IEnumerable<Mensaje>> ObtenerPorPiso(int idPiso);
    Task<int> EnviarMensaje(Mensaje msg);
}