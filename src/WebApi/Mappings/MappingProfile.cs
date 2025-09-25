using AutoMapper;
using Microsoft.AspNetCore.Identity;
using WebApi.DTOs;
using WebApi.DTOs.Users;
using WebApi.Entities;

namespace WebApi.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {        
        CreateMap<ApplicationUser, UserDto>()
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email ?? ""))
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName ?? ""))
            .ForMember(dest => dest.Roles, opt => opt.Ignore()); // Se asignará manualmente

        CreateMap<CreateUserRequest, ApplicationUser>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.EmailConfirmed, opt => opt.MapFrom(src => true));

        CreateMap<UpdateUserRequest, ApplicationUser>()
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
    }
}

