using LinguaMateWebApi.Models;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Collections.Concurrent;

namespace LinguaMateWebApi.Repositories
{
    public class WordRepository : IWordRepository
    {
        private static ConcurrentDictionary<int, Word>? wordsCache;

        private LinguaMate db;

        public WordRepository(LinguaMate db)
        {
            this.db = db;
            if (wordsCache is null)
            {
                wordsCache = new ConcurrentDictionary<int, Word>(
                  db.Words.ToDictionary(c => c.WordId));
            }
        }
        public async Task<Word?> CreateAsync(Word w)
        {

            EntityEntry<Word> added = await db.Words.AddAsync(w);
            int affected = await db.SaveChangesAsync();
            if (affected == 1)
            {
                if (wordsCache is null) return w;

                return wordsCache.AddOrUpdate(w.WordId, w, UpdateCache);
            }
            else
            {
                return null;
            }
        }
        public Task<IEnumerable<Word>> RetrieveAllAsync()
        {
            return Task.FromResult(wordsCache is null
              ? Enumerable.Empty<Word>() : wordsCache.Values);
        }

        public Task<Word?> RetrieveAsync(int id)
        {
            if (wordsCache is null) return null!;
            wordsCache.TryGetValue(id, out Word? w);
            return Task.FromResult(w);
        }

        private Word UpdateCache(int id, Word w)
        {
            Word? old;
            if (wordsCache is not null)
            {
                if (wordsCache.TryGetValue(id, out old))
                {
                    if (wordsCache.TryUpdate(id, w, old))
                    {
                        return w;
                    }
                }
            }
            return null!;
        }

        public async Task<Word?> UpdateAsync(int id, Word c)
        {

            db.Words.Update(c);
            int affected = await db.SaveChangesAsync();
            if (affected == 1)
            {
                return UpdateCache(id, c);
            }
            return null;
        }

        public async Task<bool?> DeleteAsync(int id)
        {

            Word? w = await db.Words.FindAsync(id);
            if (w is null) return null;
            db.Words.Remove(w);
            int affected = await db.SaveChangesAsync();
            if (affected == 1)
            {
                if (wordsCache is null) return null;
                return wordsCache.TryRemove(id, out w);
            }
            else
            {
                return null;
            }
        }
    }
}
