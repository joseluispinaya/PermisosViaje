using CapaApplication.DTOs;
using CapaApplication.Responses;
using CapaDomain.Entities;

namespace CapaApplication.Interfaces;

public interface IPersonaRepository
{
    Task<Respuesta<int>> GuardarOrEditPersonaAsync(DtoGuardarPersona persona);
    Task<Respuesta<List<DtoPersonaListadoPaginado>>> ListarPersonasPaginadoAsync(int omitir, int tamanoPagina, string? buscar);
    Task<Respuesta<List<DtoPersonaFiltro>>> FiltroPersonasAsync(string? busqueda);
    Task<Respuesta<Persona>> ObtenerPersonaPorCiAsync(string nroCi);
    Task<Respuesta<bool>> CambiarEstadoPersonaAsync(int idPersona, int idUsuario, bool estado, string detalle);
    Task<Respuesta<List<DtoAlertaPersona>>> ListarAlertasPorPersonaAsync(int idPersona);
}
