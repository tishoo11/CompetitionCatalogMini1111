using CompetitionCatalogMini1111.Services.DTOs.Competitions;

namespace CompetitionCatalogMini1111.Services.Contracts
{
    public interface ICompetitionService
    {
        Task<List<CompetitionListDto>> GetAll(string? search, Guid? subjectId);

        Task Create(CreateCompetitionDto dto);
    }
}
