

namespace TicTacToe.Domain.Entities
{
    public class Game : EntityWithGuid
    {
        public string Name { get; set; }
        public Guid CreatedByUserId { get; set; }
        public Guid CurrentTurnUserId { get; set; }
        public Guid? WinnerUserId { get; set; }
        public GameStatus Status { get; set; }

        public User CreatedByUser { get; set; } = null!;
        public User? CurrentTurnUser { get; set; }
        public User? WinnerUser { get; set; }
        public ICollection<GamePlayer> GamePlayers { get; set; } = new List<GamePlayer>();
        public ICollection<GameMove> GameMoves { get; set; } = new List<GameMove>();
    }

    public enum GameStatus
    {
        WaitingForPlayers = 0,
        InProgress = 1,
        Completed = 2
    }
}
