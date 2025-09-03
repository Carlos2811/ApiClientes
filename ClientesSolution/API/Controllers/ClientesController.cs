using ClientesSolution.Aplication.Contracts;
using ClientesSolution.Aplication.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Clientes.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _service;

    public ClientesController(IClienteService service)
    {
        _service = service;
    }

    /// <summary>
    /// Obtiene los datos de un cliente por su número de identificación.
    /// </summary>
    /// <param name="identificacion">Identificación del cliente.</param>
    /// <returns>ClienteDto si existe; 404 si no existe.</returns>
    /// <response code="200">Cliente encontrado</response>
    /// <response code="404">Cliente no encontrado</response>
    [HttpGet("{identificacion}")]
    [ProducesResponseType(typeof(ClienteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPorIdentificacion([FromRoute] string identificacion, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(identificacion))
            return BadRequest("La identificación es obligatoria.");

        var dto = await _service.ObtenerPorIdentificacionAsync(identificacion, ct);
        return dto is not null ? Ok(dto) : NotFound();
    }
}