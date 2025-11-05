namespace Biblioteca.Application.Dtos.Socio
{
    public class SocioResponseDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime? FechaBaja { get; set; }
        public string TelefonoMovil { get; set; }
        public string? TelefonoFijo { get; set; }
    }
}
