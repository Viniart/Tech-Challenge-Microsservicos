using Core.Common.Inputs;
using Core.Interfaces;

using Microsoft.AspNetCore.Mvc;

namespace Mercado_Pago.Controllers;

/// <summary>
/// Controller responsável pelas operações de pagamento via Mercado Pago.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class PagamentoController : ControllerBase
{
    private readonly IMercadoPagoService _mercadoPagoService;

    /// <summary>
    /// Construtor do controller de pagamento.
    /// </summary>
    /// <param name="mercadoPagoService">Serviço que encapsula as chamadas ao Mercado Pago.</param>
    public PagamentoController(IMercadoPagoService mercadoPagoService)
    {
        _mercadoPagoService = mercadoPagoService;
    }

    /// <summary>
    /// Gera um QR Code para cobrança utilizando o Mercado Pago.
    /// </summary>
    /// <param name="input">
    /// Objeto com os dados da cobrança, como valor total, descrição e itens.
    /// Exemplo:
    /// {
    ///   "external_reference": "pedido_123",
    ///   "title": "Pedido Hamburgueria",
    ///   "description": "Pedido feito via totem",
    ///   "notification_url": "https://meusite.com/webhook",
    ///   "total_amount": 50.00,
    ///   "items": [
    ///     {
    ///       "sku_number": "SKU123",
    ///       "category": "lanche",
    ///       "title": "X-Burguer",
    ///       "description": "Hamburguer com queijo",
    ///       "unit_price": 25.00,
    ///       "quantity": 2,
    ///       "unit_measure": "unidade",
    ///       "total_amount": 50.00
    ///     }
    ///   ]
    /// }
    /// </param>
    /// <returns>QR Code gerado para a cobrança.</returns>
    /// <response code="200">QR Code gerado com sucesso</response>
    /// <response code="400">Dados de entrada inválidos</response>
    /// <response code="502">Erro ao comunicar com o serviço do Mercado Pago</response>
    [HttpPost("gerar-qrcode")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(string), 400)]
    [ProducesResponseType(typeof(string), 502)]
    public async Task<IActionResult> GerarQrCodeCobranca([FromBody] GerarQrCodeInput input)
    {
        if (input == null)
            return BadRequest("Dados inválidos.");

        var resultado = await _mercadoPagoService.GerarQrCodeAsync(input);

        if (resultado == null)
            return StatusCode(502, "Erro ao gerar QR Code com o Mercado Pago.");

        return Ok(resultado);
    }
}
