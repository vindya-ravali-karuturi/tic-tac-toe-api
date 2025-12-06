using AutoMapper;
using TicTacToe.Application.User.Contracts;

namespace TicTacToe.Application.User.Mapping
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<Domain.Entities.User, UserDto>();
            CreateMap<Domain.Entities.User, RegisterUserDto>();
            CreateMap<RegisterUserDto, Domain.Entities.User>()
                .ForMember(dto => dto.Password, opt => opt.MapFrom(e => BCrypt.Net.BCrypt.HashPassword(e.Password)));
        }
    }
}
