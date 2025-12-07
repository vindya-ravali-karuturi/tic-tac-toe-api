using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe.Application.Games.Mapping
{
    public class GameMoveProfile : Profile
    {
        public GameMoveProfile()
        {
           CreateMap<Domain.Entities.GameMove, Contracts.GameMoveDto>().ReverseMap();
        }
    }
}
