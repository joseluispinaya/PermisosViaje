using CapaApplication.DTOs;
using CapaApplication.Interfaces;
using CapaApplication.Responses;
using CapaDomain.Entities;
using CapaInfrastructure.DataBase;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Diagnostics;

namespace CapaInfrastructure.Repositories;

public class PersonaRepository(DbConnectionFactory connectionFactory) : IPersonaRepository
{
    public async Task<Respuesta<int>> GuardarOrEditPersonaAsync(DtoGuardarPersona persona)
    {
        try
        {
            await using var con = connectionFactory.CreateConnection();
            await using var cmd = new SqlCommand("usp_GuardarOrEditPersona", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@IdPersona", SqlDbType.Int).Value = persona.IdPersona;
            cmd.Parameters.Add("@NroCi", SqlDbType.NVarChar, 20).Value = persona.NroCi;
            cmd.Parameters.Add("@Nombres", SqlDbType.NVarChar, 100).Value = persona.Nombres;
            cmd.Parameters.Add("@Apellidos", SqlDbType.NVarChar, 100).Value = persona.Apellidos;
            cmd.Parameters.Add("@Sexo", SqlDbType.Char, 1).Value = persona.Sexo;
            cmd.Parameters.Add("@FechaNacimiento", SqlDbType.Date).Value =
                persona.FechaNacimiento.HasValue ? (object)persona.FechaNacimiento.Value : DBNull.Value;
            cmd.Parameters.Add("@Celular", SqlDbType.NVarChar, 20).Value =
                string.IsNullOrWhiteSpace(persona.Celular) ? (object)DBNull.Value : persona.Celular;
            cmd.Parameters.Add("@Direccion", SqlDbType.NVarChar, 200).Value =
                string.IsNullOrWhiteSpace(persona.Direccion) ? (object)DBNull.Value : persona.Direccion;

            var resultado = new SqlParameter("@Resultado", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(resultado);

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            return CrearRespuestaOperacion(Convert.ToInt32(resultado.Value));
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error en GuardarOrEditPersonaAsync: {ex.Message}");
            return Respuesta<int>.Fail("Ocurrió un error interno al guardar la persona.", "error", 0);
        }
    }

    public async Task<Respuesta<List<DtoPersonaListadoPaginado>>> ListarPersonasPaginadoAsync(
        int omitir,
        int tamanoPagina,
        string? buscar)
    {
        var lista = new List<DtoPersonaListadoPaginado>();

        try
        {
            await using var con = connectionFactory.CreateConnection();
            await using var cmd = new SqlCommand("usp_ListarPersonasPaginado", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@Omitir", SqlDbType.Int).Value = omitir;
            cmd.Parameters.Add("@TamanoPagina", SqlDbType.Int).Value = tamanoPagina;
            cmd.Parameters.Add("@Buscar", SqlDbType.NVarChar, 100).Value =
                string.IsNullOrWhiteSpace(buscar) ? (object)DBNull.Value : buscar.Trim();

            await con.OpenAsync();
            await using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new DtoPersonaListadoPaginado
                {
                    IdPersona = Convert.ToInt32(reader["IdPersona"]),
                    NroCi = reader["NroCi"]?.ToString() ?? string.Empty,
                    Nombres = reader["Nombres"]?.ToString() ?? string.Empty,
                    Apellidos = reader["Apellidos"]?.ToString() ?? string.Empty,
                    Sexo = reader["Sexo"]?.ToString() ?? string.Empty,
                    FechaNacimientoStr = reader["FechaNacimientoStr"]?.ToString() ?? string.Empty,
                    FechaNacimiento = reader["FechaNacimiento"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(reader["FechaNacimiento"]),
                    Celular = reader["Celular"]?.ToString() ?? string.Empty,
                    Direccion = reader["Direccion"]?.ToString() ?? string.Empty,
                    TotalRegistros = Convert.ToInt32(reader["TotalRegistros"]),
                    TotalFiltrados = Convert.ToInt32(reader["TotalFiltrados"])
                });
            }

            return Respuesta<List<DtoPersonaListadoPaginado>>.Ok(lista, "Personas listadas correctamente.");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error en ListarPersonasPaginadoAsync: {ex.Message}");
            return Respuesta<List<DtoPersonaListadoPaginado>>.Fail("No fue posible listar las personas.", "error", []);
        }
    }

    public async Task<Respuesta<List<DtoPersonaFiltro>>> FiltroPersonasAsync(string? busqueda)
    {
        var lista = new List<DtoPersonaFiltro>();

        try
        {
            await using var con = connectionFactory.CreateConnection();
            await using var cmd = new SqlCommand("usp_FiltroPersonas", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@Busqueda", SqlDbType.NVarChar, 100).Value =
                string.IsNullOrWhiteSpace(busqueda) ? string.Empty : busqueda.Trim();

            await con.OpenAsync();
            await using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new DtoPersonaFiltro
                {
                    IdPersona = Convert.ToInt32(reader["IdPersona"]),
                    NroCi = reader["NroCi"]?.ToString() ?? string.Empty,
                    Nombres = reader["Nombres"]?.ToString() ?? string.Empty,
                    Apellidos = reader["Apellidos"]?.ToString() ?? string.Empty,
                    Sexo = reader["Sexo"]?.ToString() ?? string.Empty,
                    FechaNacimiento = reader["FechaNacimiento"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(reader["FechaNacimiento"]),
                    Celular = reader["Celular"]?.ToString() ?? string.Empty,
                    Estado = Convert.ToBoolean(reader["Estado"]),
                    MotivoAlerta = reader["MotivoAlerta"]?.ToString() ?? string.Empty
                });
            }

            return Respuesta<List<DtoPersonaFiltro>>.Ok(lista, "Personas filtradas correctamente.");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error en FiltroPersonasAsync: {ex.Message}");
            return Respuesta<List<DtoPersonaFiltro>>.Fail("No fue posible filtrar personas.", "error", []);
        }
    }

    public async Task<Respuesta<Persona>> ObtenerPersonaPorCiAsync(string nroCi)
    {
        try
        {
            await using var con = connectionFactory.CreateConnection();
            await using var cmd = new SqlCommand("usp_ObtenerPersonaPorCi", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@NroCi", SqlDbType.NVarChar, 20).Value = nroCi;

            await con.OpenAsync();
            await using var reader = await cmd.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                return Respuesta<Persona>.Fail("No se encontró una persona con el CI proporcionado.");
            }

            var persona = new Persona
            {
                IdPersona = Convert.ToInt32(reader["IdPersona"]),
                NroCi = reader["NroCi"]?.ToString() ?? string.Empty,
                Nombres = reader["Nombres"]?.ToString() ?? string.Empty,
                Apellidos = reader["Apellidos"]?.ToString() ?? string.Empty,
                Sexo = reader["Sexo"]?.ToString() ?? string.Empty,
                FechaNacimiento = reader["FechaNacimiento"] == DBNull.Value
                    ? null
                    : Convert.ToDateTime(reader["FechaNacimiento"]),
                Celular = reader["Celular"]?.ToString(),
                Direccion = reader["Direccion"]?.ToString()
            };

            return Respuesta<Persona>.Ok(persona, "Persona encontrada correctamente.");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error en ObtenerPersonaPorCiAsync: {ex.Message}");
            return Respuesta<Persona>.Fail("Ocurrió un error interno al consultar la persona.", "error");
        }
    }

    public async Task<Respuesta<bool>> CambiarEstadoPersonaAsync(
        int idPersona,
        int idUsuario,
        bool estado,
        string detalle)
    {
        try
        {
            await using var con = connectionFactory.CreateConnection();
            await using var cmd = new SqlCommand("usp_CambiarEstadoPersona", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@IdPersona", SqlDbType.Int).Value = idPersona;
            cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
            cmd.Parameters.Add("@Estado", SqlDbType.Bit).Value = estado;
            cmd.Parameters.Add("@Detalle", SqlDbType.NVarChar, 500).Value = detalle;

            var paramResultado = new SqlParameter("@Resultado", SqlDbType.Bit)
            {
                Direction = ParameterDirection.Output
            };
            var paramMensaje = new SqlParameter("@Mensaje", SqlDbType.NVarChar, 250)
            {
                Direction = ParameterDirection.Output
            };

            cmd.Parameters.Add(paramResultado);
            cmd.Parameters.Add(paramMensaje);

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            bool resultado = paramResultado.Value != DBNull.Value && Convert.ToBoolean(paramResultado.Value);
            string mensaje = paramMensaje.Value != DBNull.Value ? paramMensaje.Value.ToString() ?? string.Empty : string.Empty;

            return new Respuesta<bool>
            {
                Estado = resultado,
                Data = resultado,
                Valor = resultado ? "success" : "warning",
                Mensaje = !string.IsNullOrWhiteSpace(mensaje)
                    ? mensaje
                    : (resultado ? "Estado actualizado correctamente." : "No se pudo completar la operación.")
            };
        }
        catch (Exception ex)
        {
            return Respuesta<bool>.Fail("Error en base de datos: " + ex.Message, "error", false);
        }
    }

    public async Task<Respuesta<List<DtoAlertaPersona>>> ListarAlertasPorPersonaAsync(int idPersona)
    {
        var lista = new List<DtoAlertaPersona>();

        try
        {
            await using var con = connectionFactory.CreateConnection();
            await using var cmd = new SqlCommand("usp_ListarAlertasPorPersona", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@IdPersona", SqlDbType.Int).Value = idPersona;

            await con.OpenAsync();
            await using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new DtoAlertaPersona
                {
                    IdAlerta = Convert.ToInt32(reader["IdAlerta"]),
                    IdPersona = Convert.ToInt32(reader["IdPersona"]),
                    IdUsuario = Convert.ToInt32(reader["IdUsuario"]),
                    Usuario = reader["Usuario"]?.ToString() ?? string.Empty,
                    EstadoAplicado = Convert.ToBoolean(reader["EstadoAplicado"]),
                    Detalle = reader["Detalle"]?.ToString() ?? string.Empty,
                    FechaHora = Convert.ToDateTime(reader["FechaHora"])
                });
            }

            return Respuesta<List<DtoAlertaPersona>>.Ok(lista, "Historial de alertas obtenido correctamente.");
        }
        catch (Exception ex)
        {
            return Respuesta<List<DtoAlertaPersona>>.Fail("Error en base de datos: " + ex.Message, "error", []);
        }
    }

    private static Respuesta<int> CrearRespuestaOperacion(int resultado) => resultado switch
    {
        1 => Respuesta<int>.Fail("Ya existe una persona con el mismo número de CI.", "warning", resultado),
        2 => Respuesta<int>.Ok(resultado, "Persona registrada correctamente."),
        3 => Respuesta<int>.Ok(resultado, "Persona actualizada correctamente."),
        _ => Respuesta<int>.Fail("No fue posible guardar la persona.", "error", resultado)
    };
}
