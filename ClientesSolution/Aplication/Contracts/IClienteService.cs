using ClientesSolution.Aplication.DTOs;

namespace ClientesSolution.Aplication.Contracts
{
    public interface IClienteService
    {
        Task<ClienteDto?> ObtenerPorIdentificacionAsync(string identificacion, CancellationToken ct = default);
    }
}
