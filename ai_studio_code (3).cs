public class GameLoopService : BackgroundService
{
    private readonly IHubContext<SoccerHub> _hubContext;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            // Cálculos de colisão da bola (Física do Servidor)
            _physicsEngine.Update(1000 / 30); // 30 FPS

            // Envia o estado global da bola para todos os jogadores
            await _hubContext.Clients.All.SendAsync("SyncBall", _physicsEngine.BallPosition);

            await Task.Delay(33, stoppingToken); // ~30 Ticks
        }
    }
}