using AutoMapper;
using MIS_Core_API.Models;
using MIS_Core_API.Models.ViewModels;

namespace MIS_Core_API.Helpers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //object mapping
            //ignore properties that do not exist in the destination type by creating a flip/reverse mapping
            CreateMap<User, UserVM>().ReverseMap();
        }
    }
}