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

        public async Task<List<CompetitionListDto>> GetAllAsync(string? search, Guid? subjectId)
        {
            var query = _db.Competitions.AsQueryable();

            // Търсене по име
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(c => c.Name.Contains(term));
            }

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

        public async Task CreateAsync(CreateCompetitionDto dto)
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

        public Task<bool> ExistsAsync(string name, DateTime date, Guid? excludeId = null)
        {
            var trimmedName = name.Trim();
            var day = date.Date;

            return _db.Competitions.AnyAsync(c =>
                c.Name == trimmedName &&
                c.Date == day &&
                (!excludeId.HasValue || c.CompetitionId != excludeId.Value));
        }

        public Task<EditCompetitionDto?> GetForEditAsync(Guid id)
        {
            return _db.Competitions
                .Where(c => c.CompetitionId == id)
                .Select(c => new EditCompetitionDto
                {
                    Name = c.Name,
                    SubjectId = c.SubjectId,
                    Date = c.Date,
                    Location = c.Location,
                    Description = c.Description
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateAsync(Guid id, EditCompetitionDto dto)
        {
            var competition = await _db.Competitions
                .FirstOrDefaultAsync(c => c.CompetitionId == id);

            if (competition is null)
            {
                return false;
            }

            competition.Name = dto.Name.Trim();
            competition.SubjectId = dto.SubjectId;
            competition.Date = dto.Date.Date;
            competition.Location = dto.Location.Trim();
            competition.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var competition = await _db.Competitions
                .FirstOrDefaultAsync(c => c.CompetitionId == id);

            if (competition is null)
            {
                return false;
            }

            _db.Competitions.Remove(competition);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
