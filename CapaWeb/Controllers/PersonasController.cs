using CapaApplication.DTOs;
using CapaApplication.Services;
using CapaWeb.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CapaWeb.Controllers;

[Authorize]
[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public class PersonasController(PersonaService personaService) : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> ListarPersonasPaginado([FromBody] DtoPersonaPaginadoRequest request)
    {
        request ??= new DtoPersonaPaginadoRequest();

        var rpt = await personaService.ListarPersonasPaginadoAsync(
            request.Omitir,
            request.TamanoPagina,
            request.Buscar);

        var lista = rpt.Data ?? [];
        int totalRegistros = lista.Count > 0 ? lista[0].TotalRegistros : 0;
        int totalFiltrados = lista.Count > 0 ? lista[0].TotalFiltrados : 0;

        // DataTables requiere draw, recordsTotal, recordsFiltered y data en minúsculas;
        // los objetos dentro de data conservan PascalCase por PropertyNamingPolicy = null.
        return Ok(new
        {
            draw = request.Draw,
            recordsTotal = totalRegistros,
            recordsFiltered = totalFiltrados,
            data = lista,
            rpt.Estado,
            rpt.Valor,
            rpt.Mensaje
        });
    }

    [HttpPost]
    public async Task<IActionResult> GuardarOrEditPersona([FromBody] DtoGuardarPersona objeto)
    {
        var rpt = await personaService.GuardarOrEditPersonaAsync(objeto);
        return Ok(rpt);
    }

    [HttpGet]
    public async Task<IActionResult> FiltroPersonas([FromQuery] string? busqueda)
    {
        var rpt = await personaService.FiltroPersonasAsync(busqueda);
        return Ok(rpt);
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerPersonaPorCi([FromQuery] string nroCi)
    {
        var rpt = await personaService.ObtenerPersonaPorCiAsync(nroCi);
        return Ok(rpt);
    }

    [HttpPost]
    public async Task<IActionResult> CambiarEstadoPersona([FromBody] DtoCambiarEstadoPersona request)
    {
        int idUsuario = User.GetIdUsuario();
        var rpt = await personaService.CambiarEstadoPersonaAsync(request, idUsuario);
        return Ok(rpt);
    }

    [HttpGet]
    public async Task<IActionResult> ListarAlertasPorPersona([FromQuery] int idPersona)
    {
        var rpt = await personaService.ListarAlertasPorPersonaAsync(idPersona);
        return Ok(rpt);
    }

}
