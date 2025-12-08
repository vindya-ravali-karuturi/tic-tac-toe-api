
namespace TicTacToe.Application.Exceptions
{
    public class OperationInValidException : Exception
    {
        public OperationInValidException()
        {
        }

        public OperationInValidException(string message)
            : base(message)
        {
        }
    }
}
