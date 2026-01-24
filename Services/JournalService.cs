using Microsoft.EntityFrameworkCore;
using OnePiece.Data;
using OnePiece.Models;
using OnePiece.Entities;
using OnePiece.Enums;

namespace OnePiece.Services;

public class JournalService : IJournalService
{
    private readonly AppDbContext _context;

    public JournalService(AppDbContext context)
    {
        _context = context;
    }
    public async Task<JournalModel?> AddJournalAsync(JournalModel data)
    {
        if (data.SecondaryMood.Count > 2)
        {
            return new JournalModel
            {
                Message = "You can select at most 2 secondary moods."
            };
        }

        var journal = new Journal
        {
            Id = Guid.NewGuid(),
            UserId = data.UserId,
            Title = data.Title,
            Content = data.Content,
            Tag = data.Tag.ToString(),
            PrimaryMood = data.PrimaryMood.ToString(),
            SecondaryMood = string.Join(",", data.SecondaryMood),
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        _context.Journals.Add(journal);
        await _context.SaveChangesAsync();

        data.Message = "Journal saved successfully";
        return data;
    }

    public async Task<(List<JournalModel> Journals, int TotalCount)> GetAllJournalsAsync(
        Guid? userId = null,
        string searchInput = "",
        int page = 1,
        int pageSize = 5)
    {
        var query = _context.Journals
            .Where(j => !j.Deleted);

        if (userId.HasValue)
        {
            query = query.Where(j => j.UserId == userId.Value);
        }

        if (!string.IsNullOrWhiteSpace(searchInput))
        {
            string lowerSearch = searchInput.ToLower();
            query = query.Where(j =>
                j.Title.ToLower().Contains(lowerSearch) ||
                j.Content.ToLower().Contains(lowerSearch)
            );
        }

        int totalCount = await query.CountAsync();

        var journals = await query
            .OrderByDescending(j => j.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var result = journals.Select(j => new JournalModel
        {
            Id = j.Id,
            UserId = j.UserId,
            Title = j.Title,
            Content = j.Content,
            Tag = Enum.Parse<Tags>(j.Tag),
            PrimaryMood = Enum.Parse<PrimaryMood>(j.PrimaryMood),
            SecondaryMood = string.IsNullOrWhiteSpace(j.SecondaryMood)
                ? new List<SecondaryMood>()
                : j.SecondaryMood
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(Enum.Parse<SecondaryMood>)
                    .ToList(),
            CreatedAt = j.CreatedAt,
            UpdatedAt = j.UpdatedAt
        }).ToList();

        return (result, totalCount);
    }

    public async Task DeleteJournalAsync(Guid journalId)
    {
        var journal = await _context.Journals.FindAsync(journalId);
        if (journal == null) return;

        journal.Title = string.Empty;
        journal.Content = string.Empty;

        journal.Deleted = true;
        journal.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }

}
