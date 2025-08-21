using LinguaMateWebApi.Models;

namespace LinguaMateWebApi.Repositories
{
    public interface IWordRepository
    {
        Task<Word?> CreateAsync(Word w);
        Task<IEnumerable<Word>> RetrieveAllAsync();
        Task<Word?> RetrieveAsync(int id);
        Task<Word?> UpdateAsync(int id, Word w);
        Task<bool?> DeleteAsync(int id);
    }
}
