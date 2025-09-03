using ClientesSolution.Domain.Entities;

namespace ClientesSolution.Aplication.Contracts
{
    public interface IClienteRepository
    {
        Task<Cliente?> ObtenerPorIdentificacionAsync(string identificacion, CancellationToken ct = default);
    }
}
