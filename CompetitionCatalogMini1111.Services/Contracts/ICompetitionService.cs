using CompetitionCatalogMini1111.Services.DTOs.Competitions;

namespace CompetitionCatalogMini1111.Services.Contracts
{
    public interface ICompetitionService
    {
        // search – търсене по име; subjectId – филтър по учебен предмет
        Task<List<CompetitionListDto>> GetAll(string? search, Guid? subjectId);

        Task Create(CreateCompetitionDto dto);
    }
}
