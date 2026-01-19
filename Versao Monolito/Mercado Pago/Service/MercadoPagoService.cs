using Core.Common.Inputs;
using Core.Common.Outputs.MercadoPago;
using Core.Interfaces;

using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Core.Common.Service;

public class MercadoPagoService : IMercadoPagoService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<MercadoPagoService> _logger;

    public MercadoPagoService(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<MercadoPagoService> logger)
    {
        _httpClient = httpClientFactory.CreateClient("MercadoPago");
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<PedidoProcessadoResponse> ConsultarPagamentoValido(string idPagamento,CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync($"https://api.mercadopago.com/v1/payments/{idPagamento}", cancellationToken);

        if (response.IsSuccessStatusCode)
        {
            try
            {
                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

                var pagamentoResponse = JsonSerializer.Deserialize<PagamentoValidoResponse>(responseContent);

                _logger.LogInformation("Resposta da API Mercado Pago:\n{Resposta}", responseContent);
                var pedidoProcessado = new PedidoProcessadoResponse(Guid.Parse(pagamentoResponse?.external_reference), pagamentoResponse?.status.ToLower() == "approved",pagamentoResponse.date_approved);
                return pedidoProcessado;
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Erro ao consultar status do pagamento {Id}: {StatusCode} {Reason}", idPagamento, response.StatusCode, ex.Message);
                return new PedidoProcessadoResponse();
            }
        }
        else
        {
            _logger.LogWarning("Erro ao consultar status do pagamento {Id}: {StatusCode} {Reason}", idPagamento, response.StatusCode, response.ReasonPhrase);
            return new PedidoProcessadoResponse();
        }
    }

    public async Task<QrCodeResponse?> GerarQrCodeAsync(GerarQrCodeInput input)
    {
        var url = _configuration["MercadoPago:QrCodeUrl"];
        var token = _configuration["MercadoPago:AccessToken"];

        try
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var jsonContent = new StringContent(
                JsonSerializer.Serialize(input),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync(url, jsonContent);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Falha na requisição do QR Code. Status: {Status}, Motivo: {Reason}",
                    response.StatusCode, response.ReasonPhrase);
                return null;
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<QrCodeResponse>(responseContent);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao chamar a API do Mercado Pago.");
            return null;
        }
    }

}
