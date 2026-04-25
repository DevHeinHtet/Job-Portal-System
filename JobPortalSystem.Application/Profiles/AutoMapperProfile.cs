using AutoMapper;
using JobPortalSystem.Application.Common.Dtos.Auth;
using JobPortalSystem.Domain.Entities;

namespace JobPortalSystem.Application.Profiles
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<User, UserDto>();
        }
    }
}
