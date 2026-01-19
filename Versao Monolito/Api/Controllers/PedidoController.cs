using Core.Common.Enums;
using Core.Common.Inputs;
using Core.Controllers;
using Infrastructure.Persistence.DataSouce;
using Infrastructure.Persistence.DbContexts;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    /// <summary>
    /// Controlador de gerenciamento de pedidos.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class PedidoController(ChallengeDbContext _context) : ControllerBase
    {
        /// <summary>
        /// Cria um novo pedido.
        /// </summary>
        /// <param name="input">Dados para cadastro do pedido.</param>
        /// <returns>Pedido criado.</returns>
        /// <response code="201">Pedido criado com sucesso.</response>
        /// <response code="400">Dados inválidos.</response>
        [HttpPost]
        [ProducesResponseType(typeof(object), 201)]
        [ProducesResponseType(typeof(string), 400)]
        public IActionResult CriarPedido([FromBody] CadastrarPedidoInput input)
        {
            try
            {
                var c = new Core.Controllers.PedidoController(new DataSouce(_context));
                var output = c.Cadastrar(input);
                return CreatedAtAction(nameof(ObterPedido), new { id = output.Dados.Id }, output);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Obtém um pedido pelo identificador.
        /// </summary>
        /// <param name="id">Identificador do pedido.</param>
        /// <returns>Dados do pedido.</returns>
        /// <response code="200">Pedido encontrado.</response>
        /// <response code="404">Pedido não encontrado.</response>
        /// <response code="400">Erro ao buscar o pedido.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(typeof(string), 404)]
        [ProducesResponseType(typeof(string), 400)]
        public IActionResult ObterPedido(Guid id)
        {
            try
            {
                var c = new Core.Controllers.PedidoController(new DataSouce(_context));
                var pedido = c.BuscarPorId(id);
                if (pedido.Dados == null)
                {
                    return NotFound(pedido.Mensagem);
                }
                return Ok(pedido);
            }
            catch (Exception)
            {
                return BadRequest("Erro ao buscar o pedido.");
            }
        }

        /// <summary>
        /// Lista todos os pedidos.
        /// </summary>
        /// <returns>Lista de pedidos.</returns>
        /// <response code="200">Lista retornada com sucesso.</response>
        /// <response code="400">Erro ao listar os pedidos.</response>
        [HttpGet]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(typeof(string), 400)]
        public IActionResult ListarPedidos()
        {
            try
            {
                var c = new Core.Controllers.PedidoController(new DataSouce(_context));
                var pedidos = c.BuscarTodos();
                return Ok(pedidos);
            }
            catch (Exception)
            {
                return BadRequest("Erro ao listar os pedidos.");
            }
        }

        /// <summary>
        /// Atualiza o status de um pedido.
        /// </summary>
        /// <param name="id">Identificador do pedido.</param>
        /// <param name="statusPedido">Novo status do pedido.</param>
        /// <returns>Pedido atualizado.</returns>
        /// <response code="200">Status atualizado com sucesso.</response>
        /// <response code="404">Pedido não encontrado.</response>
        /// <response code="400">Requisição inválida.</response>
        [HttpPut]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(typeof(string), 404)]
        [ProducesResponseType(typeof(string), 400)]
        public IActionResult AtualizarStatusPedido(Guid id, EStatusPedido statusPedido)
        {
            try
            {
                var c = new Core.Controllers.PedidoController(new DataSouce(_context));
                var pedidoAtualizado = c.AtualizarStatus(id, statusPedido);
                if (pedidoAtualizado.Dados == null)
                {
                    return NotFound(pedidoAtualizado.Mensagem);
                }
                return Ok(pedidoAtualizado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Inicia o preparo de um pedido.
        /// </summary>
        /// <param name="pedidoId">Identificador do pedido.</param>
        /// <returns>Pedido atualizado.</returns>
        /// <response code="200">Preparo iniciado.</response>
        /// <response code="404">Pedido não encontrado.</response>
        /// <response code="400">Requisição inválida.</response>
        [HttpPost]
        [Route("iniciar-preparo/{pedidoId:guid}")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(typeof(string), 404)]
        [ProducesResponseType(typeof(string), 400)]
        public IActionResult IniciarPreparoPedido(Guid pedidoId)
        {
            try
            {
                var c = new Core.Controllers.PedidoController(new DataSouce(_context));
                var pedidoAtualizado = c.IniciarPreparoPedido(pedidoId);
                if (pedidoAtualizado.Dados == null)
                {
                    return NotFound(pedidoAtualizado.Mensagem);
                }
                return Ok(pedidoAtualizado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Finaliza o preparo de um pedido.
        /// </summary>
        /// <param name="pedidoId">Identificador do pedido.</param>
        /// <returns>Pedido atualizado.</returns>
        /// <response code="200">Preparo finalizado.</response>
        /// <response code="404">Pedido não encontrado.</response>
        /// <response code="400">Requisição inválida.</response>
        [HttpPost]
        [Route("finalizar-preparo/{pedidoId:guid}")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(typeof(string), 404)]
        [ProducesResponseType(typeof(string), 400)]
        public IActionResult FinalizarPreparoPedido(Guid pedidoId)
        {
            try
            {
                var c = new Core.Controllers.PedidoController(new DataSouce(_context));
                var pedidoAtualizado = c.FinalizarPreparoPedido(pedidoId);
                if (pedidoAtualizado.Dados == null)
                {
                    return NotFound(pedidoAtualizado.Mensagem);
                }
                return Ok(pedidoAtualizado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Entrega um pedido.
        /// </summary>
        /// <param name="pedidoId">Identificador do pedido.</param>
        /// <returns>Pedido atualizado.</returns>
        /// <response code="200">Pedido entregue.</response>
        /// <response code="404">Pedido não encontrado.</response>
        /// <response code="400">Requisição inválida.</response>
        [HttpPost]
        [Route("entregar-pedido/{pedidoId:guid}")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(typeof(string), 404)]
        [ProducesResponseType(typeof(string), 400)]
        public IActionResult EntregarPedido(Guid pedidoId)
        {
            try
            {
                var c = new Core.Controllers.PedidoController(new DataSouce(_context));
                var pedidoAtualizado = c.EntregarPedido(pedidoId);
                if (pedidoAtualizado.Dados == null)
                {
                    return NotFound(pedidoAtualizado.Mensagem);
                }
                return Ok(pedidoAtualizado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
