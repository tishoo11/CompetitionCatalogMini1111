using CompetitionCatalogMini1111.Services.DTOs.Subjects;

namespace CompetitionCatalogMini1111.Services.Contracts
{
    public interface ISubjectService
    {
        Task<List<SubjectDto>> GetAllAsync();
    }
}
