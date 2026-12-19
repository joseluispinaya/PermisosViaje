namespace CapaApplication.DTOs;

public class DtoGuardarPersona
{
    public int IdPersona { get; set; }
    public string NroCi { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Sexo { get; set; } = string.Empty;
    public string? FechaNacimientoStr { get; set; }
    public DateTime? FechaNacimiento { get; set; }
    public string? Celular { get; set; }
    public string? Direccion { get; set; }
}

public class DtoPersonaListadoPaginado
{
    public int IdPersona { get; set; }
    public string NroCi { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Sexo { get; set; } = string.Empty;
    public string FechaNacimientoStr { get; set; } = string.Empty;
    public DateTime? FechaNacimiento { get; set; }
    public string Celular { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public int TotalRegistros { get; set; }
    public int TotalFiltrados { get; set; }

    public string Edad
    {
        get
        {
            if (!FechaNacimiento.HasValue)
                return string.Empty;

            var hoy = DateTime.Today;
            var nacimiento = FechaNacimiento.Value.Date;
            int edad = hoy.Year - nacimiento.Year;

            if (nacimiento > hoy.AddYears(-edad))
                edad--;

            if (edad < 1)
                return "Menor de 1 año";

            return edad == 1 ? "1 año" : $"{edad} años";
        }
    }
}

public class DtoPersonaFiltro
{
    public int IdPersona { get; set; }
    public string NroCi { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Sexo { get; set; } = string.Empty;
    public DateTime? FechaNacimiento { get; set; }
    public string Celular { get; set; } = string.Empty;
    public bool Estado { get; set; }
    public string MotivoAlerta { get; set; } = string.Empty;

    public int EdadNumero
    {
        get
        {
            if (!FechaNacimiento.HasValue)
                return 0;

            var hoy = DateTime.Today;
            var nacimiento = FechaNacimiento.Value.Date;
            int edad = hoy.Year - nacimiento.Year;

            if (nacimiento > hoy.AddYears(-edad))
                edad--;

            return edad < 0 ? 0 : edad;
        }
    }

    public string Edad
    {
        get
        {
            if (!FechaNacimiento.HasValue)
                return string.Empty;

            if (EdadNumero < 1)
                return "Menor de 1 año";

            return EdadNumero == 1 ? "1 año" : $"{EdadNumero} años";
        }
    }
}

public class DtoAlertaPersona
{
    public int IdAlerta { get; set; }
    public int IdPersona { get; set; }
    public int IdUsuario { get; set; }
    public string Usuario { get; set; } = string.Empty;
    public bool EstadoAplicado { get; set; }
    public string Detalle { get; set; } = string.Empty;
    public DateTime FechaHora { get; set; }
    public string FechaHoraStr => FechaHora.ToString("dd/MM/yyyy HH:mm");
}

public class DtoPersonaPaginadoRequest
{
    public int Draw { get; set; }
    public int Omitir { get; set; }
    public int TamanoPagina { get; set; } = 10;
    public string? Buscar { get; set; }
}

public class DtoCambiarEstadoPersona
{
    public int IdPersona { get; set; }
    public bool Estado { get; set; }
    public string Detalle { get; set; } = string.Empty;
}
