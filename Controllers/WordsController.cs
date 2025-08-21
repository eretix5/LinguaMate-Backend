using Microsoft.AspNetCore.Mvc;
using LinguaMateWebApi.Models;
using LinguaMateWebApi.Repositories;

namespace LinguaMateWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WordsController : Controller
    {
        private readonly IWordRepository repo;

        public WordsController(IWordRepository repo)
        {
            this.repo = repo;
        }
        // GET: api/words
        // GET: api/words/?word=[word]
        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Word>))]
        public async Task<IEnumerable<Word>> GetWords(string? word)
        {
            if (string.IsNullOrWhiteSpace(word))
            {
                return await repo.RetrieveAllAsync();
            }
            else
            {
                return (await repo.RetrieveAllAsync())
                  .Where(w => w.OriginalWord == word); 
            }
        }
        // GET: api/words/[id]
        [HttpGet("{id}", Name = nameof(GetWord))]
        [ProducesResponseType(200, Type = typeof(Word))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetWord(int id)
        {
            Word? w = await repo.RetrieveAsync(id);
            if (w == null)
            {
                return NotFound();
            }
            return Ok(w); 
        }
        // GET: api/words/by-lesson/[id]
        [HttpGet("by-lesson/{lessonId}")]
        public async Task<IEnumerable<Word>> GetByLesson(int lessonId)
        {
            return (await repo.RetrieveAllAsync()).Where(w => w.LessonId == lessonId);
        }

        // POST: api/words
        // BODY: Word (JSON, XML)
        [HttpPost]
        [ProducesResponseType(201, Type = typeof(Word))]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] Word w)
        {
            if (w == null)
            {
                return BadRequest(); 
            }

            Word? addedWord = await repo.CreateAsync(w);

            if (addedWord == null)
            {
                return BadRequest("Repository failed to create word.");
            }
            else
            {
                return CreatedAtRoute( 
                  routeName: nameof(GetWord),
                  routeValues: new { id = addedWord.WordId },
                  value: addedWord);
            }
        }
        // PUT: api/words/[id]
        // BODY: Word (JSON, XML)
        [HttpPut("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Update(
          int id, [FromBody] Word w)
        {

            if (w == null || w.WordId != id)
            {
                return BadRequest(); 
            }

            Word? existing = await repo.RetrieveAsync(id);
            if (existing == null)
            {
                return NotFound(); 
            }

            await repo.UpdateAsync(id, w);

            return new NoContentResult(); 
        }
        // DELETE: api/words/[id]
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(int id)
        {

            Word? existing = await repo.RetrieveAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            bool? deleted = await repo.DeleteAsync(id);

            if (deleted.HasValue && deleted.Value) 
            {
                return new NoContentResult();
            }
            else
            {
                return BadRequest(
                  $"Word {id} was found but failed to delete.");
            }
        }
    }
}
