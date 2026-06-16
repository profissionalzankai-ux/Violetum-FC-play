public class SoccerHub : Hub
{
    private static GameState _state = new GameState(); // Simplificado: Ideal usar Redis ou BackgroundService

    public async Task SendInput(PlayerInput input)
    {
        var playerId = Context.ConnectionId;

        // 1. Validação de Física no Servidor (Anti-Cheat)
        // Se a distância entre a nova posição e a antiga for impossível no tempo do frame, bloqueia.
        if (IsMovementValid(playerId, input))
        {
            UpdatePlayerPosition(playerId, input);
            
            // 2. Broadcast da posição validada para todos (Reconciliação)
            await Clients.Others.SendAsync("UpdatePosition", playerId, _state.Players[playerId]);
        }
    }

    private bool IsMovementValid(string id, PlayerInput input)
    {
        // Exemplo: Limitar velocidade máxima de chute ou corrida
        float maxSpeed = 10.5f;
        return input.Force <= maxSpeed;
    }
}