using EnglishSandbox.Dtos;
using EnglishSandbox.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using EnglishSandbox.Data;
using Microsoft.AspNetCore.Authorization;

namespace EnglishSandbox.Controllers
{
    [ApiController]
    [Route("api/exercises")]
    [Authorize]
    public class ExercisesController : ControllerBase
    {
        private readonly EnglishSandboxContext _context;

        public ExercisesController(EnglishSandboxContext context)
        {
            _context = context;
        }



        [HttpGet]
        public IEnumerable<object> GetAll()
        {
            var result = _context.Exercises
                .Select(exercise => new { exercise.Id, exercise.Text, exercise.CompetencyId, exercise.Type })
                .ToList();
            return result;
        }

        [HttpGet("{id:int}")]
        public ActionResult<object> GetById(int id)
        {
            var foundExercise = _context.Exercises.FirstOrDefault(exercise => exercise.Id == id);
            if (foundExercise == null)
            {
                return NotFound();
            }
            if (foundExercise.Type == ExerciseType.Matching)
            {
                return new { foundExercise.Id, foundExercise.Text, foundExercise.CompetencyId, foundExercise.Type, Terms = foundExercise.GetMatchingTerms(), Definitions = foundExercise.GetMatchingDefinitions() };
            }
            if (foundExercise.Type == ExerciseType.Scenario)
            {
                var options = foundExercise.GetScenarioOptions()
        .Select(option => new { Id = option.Key, Text = option.Value })
        .ToList();
                return new { foundExercise.Id, foundExercise.Text, foundExercise.CompetencyId, foundExercise.Type, Options = options };
            }
            return new { foundExercise.Id, foundExercise.Text, foundExercise.CompetencyId, foundExercise.Type };
        }

        [Authorize(Roles = nameof(UserRole.Teacher))]
        [HttpPost]
        public IActionResult CreateGapFill([FromBody] CreateGapFillRequest request)
        {
            if (!int.TryParse(User.FindFirst("sub")?.Value, out var authorId))
            {
                return Unauthorized();
            }
            if (string.IsNullOrWhiteSpace(request.Text) || string.IsNullOrWhiteSpace(request.CorrectAnswer))
            {
                return BadRequest("Текст и правильный ответ не должны быть пустыми");
            }
            if (!_context.Competencies.Any(competency => competency.Id == request.CompetencyId))
            {
                return BadRequest("Компетенция с таким номером не найдена");
            }

            var createdExercise = new Exercise(0, request.Text, request.CompetencyId, ExerciseType.GapFill);
            createdExercise.AuthorId = authorId;
createdExercise.SetCorrectAnswer(request.CorrectAnswer);
_context.Exercises.Add(createdExercise);
_context.SaveChanges();
            var response = new { createdExercise.Id, createdExercise.Text, createdExercise.CompetencyId, createdExercise.Type };
            return CreatedAtAction(nameof(GetById), new { id = createdExercise.Id }, response);
        }

        [Authorize(Roles = nameof(UserRole.Teacher))]
        [HttpPut("{id:int}")]
        public IActionResult UpdateGapFill(int id, [FromBody] CreateGapFillRequest request)
        {
            var foundExercise = FindOwnExercise(id);
            if (foundExercise == null)
            {
                return NotFound();
            }
            if (foundExercise.Type != ExerciseType.GapFill)
            {
                return BadRequest("Не тот тип упражнения");
            }
            if (string.IsNullOrWhiteSpace(request.Text) || string.IsNullOrWhiteSpace(request.CorrectAnswer))
            {
                return BadRequest("Текст и правильный ответ не должны быть пустыми");
            }
            if (!_context.Competencies.Any(competency => competency.Id == request.CompetencyId))
            {
                return BadRequest("Компетенция с таким номером не найдена");
            }

            foundExercise.Text = request.Text;
            foundExercise.CompetencyId = request.CompetencyId;
            foundExercise.SetCorrectAnswer(request.CorrectAnswer);
            _context.SaveChanges();
            return NoContent();
        }

        [Authorize(Roles = nameof(UserRole.Teacher))]
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var foundExercise = FindOwnExercise(id);
            if (foundExercise == null)
            {
                return NotFound();
            }
            _context.Exercises.Remove(foundExercise);
            _context.SaveChanges();
            return NoContent();
        }

