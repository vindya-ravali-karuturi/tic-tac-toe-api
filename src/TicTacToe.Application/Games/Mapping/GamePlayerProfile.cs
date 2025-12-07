using AutoMapper;

namespace TicTacToe.Application.Games.Mapping
{
    public class GamePlayerProfile : Profile
    {
        public GamePlayerProfile()
        {
            CreateMap<Domain.Entities.GamePlayer, Contracts.GamePlayerDto>().ReverseMap();
        }
    }
}
