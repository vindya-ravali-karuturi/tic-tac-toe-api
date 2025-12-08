

namespace TicTacToe.Domain.Entities
{
    public class User : EntityWithGuid
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public bool IsLoggedIn { get; set; }

        public ICollection<Game> CreatedGames { get; set; } = new List<Game>(); // ← Add this
        public ICollection<GamePlayer> GamePlayers { get; set; } = new List<GamePlayer>();
        public ICollection<GameMove> Moves { get; set; } = new List<GameMove>();
    }
}
