using OnePiece.Models;

namespace OnePiece.Services;
public interface IJournalService
{
    Task<JournalModel?>AddJournalAsync(JournalModel journal);
    Task<List<JournalModel>> GetAllJournalsAsync(Guid? userId = null);

}
