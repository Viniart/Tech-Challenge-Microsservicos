using Core.Common.Enums;
using Core.Common.Inputs;
using Core.Common.Outputs.MercadoPago;
using Core.DTOs;

using Infrastructure.Persistence.DataSouce;
using Infrastructure.Persistence.DbContexts;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

/// <summary>
/// Controlador responsável pelo gerenciamento de cobranças.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class CobrancaController(ChallengeDbContext _context, IConfiguration _configuration) : ControllerBase
{
    /// <summary>
    /// Gera uma cobrança para um pedido e retorna o QR Code de pagamento.
    /// </summary>
    /// <param name="pedidoId">Identificador do pedido.</param>
    /// <returns>Dados da cobrança criada.</returns>
    /// <response code="200">Cobrança criada com sucesso.</response>
    /// <response code="404">Pedido não encontrado.</response>
    /// <response code="502">Erro ao gerar QR Code.</response>
    /// <response code="400">Requisição inválida.</response>
    [HttpPost]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(string), 404)]
    [ProducesResponseType(typeof(string), 502)]
    [ProducesResponseType(typeof(string), 400)]
    public async Task<IActionResult> Cadastrar(Guid pedidoId)
    {
        try
        {
            var dataSource = new DataSouce(_context);
            var cobrancaController = new Core.Controllers.CobrancaController(dataSource);
            var pedidoController = new Core.Controllers.PedidoController(dataSource);

            var pedido = pedidoController.BuscarPorId(pedidoId);
            if (pedido.Dados == null)
                return NotFound("Pedido não encontrado.");

            var input = new GerarQrCodeInput
            {
                external_reference = pedido.Dados.Id.ToString(),
                title = "Pedido " + pedido.Dados.Id,
                description = "Descrição do pedido",
                notification_url = "https://eog5j6s0ye32dqp.m.pipedream.net",
                total_amount = pedido.Dados.TotalPedido,
                items = pedido.Dados.ItensPedido.Select(item => new GerarQrCodeInput.Item
                {
                    sku_number = item.ProdutoId.ToString(),
                    category = "",
                    title = item.ProdutoNome,
                    description = "",
                    unit_price = item.PrecoUnitario,
                    quantity = item.Quantidade,
                    unit_measure = "unidade",
                    total_amount = item.SubTotal
                }).ToArray()
            };

            string mercadoPagoUrl = _configuration["ServiceEndpoints:MercadoPagoApi"];
            var httpClient = new HttpClient();
            var response = await httpClient.PostAsJsonAsync($"{mercadoPagoUrl}/api/Pagamento/gerar-qrcode\r\n", input);

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode(502, "Erro ao gerar QR Code.");
            }

            var qrCodeResponse = await response.Content.ReadFromJsonAsync<QrCodeResponse>();
            string qrCode = qrCodeResponse?.qr_data ?? "";

            var retorno = cobrancaController.Cadastrar(pedidoId, qrCode);

            return Ok(retorno);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    /// <summary>
    /// Atualiza o status de uma cobrança.
    /// </summary>
    /// <param name="cobrancaId">Identificador da cobrança.</param>
    /// <param name="status">Novo status do pagamento.</param>
    /// <returns>Cobrança atualizada.</returns>
    /// <response code="200">Status atualizado com sucesso.</response>
    /// <response code="400">Requisição inválida.</response>
    /// <response code="404">Cobrança não encontrada.</response>
    [HttpPut("{cobrancaId}")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(string), 400)]
    [ProducesResponseType(typeof(string), 404)]
    public IActionResult AtualizarStatus(Guid cobrancaId, [FromBody] EStatusPagamento status)
    {
        try
        {
            var dataSource = new DataSouce(_context);
            var c = new Core.Controllers.CobrancaController(dataSource);
            var retorno = c.AtualizarStatus(cobrancaId, status);

            if (retorno.Dados == null)
                return NotFound("Cobrança não encontrada.");

            return Ok(retorno);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    /// <summary>
    /// Obtém uma cobrança pelo seu identificador.
    /// </summary>
    /// <param name="cobrancaId">Identificador da cobrança.</param>
    /// <returns>Dados da cobrança.</returns>
    /// <response code="200">Cobrança encontrada.</response>
    /// <response code="404">Cobrança não encontrada.</response>
    /// <response code="400">Requisição inválida.</response>
    [HttpGet("{cobrancaId}")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(string), 404)]
    [ProducesResponseType(typeof(string), 400)]
    public IActionResult ObterPorId(Guid cobrancaId)
    {
        try
        {
            var dataSource = new DataSouce(_context);
            var c = new Core.Controllers.CobrancaController(dataSource);
            var retorno = c.ObterPorId(cobrancaId);
            return retorno.Dados is not null ? Ok(retorno) : NotFound("Cobrança não encontrada.");
        }
        catch (Exception e)
        {
            return BadRequest("Erro ao buscar cobrança.");
        }
    }

    /// <summary>
    /// Obtém uma cobrança pelo identificador do pedido.
    /// </summary>
    /// <param name="pedidoId">Identificador do pedido.</param>
    /// <returns>Dados da cobrança.</returns>
    /// <response code="200">Cobrança encontrada.</response>
    /// <response code="404">Cobrança não encontrada.</response>
    /// <response code="400">Requisição inválida.</response>
    [HttpGet("pedido/{pedidoId}")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(string), 404)]
    [ProducesResponseType(typeof(string), 400)]
    public IActionResult ObterPorPedidoId(Guid pedidoId)
    {
        try
        {
            var dataSource = new DataSouce(_context);
            var c = new Core.Controllers.CobrancaController(dataSource);
            var retorno = c.ObterPorPedidoId(pedidoId);
            return retorno.Dados is not null ? Ok(retorno) : NotFound("Cobrança não encontrada.");
        }
        catch (Exception e)
        {
            return BadRequest("Erro ao buscar cobrança.");
        }
    }
}
