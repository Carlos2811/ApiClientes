namespace ClientesSolution.Aplication.DTOs
{
    public class ClienteDto
    {
        public string Identificacion { get; set; } = default!;
        public string NombreCompleto { get; set; } = default!;
        public string? Email { get; set; }
        public string? Telefono { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
