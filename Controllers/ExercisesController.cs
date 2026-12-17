using EnglishSandbox.Dtos;
using EnglishSandbox.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EnglishSandbox.Services;

namespace EnglishSandbox.Controllers;

[ApiController]
[Route("api/exercises")]
[Authorize]
public class ExercisesController : ControllerBase
{
    private readonly ExerciseService _exerciseService;
    private readonly ReportService _reportService;

    public ExercisesController(ExerciseService exerciseService, ReportService reportService)
    {
        _exerciseService = exerciseService;
        _reportService = reportService;
    }

    private int? GetDraftAuthorId()
    {
        if (User.IsInRole(nameof(UserRole.Teacher))
    && int.TryParse(User.FindFirst("sub")?.Value, out var viewerId))
        {
            return viewerId;
        }

        return null;
    }

    [HttpGet]
    public IEnumerable<object> GetAll()
    {
        return _exerciseService.GetAllExercises(GetDraftAuthorId());
    }

    

    [HttpGet("{id:int}")]
    public ActionResult<object> GetExercisesById(int id)
    {
        var foundExercise = _exerciseService.GetExerciseWithPairs(id, GetDraftAuthorId());
        if (foundExercise == null)
        {
            return NotFound();
        }
        if (foundExercise.Type == ExerciseType.Matching)
        {
            return new { foundExercise.Id, foundExercise.Text, foundExercise.CompetencyId, foundExercise.Type, Terms = foundExercise.GetMatchingTerms(), Definitions = foundExercise.GetMatchingDefinitions() };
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
        if (!_exerciseService.CompetencyExists(request.CompetencyId))
        {
            return BadRequest("Компетенция с таким номером не найдена");
        }

        var createdExercise = _exerciseService.CreateGapFill(request, authorId);
        var response = new { createdExercise.Id, createdExercise.Text, createdExercise.CompetencyId, createdExercise.Type };
        return CreatedAtAction(nameof(GetExercisesById), new { id = createdExercise.Id }, response);
    }

    [Authorize(Roles = nameof(UserRole.Teacher))]
    [HttpPost("matching")]
    public IActionResult CreateMatching([FromBody] CreateMatchingRequest request)
    {
        if (!int.TryParse(User.FindFirst("sub")?.Value, out var authorId))
        {
            return Unauthorized();
        }

        var validationError = GetMatchingRequestError(request);
        if (validationError is not null)
        {
            return BadRequest(validationError);
        }

        Exercise createdExercise;
        try
        {
            createdExercise = _exerciseService.CreateMatching(request, authorId);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(exception.Message);
        }

        var response = new
        {
            createdExercise.Id,
            createdExercise.Text,
            createdExercise.CompetencyId,
            createdExercise.Type
        };

        return CreatedAtAction(nameof(GetExercisesById), new { id = createdExercise.Id }, response);
    }

    [Authorize(Roles = nameof(UserRole.Teacher))]
    [HttpGet("{id:int}/matching")]
    public IActionResult GetMatchingForEdit(int id)
    {
        var exercise = FindOwnExercise(id, includePairs: true);
        if (exercise is null || exercise.Type != ExerciseType.Matching)
        {
            return NotFound();
        }

        return Ok(new
        {
            exercise.Id,
            exercise.Text,
            exercise.CompetencyId,
            exercise.Type,
            Pairs = exercise.Pairs.Select(pair => new { pair.Term, pair.Definition }).ToList()
        });
    }

    [Authorize(Roles = nameof(UserRole.Teacher))]
    [HttpPut("{id:int}/matching")]
    public IActionResult UpdateMatching(int id, [FromBody] CreateMatchingRequest request)
    {
        var exercise = FindOwnExercise(id, includePairs: true);
        if (exercise is null || exercise.Type != ExerciseType.Matching)
        {
            return NotFound();
        }

        var validationError = GetMatchingRequestError(request);
        if (validationError is not null)
        {
            return BadRequest(validationError);
        }

        try
        {
            _exerciseService.UpdateMatching(exercise, request);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(exception.Message);
        }

        return NoContent();
    }

    private string? GetMatchingRequestError(CreateMatchingRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
        {
            return "Текст упражнения не должен быть пустым.";
        }

        if (!_exerciseService.CompetencyExists(request.CompetencyId))
        {
            return "Компетенция с таким номером не найдена.";
        }

        if (request.Pairs is null || request.Pairs.Count == 0)
        {
            return "Добавь хотя бы одну пару.";
        }

        return request.Pairs.Any(pair => pair is null) ? "В списке пар есть пустая запись." : null;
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
        if (!_exerciseService.CompetencyExists(request.CompetencyId))
        {
            return BadRequest("Компетенция с таким номером не найдена");
        }

        _exerciseService.UpdateGapFill(foundExercise, request);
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
        _exerciseService.DeleteExercise(foundExercise);
        return NoContent();
    }

    [Authorize(Roles = nameof(UserRole.Student))]
    [HttpPost("{id:int}/answers")]

    public ActionResult<object> SubmitGapFillAnswer(int id, [FromBody] SubmitGapFillAnswerRequest request)
    {
        var foundExercise = _exerciseService.GetExerciseWithPairs(id, null);
        if (foundExercise == null)
        {
            return NotFound();
        }
        if (foundExercise.Type != ExerciseType.GapFill)
        {
            return BadRequest("Не тот тип упражнения");
        }
        bool isCorrect = foundExercise.CheckGapFillAnswer(request.Answer);
        return Ok(new { isCorrect, score = isCorrect ? 1 : 0 });

    }


    [Authorize(Roles = nameof(UserRole.Student))]
    [HttpPost("{id:int}/matching-answers")]
    public ActionResult<object> SubmitMatchingAnswer(
    int id, [FromBody] SubmitMatchingAnswerRequest request)
    {
        var foundExercise = _exerciseService.GetExerciseWithPairs(id, null);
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



    private Exercise? FindOwnExercise(int id, bool includePairs = false)
    {
        if (!int.TryParse(User.FindFirst("sub")?.Value, out var authorId))
        {
            return null;
        }

        return _exerciseService.FindOwnExercise(id, authorId, includePairs);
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

        _exerciseService.PublishExercise(exercise);

        return NoContent();
    }

    [HttpGet("/api/reports/published-exercises")]
    public IActionResult GetPublishedExercises()
    {
        return Ok(_reportService.GetPublishedExercises());
    }

    [HttpGet("/api/reports/competency-counts")]
    public IActionResult GetCompetencyCounts()
    {
        return Ok(_reportService.GetCompetencyCounts());
    }
    [HttpGet("/api/reports/teachers/{teacherId:int}/exercises")]

    public IActionResult GetTeacherExercises(int teacherId)
    {
        var canSeeDrafts = User.IsInRole(nameof(UserRole.Teacher))
            && int.TryParse(User.FindFirst("sub")?.Value, out var viewerId)
            && viewerId == teacherId;

        return Ok(_reportService.GetTeacherExercises(teacherId, canSeeDrafts));
    }

}
