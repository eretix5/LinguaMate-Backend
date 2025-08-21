using LinguaMateWebApi.Models;

namespace LinguaMateWebApi.Repositories
{
    public interface IUserProgressRepository
    {
        Task<IEnumerable<UserProgress>> GetProgressByUserIdAsync(int userId);
        Task<UserProgress?> GetByUserAndWordAsync(int userId, int wordId);
        Task<UserProgress> SubmitResultAsync(int userId, int wordId, bool isCorrect);
    }
}
