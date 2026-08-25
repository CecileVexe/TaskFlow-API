using AutoMapper;
using TaskFlow.Api.Dtos;
using TaskFlow.Api.Models;

namespace TaskFlow.Api.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<ProjectEntity, ProjectResponseDto>()
            .ForCtorParam("TaskCount", opt => opt.MapFrom(src => src.Tasks.Count));

        CreateMap<TaskItem, TaskResponseDto>()
            .ForCtorParam("AssignedToName", opt => opt.MapFrom(src => src.AssignedTo != null ? src.AssignedTo.DisplayName : null));
    }
}