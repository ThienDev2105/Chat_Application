using AutoMapper;
using ChatApp.BusinessObjects;
using ChatApp.Services.DTOs.UserDTOs.Auth;

namespace ChatApp.Services.Mappers
{
    public class UserMapper : Profile
    {
        public UserMapper()
        {
            CreateMap<User, UserDTO>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id));

            CreateMap<User, UserProfile>()
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id));

            CreateMap<User, UserSumary>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id));

            CreateMap<RegisterRequest, User>();
        }
    }
}
