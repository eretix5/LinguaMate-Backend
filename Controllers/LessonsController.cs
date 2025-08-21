using LinguaMateWebApi.Models;
using LinguaMateWebApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LinguaMateWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LessonsController : Controller
    {
        private readonly ILessonRepository repo;

        public LessonsController(ILessonRepository repo)
        {
            this.repo = repo;
        }
        // GET: api/lessons
        // GET: api/lessons/?title=[title]
        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<Lesson>))]
        public async Task<IEnumerable<Lesson>> GetLessons(string? title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return await repo.RetrieveAllAsync();
            }
            else
            {
                return (await repo.RetrieveAllAsync())
                  .Where(w => w.Title == title);
            }
        }
        // GET: api/lessons/[id]
        [HttpGet("{id}", Name = nameof(GetLesson))]
        [ProducesResponseType(200, Type = typeof(Lesson))]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetLesson(int id)
        {
            Lesson? w = await repo.RetrieveAsync(id);
            if (w == null)
            {
                return NotFound();
            }
            return Ok(w);
        }

        // POST: api/lessons
        // BODY: Lesson (JSON, XML)
        [HttpPost]
        [ProducesResponseType(201, Type = typeof(Lesson))]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] Lesson w)
        {
            if (w == null)
            {
                return BadRequest();
            }

            Lesson? addedLesson = await repo.CreateAsync(w);

            if (addedLesson == null)
            {
                return BadRequest("Repository failed to create lesson.");
            }
            else
            {
                return CreatedAtRoute(
                  routeName: nameof(GetLesson),
                  routeValues: new { id = addedLesson.LessonId },
                  value: addedLesson);
            }
        }
        // PUT: api/lessons/[id]
        // BODY: Lesson (JSON, XML)
        [HttpPut("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Update(
          int id, [FromBody] Lesson w)
        {

            if (w == null || w.LessonId != id)
            {
                return BadRequest();
            }

            Lesson? existing = await repo.RetrieveAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            await repo.UpdateAsync(id, w);

            return new NoContentResult();
        }
        // DELETE: api/lessons/[id]
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(int id)
        {

            Lesson? existing = await repo.RetrieveAsync(id);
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
                  $"Lesson {id} was found but failed to delete.");
            }
        }
    }
}
