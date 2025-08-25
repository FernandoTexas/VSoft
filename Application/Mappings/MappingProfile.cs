using AutoMapper;
using Application.Dto;
using API.Domain.Entities;

namespace Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<TaskItem, TaskItemDTO>().ReverseMap();
            CreateMap<TaskItem, CreateRequestDTO>().ReverseMap();            
            CreateMap<UpdateRequestDTO, TaskItem>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedByUserId, opt => opt.Ignore())
            .ForMember(dest => dest.AssignedUserId, opt => opt.Ignore());
            CreateMap<CreateRequestDTO, TaskItemDTO>()
                .ForMember(dest => dest.CreatedByUserId, opt => opt.MapFrom((src, dest, destMember, context) =>
                    (Guid)context.Items["userId"]))
                .ForMember(dest => dest.AssignedUserId, opt => opt.MapFrom((src, dest, destMember, context) =>
                    (Guid)context.Items["userId"]));
        }


    }
}
