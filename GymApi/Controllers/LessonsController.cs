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
        private readonly GymdbContext _context;

        public LessonsController(GymdbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var lessons = await _context.Lessons.ToListAsync();
                return StatusCode(200, new { message = "Sikeres lekérdezés.", result = lessons });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = $"Hiba történt: {ex.Message}", result = (object?)null });
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == id);
                if (lesson == null)
                    return StatusCode(404, new { message = "A keresett óra nem található.", result = (object?)null });

                return StatusCode(200, new { message = "Sikeres lekérdezés.", result = lesson });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = $"Hiba történt: {ex.Message}", result = (object?)null });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] NewLessonDto dto)
        {
            try
            {
                var lesson = new Lesson
                {
                    Id = Guid.NewGuid(),
                    Name = dto.Name,
                    Trainer = dto.Trainer,
                    DurationMinutes = dto.DurationMinutes,
                    Level = dto.Level,
                    RegTime = DateTime.Now
                };

                await _context.Lessons.AddAsync(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "Az óra sikeresen létrejött.", result = lesson });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = $"Hiba történt a létrehozás során: {ex.Message}", result = (object?)null });
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateLessonDto dto)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == id);
                if (lesson == null)
                    return StatusCode(404, new { message = "A módosítandó óra nem található.", result = (object?)null });

                lesson.Name = dto.Name;
                lesson.Trainer = dto.Trainer;
                lesson.DurationMinutes = dto.DurationMinutes;
                lesson.Level = dto.Level;

                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "Az óra sikeresen módosítva.", result = lesson });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = $"Hiba történt a módosítás során: {ex.Message}", result = (object?)null });
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == id);
                if (lesson == null)
                    return StatusCode(404, new { message = "A törlendő óra nem található.", result = (object?)null });

                _context.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "Az óra sikeresen törölve.", result = lesson });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = $"Hiba történt a törlés során: {ex.Message}", result = (object?)null });
            }
        }

        [HttpPost("{lessonId:guid}/members/{memberId:guid}")]
        public async Task<IActionResult> EnrollMember(Guid lessonId, Guid memberId)
        {
            try
            {
                var lesson = await _context.Lessons
                    .Include(l => l.Members)
                    .FirstOrDefaultAsync(l => l.Id == lessonId);

                if (lesson == null)
                    return StatusCode(404, new { message = "A megadott óra nem található.", result = (object?)null });

                var member = await _context.Members.FirstOrDefaultAsync(m => m.Id == memberId);
                if (member == null)
                    return StatusCode(404, new { message = "A megadott tag nem található.", result = (object?)null });

                if (lesson.Members.Any(m => m.Id == memberId))
                    return StatusCode(409, new { message = "A tag már jelentkezett erre az órára.", result = (object?)null });

                lesson.Members.Add(member);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "A tag sikeresen jelentkezett az órára.", result = new { lessonId, memberId } });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = $"Hiba történt a jelentkezés során: {ex.Message}", result = (object?)null });
            }
        }

        [HttpDelete("{lessonId:guid}/members/{memberId:guid}")]
        public async Task<IActionResult> UnenrollMember(Guid lessonId, Guid memberId)
        {
            try
            {
                var lesson = await _context.Lessons
                    .Include(l => l.Members)
                    .FirstOrDefaultAsync(l => l.Id == lessonId);

                if (lesson == null)
                    return StatusCode(404, new { message = "A megadott óra nem található.", result = (object?)null });

                var member = lesson.Members.FirstOrDefault(m => m.Id == memberId);
                if (member == null)
                    return StatusCode(404, new { message = "A tag nem szerepel ezen az órán.", result = (object?)null });

                lesson.Members.Remove(member);
                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "A tag sikeresen lejelentkezett az óráról.", result = new { lessonId, memberId } });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = $"Hiba történt a lejelentkezés során: {ex.Message}", result = (object?)null });
            }
        }
    }
}
