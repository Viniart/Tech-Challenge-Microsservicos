using Core.Common.Inputs;
using Core.Controllers;

using Infrastructure.Persistence.DataSouce;
using Infrastructure.Persistence.DbContexts;

using Microsoft.AspNetCore.Mvc;

using System.ComponentModel;
using System.Security.Cryptography;

namespace Api.Controllers {
    /// <summary>
    /// Controlador de gerenciamento de clientes.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController(ChallengeDbContext _context) : ControllerBase {

        /// <summary>
        /// Cadastra um novo cliente.
        /// </summary>
        /// <param name="input">Dados do cliente</param>
        /// <returns>Cliente cadastrado com sucesso</returns>
        /// <response code="201">Cliente cadastrado com sucesso</response>
        /// <response code="400">Erro ao cadastrar cliente</response>
        [HttpPost]
        [ProducesResponseType(typeof(object), 201)]
        [ProducesResponseType(typeof(string), 400)]
        public async Task<IActionResult> Cadastrar([FromBody] CadastrarClienteInput input) {
            try
            {
                var dataSource = new DataSouce(_context);
                var c = new Core.Controllers.ClienteController(dataSource);
                var retorno = c.Cadastrar(input.Nome, input.Email, input.Cpf);

                return CreatedAtAction(nameof(BuscarPorCpf), new { cpf = retorno.Dados.Cpf }, retorno);
            }
            catch (Exception e)
            {
                return BadRequest("Erro ao cadastrar cliente.");
            }
        }

        /// <summary>
        /// Obtém os dados de um cliente pelo CPF.
        /// </summary>
        /// <param name="cpf">CPF do cliente</param>
        /// <returns>Dados do cliente</returns>
        /// <response code="200">Cliente encontrado</response>
        /// <response code="404">Cliente não encontrado</response>
        /// <response code="400">Erro ao buscar cliente</response>
        [HttpGet("{cpf}")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(typeof(string), 400)]
        public async Task<IActionResult> BuscarPorCpf([DefaultValue("12502755042")] string cpf) {

            try
            {
                var dataSource = new DataSouce(_context);
                var c = new Core.Controllers.ClienteController(dataSource);
                var retorno = c.BuscarPorCpf(cpf);

                return retorno is not null ? Ok(retorno) : NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest("Erro ao buscar cliente.");
            }         
        }
    }
}
