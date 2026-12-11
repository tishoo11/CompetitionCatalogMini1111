using CompetitionCatalogMini1111.Data;
using CompetitionCatalogMini1111.Services.Contracts;
using CompetitionCatalogMini1111.Services.DTOs.Subjects;
using Microsoft.EntityFrameworkCore;

namespace CompetitionCatalogMini1111.Services
{
    public class SubjectService : ISubjectService
    {
        private readonly CompetitionDbContext _db;

        public SubjectService(CompetitionDbContext context)
        {
            _db = context;
        }

        public Task<List<SubjectDto>> GetAllAsync()
        {
            return _db.Subjects
                .OrderBy(s => s.Name)
                .Select(s => new SubjectDto
                {
                    SubjectId = s.SubjectId,
                    Name = s.Name
                })
                .ToListAsync();
        }
    }
}
