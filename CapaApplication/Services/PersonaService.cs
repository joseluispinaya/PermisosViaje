using CapaApplication.DTOs;
using CapaApplication.Interfaces;
using CapaApplication.Responses;
using CapaDomain.Entities;
using System.Globalization;

namespace CapaApplication.Services;

public class PersonaService(IPersonaRepository personaRepository)
{
    public async Task<Respuesta<int>> GuardarOrEditPersonaAsync(DtoGuardarPersona persona)
    {
        if (persona is null)
            return Respuesta<int>.Fail("No se recibieron los datos de la persona.", "warning", 0);

        persona.NroCi = persona.NroCi?.Trim() ?? string.Empty;
        persona.Nombres = persona.Nombres?.Trim() ?? string.Empty;
        persona.Apellidos = persona.Apellidos?.Trim() ?? string.Empty;
        persona.Sexo = persona.Sexo?.Trim().ToUpperInvariant() ?? string.Empty;
        persona.Celular = string.IsNullOrWhiteSpace(persona.Celular) ? null : persona.Celular.Trim();
        persona.Direccion = string.IsNullOrWhiteSpace(persona.Direccion) ? null : persona.Direccion.Trim();

        if (string.IsNullOrWhiteSpace(persona.NroCi))
            return Respuesta<int>.Fail("El número de CI es obligatorio.", "warning", 0);

        if (string.IsNullOrWhiteSpace(persona.Nombres))
            return Respuesta<int>.Fail("El campo Nombres es obligatorio.", "warning", 0);

        if (string.IsNullOrWhiteSpace(persona.Apellidos))
            return Respuesta<int>.Fail("El campo Apellidos es obligatorio.", "warning", 0);

        if (persona.Sexo is not ("M" or "F"))
            return Respuesta<int>.Fail("Debe seleccionar un sexo válido (M o F).", "warning", 0);

        // Convertir FechaNacimientoStr (dd/MM/yyyy) si no viene FechaNacimiento
        if (!persona.FechaNacimiento.HasValue)
        {
            if (string.IsNullOrWhiteSpace(persona.FechaNacimientoStr) ||
                !DateTime.TryParseExact(
                    persona.FechaNacimientoStr.Trim(),
                    "dd/MM/yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var fechaConvertida))
            {
                return Respuesta<int>.Fail("La fecha de nacimiento no tiene un formato válido (dd/MM/yyyy).", "warning", 0);
            }

            persona.FechaNacimiento = fechaConvertida;
        }

        if (persona.FechaNacimiento.Value.Date > DateTime.Today)
            return Respuesta<int>.Fail("La fecha de nacimiento no puede ser mayor a hoy.", "warning", 0);

        return await personaRepository.GuardarOrEditPersonaAsync(persona);
    }

    public Task<Respuesta<List<DtoPersonaListadoPaginado>>> ListarPersonasPaginadoAsync(
        int omitir,
        int tamanoPagina,
        string? buscar)
    {
        int skip = omitir < 0 ? 0 : omitir;
        int pageSize = tamanoPagina <= 0 ? 10 : Math.Min(tamanoPagina, 100);
        return personaRepository.ListarPersonasPaginadoAsync(skip, pageSize, buscar);
    }

    public Task<Respuesta<List<DtoPersonaFiltro>>> FiltroPersonasAsync(string? busqueda)
    {
        return personaRepository.FiltroPersonasAsync(busqueda);
    }

    public async Task<Respuesta<Persona>> ObtenerPersonaPorCiAsync(string nroCi)
    {
        if (string.IsNullOrWhiteSpace(nroCi))
            return Respuesta<Persona>.Fail("Debe ingresar un número de CI.");

        return await personaRepository.ObtenerPersonaPorCiAsync(nroCi.Trim());
    }

    public async Task<Respuesta<bool>> CambiarEstadoPersonaAsync(DtoCambiarEstadoPersona request, int idUsuario)
    {
        if (request is null || request.IdPersona <= 0)
            return Respuesta<bool>.Fail("Identificador de persona no válido.", "warning", false);

        if (string.IsNullOrWhiteSpace(request.Detalle) || request.Detalle.Trim().Length < 5)
            return Respuesta<bool>.Fail("Debe ingresar un motivo o detalle válido (mínimo 5 caracteres).", "warning", false);

        return await personaRepository.CambiarEstadoPersonaAsync(
            request.IdPersona,
            idUsuario,
            request.Estado,
            request.Detalle.Trim());
    }

    public async Task<Respuesta<List<DtoAlertaPersona>>> ListarAlertasPorPersonaAsync(int idPersona)
    {
        if (idPersona <= 0)
            return Respuesta<List<DtoAlertaPersona>>.Fail("Identificador de persona no válido.", "warning", []);

        return await personaRepository.ListarAlertasPorPersonaAsync(idPersona);
    }

}
