using OnePiece.Models;
using OnePiece.Enums;

namespace OnePiece.Services;
public interface IJournalService
{
    Task<JournalModel?>AddJournalAsync(JournalModel journal);
    Task<(List<JournalModel> Journals, int TotalCount)> GetAllJournalsAsync(string searchInput = "", int page = 1, int pageSize = 5);
    Task DeleteJournalAsync(Guid journalId);
    Task<JournalModel?> GetJournalByIdAsync(Guid journalId);
    Task<List<DateTime>> GetJournalDatesAsync();
    Task<List<JournalModel>> GetJournalByDateRangeAsync(DateTime start, DateTime end);
    Task UpdateJournalAsync(JournalModel model);


}