        [Authorize(Roles = nameof(UserRole.Student))]
        [HttpPost("{id:int}/answers")]
        public ActionResult<object> SubmitGapFillAnswer(int id, [FromBody] SubmitGapFillAnswerRequest request)
        {
            var foundExercise = _context.Exercises.FirstOrDefault(exercise => exercise.Id == id);
            if (foundExercise == null)
            {
                return NotFound();
            }
            if (foundExercise.Type != ExerciseType.GapFill)
            {
                return BadRequest("Не тот тип упражнения");
            }
            var isCorrect = foundExercise.CheckGapFillAnswer(request.Answer);
            int score = isCorrect ? 1 : 0;
            return new { isCorrect, score };
        }

        [Authorize(Roles = nameof(UserRole.Student))]
        [HttpPost("{id:int}/matching-answers")]
        public ActionResult<object> SubmitMatchingAnswer(
    int id, [FromBody] SubmitMatchingAnswerRequest request)
        {
            var foundExercise = _context.Exercises.FirstOrDefault(exercise => exercise.Id == id);
            if (foundExercise == null)
            {
                return NotFound();
            }
            if (foundExercise.Type != ExerciseType.Matching)
            {
                return BadRequest("Не тот тип упражнения");
            }
            var score = foundExercise.ScoreMatchingExercise(request.Pairs);
            return new { score };
        }

        [Authorize(Roles = nameof(UserRole.Student))]
        [HttpPost("{id:int}/scenario-answers")]
        public ActionResult<object> SubmitScenarioAnswer(
    int id, [FromBody] SubmitScenarioAnswerRequest request)
        {
            var foundExercise = _context.Exercises.FirstOrDefault(exercise => exercise.Id == id);
            if (foundExercise == null)
            {
                return NotFound();
            }
            if (foundExercise.Type != ExerciseType.Scenario)
            {
                return BadRequest("Не тот тип упражнения");
            }
            if (request.OptionId == null)
            {
                return BadRequest("Укажи номер реплики");
            }
            var optionId = request.OptionId.Value;

            bool optionExists = foundExercise.GetScenarioOptions()
    .Any(option => option.Key == optionId);

            if (!optionExists)
            {
                return BadRequest("Реплики с таким номером нет.");
            }

            var isCorrect = foundExercise.CheckScenarioAnswer(optionId);
            int score = isCorrect ? 1 : 0;
            return new { isCorrect, score };
        }

        private Exercise? FindOwnExercise(int id)
        {
            if (!int.TryParse(User.FindFirst("sub")?.Value, out var authorId))
            {
                return null;
            }

            return _context.Exercises.FirstOrDefault(exercise =>
                exercise.Id == id && exercise.AuthorId == authorId);
        }

        [Authorize(Roles = nameof(UserRole.Teacher))]
        [HttpPost("{id:int}/publish")]
        public IActionResult Publish(int id)
        {
            var exercise = FindOwnExercise(id);
            if (exercise == null)
            {
                return NotFound();
            }

            exercise.IsPublished = true;
            _context.SaveChanges();

            return NoContent();
        }

        [HttpGet("/api/reports/published-exercises")]
        public IActionResult GetPublishedExercises()
        {
            var query =
                from exercise in _context.Exercises
                where exercise.IsPublished
                join author in _context.Users on exercise.AuthorId equals (int?)author.Id
                join competency in _context.Competencies on exercise.CompetencyId equals competency.Id
                select new
                {
                    exercise.Id,
                    exercise.Text,
                    AuthorLogin = author.Login,
                    CompetencyName = competency.Name
                };

            return Ok(query.ToList());
        }

        [HttpGet("/api/reports/competency-counts")]
        public IActionResult GetCompetencyCounts()
        {
            var query = _context.Competencies.Select(competency => new
            {
                competency.Id,
                competency.Name,
                PublishedCount = _context.Exercises.Count(exercise =>
                    exercise.CompetencyId == competency.Id && exercise.IsPublished)
            });

            return Ok(query.ToList());
        }
        [HttpGet("/api/reports/teachers/{teacherId:int}/exercises")]

        public IActionResult GetTeacherExercises(int teacherId)
        {
            var canSeeDrafts = User.IsInRole(nameof(UserRole.Teacher))
                && int.TryParse(User.FindFirst("sub")?.Value, out var viewerId)
                && viewerId == teacherId;

            var query =
                from exercise in _context.Exercises
                where exercise.AuthorId == teacherId
                    && (exercise.IsPublished || canSeeDrafts)
                join competency in _context.Competencies on exercise.CompetencyId equals competency.Id
                select new
                {
                    exercise.Id,
                    exercise.Text,
                    exercise.IsPublished,
                    CompetencyName = competency.Name
                };

            return Ok(query.ToList());
        }

    }
}
