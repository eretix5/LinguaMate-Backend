using LinguaMateWebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LinguaMateWebApi.Repositories
{
    public class UserProgressRepository : IUserProgressRepository
    {
        private readonly LinguaMate db;

        public UserProgressRepository(LinguaMate db)
        {
            this.db = db;
        }

        public async Task<IEnumerable<UserProgress>> GetProgressByUserIdAsync(int userId)
        {
            return await db.UsersProgresses
                .Where(up => up.UserId == userId)
                .Include(up => up.Word)
                .ToListAsync();
        }

        public async Task<UserProgress?> GetByUserAndWordAsync(int userId, int wordId)
        {
            return await db.UsersProgresses
                .FirstOrDefaultAsync(up => up.UserId == userId && up.WordId == wordId);
        }

        public async Task<UserProgress> SubmitResultAsync(int userId, int wordId, bool isCorrect)
        {
            var existing = await GetByUserAndWordAsync(userId, wordId);

            if (existing != null)
            {
                if (isCorrect) existing.CorrectAnswers++;
                else existing.IncorrectAnswers++;

                existing.LastAttempt = DateTime.UtcNow;
                await db.SaveChangesAsync();
                return existing;
            }
            else
            {
                var newProgress = new UserProgress
                {
                    UserId = userId,
                    WordId = wordId,
                    CorrectAnswers = isCorrect ? 1 : 0,
                    IncorrectAnswers = isCorrect ? 0 : 1,
                    LastAttempt = DateTime.UtcNow
                };

                await db.UsersProgresses.AddAsync(newProgress);
                await db.SaveChangesAsync();
                return newProgress;
            }
        }
    }
}
