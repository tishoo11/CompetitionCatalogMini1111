using CompetitionCatalogMini1111.Services.DTOs.Competitions;

namespace CompetitionCatalogMini1111.Services.Contracts
{
    public interface ICompetitionService
    {
        Task<List<CompetitionListDto>> GetAllAsync(string? search, Guid? subjectId);

        Task CreateAsync(CreateCompetitionDto dto);

        // Има ли вече състезание със същото име на същата дата (excludeId – при редакция)
        Task<bool> ExistsAsync(string name, DateTime date, Guid? excludeId = null);

        Task<EditCompetitionDto?> GetForEditAsync(Guid id);

        Task<bool> UpdateAsync(Guid id, EditCompetitionDto dto);

        Task<bool> DeleteAsync(Guid id);
    }
}
