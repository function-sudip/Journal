using OnePiece.Models;
using OnePiece.Enums;
using OnePiece.Data;

namespace OnePiece.Services;

public class AnalyticsService
{
    private readonly AppDbContext _context;
    private readonly CurrentUserService _currentUser;
    private readonly List<JournalModel> _entries;

    public AnalyticsService(AppDbContext context, CurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;

        Guid userId = _currentUser.CurrentUser.Id;

        var journalsFromDb = _context.Journals
            .Where(j => j.UserId == userId)
            .ToList(); 

            _entries = journalsFromDb
                .Select(j => new JournalModel
                {
                    Id = j.Id,
                    UserId = j.UserId,
                    CreatedAt = j.CreatedAt,
                    PrimaryMood = Enum.TryParse<PrimaryMood>(j.PrimaryMood, out var mood) ? mood : PrimaryMood.Neutral,
                    Tag = j.Tag,
                    Content = j.Content
                })
                .ToList();

    }


    public Dictionary<PrimaryMood, double> GetMoodDistribution(DateTime start, DateTime end)
    {
        var filtered = _entries
            .Where(e => e.CreatedAt.Date >= start.Date && e.CreatedAt.Date <= end.Date)
            .ToList();

        var total = filtered.Count;
        return filtered
            .GroupBy(e => e.PrimaryMood)
            .ToDictionary(
                g => g.Key,
                g => total == 0 ? 0 : (double)g.Count() / total * 100
            );
    }

    public PrimaryMood? GetMostFrequentMood(DateTime start, DateTime end)
    {
        return _entries
            .Where(e => e.CreatedAt.Date >= start.Date && e.CreatedAt.Date <= end.Date)
            .GroupBy(e => e.PrimaryMood)
            .OrderByDescending(g => g.Count())
            .FirstOrDefault()?.Key;
    }

    public int GetCurrentStreak()
    {
        var ordered = _entries
            .OrderByDescending(e => e.CreatedAt.Date)
            .Select(e => e.CreatedAt.Date)
            .Distinct()
            .ToList();

        int streak = 0;
        DateTime today = DateTime.Today;

        foreach (var day in ordered)
        {
            if (day == today.AddDays(-streak))
                streak++;
            else
                break;
        }

        return streak;
    }

    public int GetLongestStreak()
    {
        var ordered = _entries
            .OrderBy(e => e.CreatedAt.Date)
            .Select(e => e.CreatedAt.Date)
            .Distinct()
            .ToList();

        int longest = 0, current = 1;

        for (int i = 1; i < ordered.Count; i++)
        {
            if ((ordered[i] - ordered[i - 1]).Days == 1)
                current++;
            else
                current = 1;

            longest = Math.Max(longest, current);
        }

        return longest;
    }

    public int GetMissedDays(DateTime start, DateTime end)
    {
        var allDays = Enumerable.Range(0, (end - start).Days + 1)
                                .Select(d => start.AddDays(d));

        var existingDays = _entries
            .Where(e => e.CreatedAt.Date >= start.Date && e.CreatedAt.Date <= end.Date)
            .Select(e => e.CreatedAt.Date)
            .Distinct();

        return allDays.Except(existingDays).ToList().Count();
    }

    public Dictionary<string, int> GetMostUsedTags(DateTime start, DateTime end)
    {
        return _entries
            .Where(e => e.CreatedAt.Date >= start.Date && e.CreatedAt.Date <= end.Date)
            .GroupBy(e => e.Tag)
            .OrderByDescending(g => g.Count())
            .ToDictionary(g => g.Key, g => g.Count());
    }

    public Dictionary<string, double> GetTagBreakdown(DateTime start, DateTime end)
    {
        var filtered = _entries
            .Where(e => e.CreatedAt.Date >= start.Date && e.CreatedAt.Date <= end.Date);

        int total = filtered.Count();

        return filtered
            .GroupBy(e => e.Tag)
            .ToDictionary(
                g => g.Key,
                g => total == 0 ? 0 : (double)g.Count() / total * 100
            );
    }

    public int GetAverageWordCount()
    {
        var start = DateTime.Today.AddDays(-6);
        var end = DateTime.Today.AddDays(1); // include today

        var wordCounts = _entries
            .Where(e =>
                e.CreatedAt >= start &&
                e.CreatedAt < end &&
                !string.IsNullOrWhiteSpace(e.Content)
            )
            .Select(e =>
                e.Content
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                    .Length
            )
            .ToList();

        if (!wordCounts.Any())
            return 0;

        return (int)Math.Round(wordCounts.Average());
    }



}