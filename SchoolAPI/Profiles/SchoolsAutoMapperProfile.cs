using AutoMapper;
using SchoolAPI.DTOs;
using SchoolAPI.Models;

namespace SchoolAPI.Profiles
{
    public class SchoolsAutoMapperProfile : Profile
    {
        public SchoolsAutoMapperProfile()
        {
            // School → SchoolDto (Lecture)
            CreateMap<School, SchoolDto>();

            // SchoolDto → School (Ecriture)
            // Director est mis à "" car SchoolDto ne le contient pas
            CreateMap<SchoolDto, School>()
                .ForMember(dest => dest.Director,
                           opt => opt.MapFrom(src => ""));
        }
    }
}
