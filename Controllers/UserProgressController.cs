using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LinguaMateWebApi.Repositories;
using LinguaMateWebApi.Models;
using System.Security.Claims;

namespace LinguaMateWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserProgressController : ControllerBase
    {
        private readonly IUserProgressRepository _repo;

        public UserProgressController(IUserProgressRepository repo)
        {
            _repo = repo;
        }

        // GET: api/userprogress
        [HttpGet]
        public async Task<IActionResult> GetMyProgress()
        {
            int userId = int.Parse(User.FindFirstValue("id")!);
            var progress = await _repo.GetProgressByUserIdAsync(userId);
            return Ok(progress);
        }

        // GET: api/userprogress/word/5
        [HttpGet("word/{wordId}")]
        public async Task<IActionResult> GetProgressForWord(int wordId)
        {
            int userId = int.Parse(User.FindFirstValue("id")!);
            var result = await _repo.GetByUserAndWordAsync(userId, wordId);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // POST: api/userprogress/submit
        [HttpPost("submit")]
        public async Task<IActionResult> SubmitResult([FromBody] SubmitProgressRequest request)
        {
            int userId = int.Parse(User.FindFirstValue("id")!);
            var updated = await _repo.SubmitResultAsync(userId, request.WordId, request.IsCorrect);
            return Ok(updated);
        }
    }
}

