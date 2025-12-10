using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TicTacToe.Application.Context;
using TicTacToe.Application.Exceptions;
using TicTacToe.Application.Interfaces;
using TicTacToe.Application.User.Contracts;

namespace TicTacToe.Application.User.Commands
{
    public record LoginUserCommand(LoginUserDto User) : IRequest<LoginResponseDto>;
    
    public class LoginUserCommandHandler(IEntityContext entityContext, ITokenGeneratorService tokenGeneratorService, IConfiguration configuration, IMapper mapper) : IRequestHandler<LoginUserCommand, LoginResponseDto>
    {
        public async Task<LoginResponseDto> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            var user = await entityContext.Users.FirstOrDefaultAsync(u => u.Email == request.User.Email, cancellationToken);
            // Check if user exists
            if (user == null)
            {
                throw new EntityNotFoundException(nameof(Domain.Entities.User), $"{request.User.Email}");
            }

            bool validPassword = BCrypt.Net.BCrypt.Verify(request.User.Password, user.Password);

            // Check if password is valid
            if (!validPassword)
            {
                throw new UnauthorizedAccessException("Invalid email or password");
            }

            user.IsLoggedIn = true;
            try
            {
                await entityContext.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex) {
                throw ex;
            }
           

            var token = tokenGeneratorService.GenerateJwtToken(user, configuration);

            return new LoginResponseDto()
            {
                Token = token,
                User = mapper.Map<UserDto>(user)
            };
        }
    }
}
