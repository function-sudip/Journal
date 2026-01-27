using Microsoft.EntityFrameworkCore;
using OnePiece.Data;
using OnePiece.Models;
using OnePiece.Entities;
using OnePiece.Enums;

namespace OnePiece.Services;

public class JournalService : IJournalService
{
    private readonly AppDbContext _context;
    private readonly CurrentUserService currentUser;
    public JournalService(AppDbContext context, CurrentUserService currentUserService)
    {
        _context = context;
        currentUser = currentUserService;
    }
    public async Task<JournalModel?> AddJournalAsync(JournalModel data)
    {
        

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
            UpdatedAt = DateTime.Now,
        };

        _context.Journals.Add(journal);
        await _context.SaveChangesAsync();

        data.Message = "Journal saved successfully";
        return data;
    }
    
    public async Task<(List<JournalModel> Journals, int TotalCount)> GetAllJournalsAsync(
        string searchInput = "",
        int page = 1,
        int pageSize = 5)
    {

        Guid? userId = currentUser.CurrentUser?.Id;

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
            Tag = j.Tag,
            PrimaryMood = Enum.Parse<PrimaryMood>(j.PrimaryMood),
            SecondaryMood = string.IsNullOrWhiteSpace(j.SecondaryMood)
                ? new List<SecondaryMood>()
                : j.SecondaryMood
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(Enum.Parse<SecondaryMood>)
                    .ToList(),
            CreatedAt = j.CreatedAt,
            UpdatedAt = j.UpdatedAt,
        }).ToList();

        return (result, totalCount);
    }
    public async Task UpdateJournalAsync(JournalModel model)
    {
        var journal = await _context.Journals
            .FirstOrDefaultAsync(j => j.Id == model.Id && j.UserId == model.UserId);

        if (journal is null)
            return;

        journal.Title = model.Title;
        journal.Content = model.Content;
        journal.Tag = model.Tag;
        journal.PrimaryMood = model.PrimaryMood.ToString();
        journal.SecondaryMood = model.SecondaryMood != null && model.SecondaryMood.Any()
        ? string.Join(",", model.SecondaryMood.Select(m => m.ToString()))
        : string.Empty;
        journal.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }


    public async Task DeleteJournalAsync(Guid journalId)
    {
        var journal = await _context.Journals.FindAsync(journalId);
        if (journal == null) return;

        journal.Title = string.Empty;
        journal.Content = string.Empty;

        journal.Deleted = true;

        await _context.SaveChangesAsync();
    }
    public async Task<JournalModel?> GetJournalByIdAsync(Guid id)
    {
        var journal = await _context.Journals
            .Where(j => !j.Deleted)
            .FirstOrDefaultAsync(j => j.Id == id);

        if (journal == null) return null;

        return new JournalModel
        {
            Id = journal.Id,
            UserId = journal.UserId,
            Title = journal.Title,
            Content = journal.Content,
            Tag = journal.Tag,
            PrimaryMood = Enum.Parse<PrimaryMood>(journal.PrimaryMood),
            SecondaryMood = string.IsNullOrWhiteSpace(journal.SecondaryMood)
                ? new List<SecondaryMood>()
                : journal.SecondaryMood.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(Enum.Parse<SecondaryMood>)
                    .ToList(),
            CreatedAt = journal.CreatedAt,
            UpdatedAt = journal.UpdatedAt,
        };
    }
    public async Task<List<DateTime>> GetJournalDatesAsync()
    {
        Guid? userId = currentUser.CurrentUser?.Id;

        var query = _context.Journals
            .Where(j => j.UserId == userId.Value);


        return await query
            .Select(j => j.CreatedAt.Date)
            .Distinct()
            .ToListAsync();
    }

    public async Task<List<JournalModel>> GetJournalByDateRangeAsync(DateTime start, DateTime end)
    {
        Guid userId = currentUser.CurrentUser!.Id;

        var journals = await _context.Journals
            .Where(j =>
                !j.Deleted &&
                j.UserId == userId &&
                j.CreatedAt >= start &&
                j.CreatedAt < end
            )
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync();

        return journals.Select(j => new JournalModel
        {
            Id = j.Id,
            UserId = j.UserId,
            Title = j.Title,
            Content = j.Content,
            Tag = j.Tag,
            PrimaryMood = Enum.Parse<PrimaryMood>(j.PrimaryMood),
            SecondaryMood = string.IsNullOrWhiteSpace(j.SecondaryMood)
                ? new List<SecondaryMood>()
                : j.SecondaryMood
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(Enum.Parse<SecondaryMood>)
                    .ToList(),
            CreatedAt = j.CreatedAt
        }).ToList();


    }

}
