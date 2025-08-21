using LinguaMateWebApi.Models;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Collections.Concurrent;

namespace LinguaMateWebApi.Repositories
{
    public class LessonRepository : ILessonRepository
    {
        private static ConcurrentDictionary<int, Lesson>? lessonsCache;

        private LinguaMate db;

        public LessonRepository(LinguaMate db)
        {
            this.db = db;
            if (lessonsCache is null)
            {
                lessonsCache = new ConcurrentDictionary<int, Lesson>(
                  db.Lessons.ToDictionary(c => c.LessonId));
            }
        }
        public async Task<Lesson?> CreateAsync(Lesson w)
        {

            EntityEntry<Lesson> added = await db.Lessons.AddAsync(w);
            int affected = await db.SaveChangesAsync();
            if (affected == 1)
            {
                if (lessonsCache is null) return w;

                return lessonsCache.AddOrUpdate(w.LessonId, w, UpdateCache);
            }
            else
            {
                return null;
            }
        }
        public Task<IEnumerable<Lesson>> RetrieveAllAsync()
        {
            return Task.FromResult(lessonsCache is null
              ? Enumerable.Empty<Lesson>() : lessonsCache.Values);
        }

        public Task<Lesson?> RetrieveAsync(int id)
        {
            if (lessonsCache is null) return null!;
            lessonsCache.TryGetValue(id, out Lesson? w);
            return Task.FromResult(w);
        }

        private Lesson UpdateCache(int id, Lesson w)
        {
            Lesson? old;
            if (lessonsCache is not null)
            {
                if (lessonsCache.TryGetValue(id, out old))
                {
                    if (lessonsCache.TryUpdate(id, w, old))
                    {
                        return w;
                    }
                }
            }
            return null!;
        }

        public async Task<Lesson?> UpdateAsync(int id, Lesson c)
        {

            db.Lessons.Update(c);
            int affected = await db.SaveChangesAsync();
            if (affected == 1)
            {
                return UpdateCache(id, c);
            }
            return null;
        }

        public async Task<bool?> DeleteAsync(int id)
        {

            Lesson? w = await db.Lessons.FindAsync(id);
            if (w is null) return null;
            db.Lessons.Remove(w);
            int affected = await db.SaveChangesAsync();
            if (affected == 1)
            {
                if (lessonsCache is null) return null;
                return lessonsCache.TryRemove(id, out w);
            }
            else
            {
                return null;
            }
        }
    }
}
