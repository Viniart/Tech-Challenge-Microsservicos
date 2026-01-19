using Core.Common.Inputs;

using Infrastructure.Persistence.DataSouce;
using Infrastructure.Persistence.DbContexts;

using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers {
    /// <summary>
    /// Controlador de gerenciamento de produtos.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutoController(ChallengeDbContext _context) : ControllerBase {
        /// <summary>
        /// Cadastra um novo produto.
        /// </summary>
        /// <param name="input">Dados do produto</param>
        /// <returns>Produto criado</returns>
        /// <response code="201">Produto cadastrado com sucesso</response>
        /// <response code="400">Dados inválidos</response>
        [HttpPost]
        [ProducesResponseType(typeof(object), 201)]
        [ProducesResponseType(typeof(string), 400)]
        public async Task<IActionResult> Cadastrar([FromBody] CadastrarProdutoInput input) {
            try
            {
                var dataSource = new DataSouce(_context);
                var c = new Core.Controllers.ProdutoController(dataSource);
                var produto = c.cadastrarProduto(input.Nome, input.Descricao, input.Preco, input.Categoria, input.ImagemUrl);
                return CreatedAtAction(nameof(ObterPorId), new { id = produto.Dados.Id }, produto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }         
        }

        /// <summary>
        /// Atualiza os dados de um produto.
        /// </summary>
        /// <param name="input">Dados atualizados</param>
        /// <returns>Produto atualizado</returns>
        /// <response code="200">Produto atualizado com sucesso</response>
        /// <response code="400">Dados inválidos</response>
        [HttpPut]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(typeof(string), 400)]
        public async Task<IActionResult> Editar([FromBody] AtualizarProdutoInput input) {
            if (input == null || input.Id == Guid.Empty)
            {
                return BadRequest("Dados inválidos.");
            }

            try
            {
                var dataSource = new DataSouce(_context);
                var c = new Core.Controllers.ProdutoController(dataSource);
                var produto = c.editarProduto(input.Id, input.Nome, input.Descricao, input.Preco, input.Categoria, input.ImagemUrl);
                return Ok(produto);
            }
            catch (Exception ex)
            {
               return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Exclui um produto pelo ID.
        /// </summary>
        /// <param name="id">ID do produto</param>
        /// <returns>Status da exclusão</returns>
        /// <response code="200">Produto excluído com sucesso</response>
        /// <response code="400">Erro ao excluir produto</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(typeof(string), 400)]
        public async Task<IActionResult> Excluir(Guid id) {
            try
            {
                var dataSource = new DataSouce(_context);
                var c = new Core.Controllers.ProdutoController(dataSource);
                var produto = c.excluirProduto(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }         
        }

        /// <summary>
        /// Obtém um produto pelo ID.
        /// </summary>
        /// <param name="id">ID do produto</param>
        /// <returns>Produto</returns>
        /// <response code="200">Produto encontrado</response>
        /// <response code="404">Produto não encontrado</response>
        /// <response code="400">Erro ao buscar produto</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(typeof(string), 404)]
        [ProducesResponseType(typeof(string), 400)]
        public async Task<IActionResult> ObterPorId(Guid id) {
            try
            {
                var dataSource = new DataSouce(_context);
                var c = new Core.Controllers.ProdutoController(dataSource);
                var produto = c.buscarPorId(id);
                if (produto.Dados == null)
                {
                    return NotFound(produto.Mensagem);
                }
                return Ok(produto);
            }
            catch (Exception)
            {
                return BadRequest("Erro ao buscar produto.");
            }
        }

        /// <summary>
        /// Lista todos os produtos cadastrados.
        /// </summary>
        /// <returns>Lista de produtos</returns>
        /// <response code="200">Lista de produtos retornada com sucesso</response>
        /// <response code="400">Erro ao buscar produtos</response>
        [HttpGet]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(typeof(string), 400)]
        public async Task<IActionResult> ObterTodos() {
            try
            {
                var dataSource = new DataSouce(_context);
                var c = new Core.Controllers.ProdutoController(dataSource);
                var produtos = c.buscarTodos();
                return Ok(produtos);
            }
            catch (Exception)
            {
                return BadRequest("Erro ao buscar produtos.");
            }
        }

        /// <summary>
        /// Lista os produtos de uma determinada categoria.
        /// </summary>
        /// <param name="categoriaId">ID da categoria</param>
        /// <returns>Lista de produtos</returns>
        /// <response code="200">Lista de produtos da categoria retornada com sucesso</response>
        /// <response code="400">Erro ao buscar produtos por categoria</response>
        [HttpGet("categoria/{categoriaId}")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(typeof(string), 400)]
        public async Task<IActionResult> ObterPorCategoria(int categoriaId) {
            try
            {
                var dataSource = new DataSouce(_context);
                var c = new Core.Controllers.ProdutoController(dataSource);
                var produtos = c.buscarPorCategoria(categoriaId);
                return Ok(produtos);
            }
            catch (Exception)
            {
                return BadRequest("Erro ao buscar produtos por categoria.");
            }
        }
    }
}
