

namespace TicTacToe.Domain.Entities
{
    public class User : EntityWithGuid
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
