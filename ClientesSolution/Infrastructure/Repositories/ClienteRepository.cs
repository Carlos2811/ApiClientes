using ClientesSolution.Aplication.Contracts;
using ClientesSolution.Domain.Entities;
using ClientesSolution.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ClientesSolution.Infrastructure.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly ApplicationDbContext _ctx;

        public ClienteRepository(ApplicationDbContext ctx)
        {
            _ctx = ctx;
        }

        public async Task<Cliente?> ObtenerPorIdentificacionAsync(string identificacion, CancellationToken ct = default)
        {
            // Ejecutamos el SP y obtenemos los resultados en memoria
            var clientes = await _ctx.Clientes
                .FromSqlInterpolated($"EXEC dbo.spObtenerClientePorIdentificacion @Identificacion={identificacion}")
                .AsNoTracking()
                .ToListAsync(ct);

            // Retornamos el primero o null
            return clientes.FirstOrDefault();
        }
    }
}