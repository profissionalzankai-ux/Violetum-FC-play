[ApiController]
[Route("api/payments")]
public class AsaasWebhookController : ControllerBase
{
    private readonly string _asaasToken = "SEU_TOKEN_DEFINIDO_NO_ASAAS"; // Configure no painel do Asaas

    [HttpPost("webhook")]
    public async Task<IActionResult> ReceivePayment([FromBody] AsaasPayload payload)
    {
        // 1. Validação Crítica: Verifica se a requisição veio realmente do Asaas
        if (!Request.Headers.TryGetValue("asaas-access-token", out var headerToken) || headerToken != _asaasToken)
        {
            return Unauthorized("Origem não autorizada.");
        }

        // 2. Processamento por Status
        if (payload.Event == "PAYMENT_RECEIVED" || payload.Event == "PAYMENT_CONFIRMED")
        {
            var userId = payload.Payment.ExternalReference; // ID do seu usuário
            var valorVLT = CalcularVLT(payload.Payment.Value);

            // TODO: Chamar serviço de banco de dados com Transaction ACID
            await _economyService.AddVltBalance(userId, valorVLT);
        }

        return Ok();
    }
}