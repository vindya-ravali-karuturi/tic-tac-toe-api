using AutoMapper;

namespace TicTacToe.Application.Games.Mapping
{
    public class GameProfile : Profile
    {
        public GameProfile()
        {
            CreateMap<Domain.Entities.Game, Contracts.GameDto>().ReverseMap();
        }
    }
}
