using CompetitionCatalogMini1111.Data;
using CompetitionCatalogMini1111.Data.Entities;
using CompetitionCatalogMini1111.Services.Contracts;
using CompetitionCatalogMini1111.Services.DTOs.Competitions;
using Microsoft.EntityFrameworkCore;

namespace CompetitionCatalogMini1111.Services
{
    public class CompetitionService : ICompetitionService
    {
        private readonly CompetitionDbContext _db;

        public CompetitionService(CompetitionDbContext context)
        {
            _db = context;
        }

        public async Task<List<CompetitionListDto>> GetAll(string? search, Guid? subjectId)
        {
            var query = _db.Competitions.AsQueryable();

            // Търсене по име
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(c => c.Name.Contains(term));
            }

            // Филтриране по учебен предмет
            if (subjectId.HasValue)
            {
                query = query.Where(c => c.SubjectId == subjectId.Value);
            }

            return await query
                .OrderBy(c => c.Date)
                .ThenBy(c => c.Name)
                .Select(c => new CompetitionListDto
                {
                    CompetitionId = c.CompetitionId,
                    Name = c.Name,
                    SubjectName = c.Subject != null ? c.Subject.Name : null,
                    Date = c.Date,
                    Location = c.Location,
                    Description = c.Description
                })
                .ToListAsync();
        }

        public async Task Create(CreateCompetitionDto dto)
        {
            var competition = new Competition
            {
                CompetitionId = Guid.NewGuid(),
                Name = dto.Name.Trim(),
                SubjectId = dto.SubjectId,
                Date = dto.Date.Date,
                Location = dto.Location.Trim(),
                Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim()
            };

            _db.Competitions.Add(competition);
            await _db.SaveChangesAsync();
        }
    }
}
