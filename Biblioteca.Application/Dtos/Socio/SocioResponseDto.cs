namespace Biblioteca.Application.Dtos.Socio
{
    public class SocioResponseDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public string FechaNacimiento { get; set; }
        public string FechaIngreso { get; set; }
        public string? FechaBaja { get; set; }
        public string TelefonoMovil { get; set; }
        public string? TelefonoFijo { get; set; }
    }
}
