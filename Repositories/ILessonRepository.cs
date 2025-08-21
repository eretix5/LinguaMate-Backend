using LinguaMateWebApi.Models;

namespace LinguaMateWebApi.Repositories
{
    public interface ILessonRepository
    {
        Task<Lesson?> CreateAsync(Lesson w);
        Task<IEnumerable<Lesson>> RetrieveAllAsync();
        Task<Lesson?> RetrieveAsync(int id);
        Task<Lesson?> UpdateAsync(int id, Lesson w);
        Task<bool?> DeleteAsync(int id);
    }
}
