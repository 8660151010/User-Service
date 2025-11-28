using AutoMapper;
using User.Domain.DTOs;
using User.Domain.Models;

namespace User.Domain.AutoMapper
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<TokenDtoResponse, AuthModel>().ReverseMap();
        }       
    }
}
