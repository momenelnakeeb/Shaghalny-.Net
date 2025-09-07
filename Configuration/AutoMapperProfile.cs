// ===== Configuration/MappingProfile.cs =====
using AutoMapper;
using ShaghalnyAPI.DTOs.User;
using ShaghalnyAPI.DTOs.Job;
using ShaghalnyAPI.DTOs.Application;

namespace ShaghalnyAPI.Configuration;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User mappings
        CreateMap<User, UserDto>();
        CreateMap<UpdateUserProfileDto, User>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // Job mappings
        CreateMap<Job, JobDto>();
        CreateMap<CreateJobDto, Job>();
        CreateMap<UpdateJobDto, Job>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // Application mappings
        CreateMap<Application, ApplicationDto>();
        CreateMap<CreateApplicationDto, Application>();
    }
}