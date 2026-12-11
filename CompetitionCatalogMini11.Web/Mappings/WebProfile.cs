using AutoMapper;
using CompetitionCatalogMini11.Web.ViewModels.Competitions;
using CompetitionCatalogMini1111.Services.DTOs.Competitions;

namespace CompetitionCatalogMini11.Web.Mappings
{
    public class WebProfile : Profile
    {
        public WebProfile()
        {
            // Падащото меню с предмети не идва от DTO-то, затова го пропускаме
            CreateMap<CreateCompetitionDto, CreateCompetitionViewModel>()
                .ForMember(dest => dest.Subjects, opt => opt.Ignore())
                .ReverseMap();

            CreateMap<EditCompetitionDto, EditCompetitionViewModel>()
                .ForMember(dest => dest.CompetitionId, opt => opt.Ignore())
                .ForMember(dest => dest.Subjects, opt => opt.Ignore())
                .ReverseMap();
        }
    }
}
