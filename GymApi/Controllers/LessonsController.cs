using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class LessonsController : ControllerBase
    {
        private readonly GymDbContext _context;

        public LessonsController(GymDbContext context)
        {
            _context = context;
        }

       
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Lesson>>> GetLessons()
        {
            var lessons = await _context.Lessons
                .Include(l => l.Members)
                .ToListAsync();
            return Ok(lessons);
        }

       
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<Lesson>> GetLesson(Guid id)
        {
            var lesson = await _context.Lessons
                .Include(l => l.Members)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (lesson == null)
                return NotFound("Az óra nem található.");

            return Ok(lesson);
        }


        [HttpPost]
        public async Task<ActionResult<Lesson>> CreateLesson(NewLessonDto dto)
        {
            var lesson = new Lesson
            {
                Id = Guid.NewGuid(),
                Title = dto.Title,
                TrainerName = dto.TrainerName,
                StartTime = dto.StartTime,
                MaxCapacity = dto.MaxCapacity,
                CreatedAt = DateTime.Now
            };

            _context.Lessons.Add(lesson);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetLesson), new { id = lesson.Id }, lesson);
        }


        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateLesson(Guid id, UpdateLessonDto dto)
        {
            var lesson = await _context.Lessons.FindAsync(id);
            if (lesson == null)
                return NotFound("Az óra nem található.");

            lesson.Title = dto.Title;
            lesson.TrainerName = dto.TrainerName;
            lesson.StartTime = dto.StartTime;
            lesson.MaxCapacity = dto.MaxCapacity;

            await _context.SaveChangesAsync();
            return NoContent();
        }


        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteLesson(Guid id)
        {
            var lesson = await _context.Lessons.FindAsync(id);
            if (lesson == null)
                return NotFound("Az óra nem található.");

            _context.Lessons.Remove(lesson);
            await _context.SaveChangesAsync();
            return NoContent();
        }

       

        [HttpPost("{lessonId:guid}/members/{memberId:guid}")]
        public async Task<IActionResult> EnrollMember(Guid lessonId, Guid memberId)
        {
            var lesson = await _context.Lessons
                .Include(l => l.Members)
                .FirstOrDefaultAsync(l => l.Id == lessonId);

            if (lesson == null)
                return NotFound("Az óra nem található.");

            var member = await _context.Members.FindAsync(memberId);
            if (member == null)
                return NotFound("A tag nem található.");

            if (lesson.Members.Any(m => m.Id == memberId))
                return BadRequest("A tag már jelentkezett erre az órára.");

            if (lesson.Members.Count >= lesson.MaxCapacity)
                return BadRequest("Az óra megtelt.");

            lesson.Members.Add(member);
            await _context.SaveChangesAsync();

            return Ok("Sikeres jelentkezés az órára.");
        }



        [HttpDelete("{lessonId:guid}/members/{memberId:guid}")]
        public async Task<IActionResult> RemoveMember(Guid lessonId, Guid memberId)
        {
            var lesson = await _context.Lessons
                .Include(l => l.Members)
                .FirstOrDefaultAsync(l => l.Id == lessonId);

            if (lesson == null)
                return NotFound("Az óra nem található.");

            var member = lesson.Members.FirstOrDefault(m => m.Id == memberId);
            if (member == null)
                return NotFound("A tag nincs feliratkozva erre az órára.");

            lesson.Members.Remove(member);
            await _context.SaveChangesAsync();

            return Ok("Sikeres lejelentkezés az óráról.");
        }
    }

}
