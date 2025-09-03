using ClientesSolution.Aplication.Contracts;
using ClientesSolution.Aplication.DTOs;
using ClientesSolution.Domain.Entities;

namespace ClientesSolution.Aplication.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _repo;

        public ClienteService(IClienteRepository repo)
        {
            _repo = repo;
        }

        public async Task<ClienteDto?> ObtenerPorIdentificacionAsync(string identificacion, CancellationToken ct = default)
        {
            Cliente? cli = await _repo.ObtenerPorIdentificacionAsync(identificacion, ct);
            if (cli is null) return null;

            return new ClienteDto
            {
                Identificacion = cli.Identificacion,
                NombreCompleto = $"{cli.Nombres} {cli.Apellidos}".Trim(),
                Email = cli.Email,
                Telefono = cli.Telefono,
                FechaRegistro = cli.FechaRegistro
            };
        }
    }
}
