using Microsoft.EntityFrameworkCore;
using OnePiece.Data;
using OnePiece.Models;
using OnePiece.Entities;

namespace OnePiece.Services;

public class JournalService: IJournalService
{
    private readonly AppDbContext _context;

    public JournalService(AppDbContext context)
    {
        _context = context;
    }
    public async Task<JournalModel?> AddJournalAsync(JournalModel data)
    {
        var journalEntity = new Journal
        {
            Id = Guid.NewGuid(),
            UserId = data.UserId,
            Title = data.Title,
            Content = data.Content,
            Tag = data.Tag,
            PrimaryMood = data.PrimaryMood,
            SecondaryMood = data.SecondaryMood,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
            Deleted = false
        };

        _context.Journals.Add(journalEntity);
        await _context.SaveChangesAsync();

        return new JournalModel
        {
            Id = journalEntity.Id,
            UserId = journalEntity.UserId,
            Title = journalEntity.Title,
            Content = journalEntity.Content,
            Tag = journalEntity.Tag,
            PrimaryMood = journalEntity.PrimaryMood,
            SecondaryMood = journalEntity.SecondaryMood,
            CreatedAt = journalEntity.CreatedAt,
            UpdatedAt = journalEntity.UpdatedAt,
            Message = "Your journal is saved"
        };
    }

    public async Task<List<JournalModel>> GetAllJournalsAsync(Guid? userId = null)
    {
        var query = _context.Journals
            .AsNoTracking() // optional but good for read-only queries
            .Where(j => !j.Deleted);

        if (userId.HasValue)
        {
            query = query.Where(j => j.UserId == userId.Value);
        }

        var journals = await query
            .OrderByDescending(j => j.CreatedAt) // newest first
            .ToListAsync();

        // Map entities to models
        return journals.Select(j => new JournalModel
        {
            Id = j.Id,
            UserId = j.UserId,
            Title = j.Title,
            Content = j.Content,
            Tag = j.Tag,
            PrimaryMood = j.PrimaryMood,
            SecondaryMood = j.SecondaryMood,
            CreatedAt = j.CreatedAt,
            UpdatedAt = j.UpdatedAt
        }).ToList();
    }



}
