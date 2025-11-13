using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrainingUTS.Shared.DTOs; 
using TrainingUTS.Shared.Models; 
using TrainingUTS.Backend.Data; 

[Route("api/[controller]")]
[ApiController]
public class TrainersController(ApplicationDbContext context) : ControllerBase
{
    private readonly ApplicationDbContext _context = context;

    // --- GET: api/Trainers?search={keyword} (Read & Search) ---
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TrainerDto>>> GetTrainers([FromQuery] string? search = null)
    {
        IQueryable<Trainer> trainers = _context.Trainers.AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            trainers = trainers.Where(t =>
                EF.Functions.Like(t.Name, $"%{search}%") ||
                EF.Functions.Like(t.Skill, $"%{search}%") ||
                EF.Functions.Like(t.Email, $"%{search}%"));
        }

        var trainerDtos = await trainers
            .Select(t => new TrainerDto
            {
                Id = t.Id,
                Name = t.Name,
                Skill = t.Skill,
                Email = t.Email
            })
            .ToListAsync();

        return Ok(trainerDtos ?? Enumerable.Empty<TrainerDto>());
    }

    // --- GET: api/Trainers/{id} (Read Detail) ---
    [HttpGet("{id}")]
    public async Task<ActionResult<TrainerDetailDto>> GetTrainer(int id)
    {
        var trainer = await _context.Trainers
            .Include(t => t.Courses)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (trainer == null)
        {
            return NotFound();
        }

        // Mapping ke TrainerDetailDto
        var trainerDetailDto = new TrainerDetailDto
        {
            Id = trainer.Id,
            Name = trainer.Name,
            Skill = trainer.Skill,
            Email = trainer.Email,

            Courses = trainer.Courses.Select(c => new CourseDto
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                DurationHours = c.DurationHours,
                Price = c.Price,
                TrainerName = trainer.Name,
                TrainerSkill = trainer.Skill
            }).ToList()
        };

        return trainerDetailDto;
    }

    // --- POST: api/Trainers (Create) ---
    [HttpPost]
    public async Task<ActionResult<TrainerDto>> PostTrainer(TrainerCreateUpdateDto trainerDto)
    {
        var trainer = new Trainer
        {
            Name = trainerDto.Name,
            Skill = trainerDto.Skill,
            Email = trainerDto.Email
        };

        _context.Trainers.Add(trainer);
        await _context.SaveChangesAsync(); 

        var createdTrainerDto = new TrainerDto
        {
            Id = trainer.Id,
            Name = trainer.Name,
            Skill = trainer.Skill,
            Email = trainer.Email
        };

        return CreatedAtAction(nameof(GetTrainer), new { id = trainer.Id }, createdTrainerDto);
    }

    // --- PUT: api/Trainers/{id} (Update) ---
    [HttpPut("{id}")]
    public async Task<IActionResult> PutTrainer(int id, TrainerCreateUpdateDto trainerDto)
    {
        var trainer = await _context.Trainers.FindAsync(id);

        if (trainer == null)
        {
            return NotFound();
        }

        // Update properties dari DTO
        trainer.Name = trainerDto.Name;
        trainer.Skill = trainerDto.Skill;
        trainer.Email = trainerDto.Email;

        _context.Entry(trainer).State = EntityState.Modified; 

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Trainers.Any(e => e.Id == id))
            {
                return NotFound();
            }
            throw;
        }
        return NoContent(); 
    }

    // --- DELETE: api/Trainers/{id} (Delete) ---
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTrainer(int id)
    {
        var trainer = await _context.Trainers.FindAsync(id);
        if (trainer == null)
        {
            return NotFound();
        }

        _context.Trainers.Remove(trainer);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
