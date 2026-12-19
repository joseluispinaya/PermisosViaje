namespace CapaDomain.Entities;

public class Persona
{
    public int IdPersona { get; set; }
    public string NroCi { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Sexo { get; set; } = string.Empty;
    public DateTime? FechaNacimiento { get; set; }
    public string? Celular { get; set; }
    public string? Direccion { get; set; }
}