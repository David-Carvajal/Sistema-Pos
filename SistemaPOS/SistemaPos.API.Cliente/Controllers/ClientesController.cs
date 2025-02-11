using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaPos.DTO;
using SistemaPos.Entidades;
using SistemaPos.Negocio;
using SistemaPos.Repositorios;
using System.Collections.Generic;

namespace SistemaPos.API.Clientes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly NegCliente negCliente;

        public ClientesController(IConfiguration configuracion)
        {
            this.negCliente = new NegCliente(configuracion);
        }


        /// <summary>
        /// Metodo para consultar una lista de clientes segun filtros de busqueda.
        /// </summary>
        /// <param name="NombreCliente"></param>
        /// <param name="NumeroIdentificacionfiltro"></param>
        /// <returns></returns>
        /// 
        [HttpGet]
        [Route("Consultar")]
        public ActionResult<List<ClienteDTO>> Consultar(string? NombreCliente, string? NumeroIdentificacionfiltro)
        {
            try
            {
                List<ClienteDTO> Resultado = negCliente.Consultar(NombreCliente, NumeroIdentificacionfiltro);

                if (Resultado == null)
                {
                    return BadRequest(Resultado);
                }
                else
                    return Ok(Resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ocurrio un error en servidor ::Error:{ex.Message}");
            }
        }

        /// <summary>
        /// Metodo para guardar o modificar un cliente
        /// </summary>
        /// <param name="cliente"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Insertar")]
        public ActionResult<string> Insertar([FromBody] ClienteDTO?cliente)
        {
            try
            {
                string Resultado = negCliente.Guardar(cliente);

                if (Resultado == null)
                {
                    return BadRequest(Resultado);
                }
                else
                    return Ok(Resultado);
            }
            catch (Exception ex)
            {

                return StatusCode(500, $"Ocurrio un error en servidor ::Error:{ex.Message}");

            }

        }

        /// <summary>
        /// Metodo para eliminar un cliente
        /// </summary>
        /// <param name="cliente"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("Eliminar")]
        public ActionResult Eliminar([FromBody]int IdCliente)
        {
            try
            {
                string Resultado = negCliente.Eliminar(IdCliente);

                if (Resultado == null)
                {
                    return BadRequest(Resultado);
                }
                else
                    return Ok(Resultado);

            }
            catch ( Exception ex)
            {
                return StatusCode(500, $"Ocurrio un error en servidor ::Error:{ex.Message}");
            }
        }


    }
}
