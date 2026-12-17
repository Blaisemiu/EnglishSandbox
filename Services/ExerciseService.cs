using EnglishSandbox.Data;
using EnglishSandbox.Models;
using Microsoft.EntityFrameworkCore;
using EnglishSandbox.Dtos;


namespace EnglishSandbox.Services

{
    public class ExerciseService
    {
        private readonly EnglishSandboxContext _context;
        public ExerciseService(EnglishSandboxContext context)
        {
            _context = context;
        }
        public Exercise? GetExerciseWithPairs(int id, int? draftAuthorId)
        {
            return _context.Exercises
                .Where(exercise => exercise.IsPublished
    || (draftAuthorId.HasValue && exercise.AuthorId == draftAuthorId))
    .Include(exercise => exercise.Pairs)
    .FirstOrDefault(exercise => exercise.Id == id);
        }

        public IEnumerable<object> GetAllExercises(int? draftAuthorId)
        {
            
            var result = _context.Exercises
                .Where(exercise => exercise.IsPublished
    || (draftAuthorId.HasValue && exercise.AuthorId == draftAuthorId))
                .Select(exercise => new { exercise.Id, exercise.Text, exercise.CompetencyId, exercise.Type })
                .ToList();
            return result;

        }

        public bool CompetencyExists(int id)
        {
            return _context.Competencies.Any(competency => competency.Id == id);
        }
        public Exercise CreateGapFill(CreateGapFillRequest request, int authorId)
        {
            var createdExercise = new Exercise(0, request.Text, request.CompetencyId, ExerciseType.GapFill)
            {
                AuthorId = authorId
            };
            createdExercise.SetCorrectAnswer(request.CorrectAnswer);

            _context.Exercises.Add(createdExercise);
            _context.SaveChanges();

            return createdExercise;
        }

        public Exercise CreateMatching(CreateMatchingRequest request, int authorId)
        {
            var createdExercise = new Exercise(
                0, request.Text, request.CompetencyId, ExerciseType.Matching);
            createdExercise.AuthorId = authorId;

            foreach (MatchingPairRequest pair in request.Pairs)
            {
                createdExercise.AddMatchingPair(pair.Term, pair.Definition);
            }

            _context.Exercises.Add(createdExercise);
            _context.SaveChanges();

            return createdExercise;
        }

        public void UpdateGapFill(Exercise exercise, CreateGapFillRequest request)
        {
            exercise.Text = request.Text;
            exercise.CompetencyId = request.CompetencyId;
            exercise.SetCorrectAnswer(request.CorrectAnswer);
            _context.SaveChanges();
        }

        public void UpdateMatching(Exercise exercise, CreateMatchingRequest request)
        {
            exercise.ReplaceMatchingPairs(request.Pairs.Select(pair => (pair.Term, pair.Definition)));
            exercise.Text = request.Text;
            exercise.CompetencyId = request.CompetencyId;
            _context.SaveChanges();
        }

        public Exercise? FindOwnExercise(int id, int authorId, bool includePairs = false)
        {
            var query = _context.Exercises.Where(exercise =>
                exercise.Id == id && exercise.AuthorId == authorId);
            if (includePairs)
            {
                query = query.Include(exercise => exercise.Pairs);
            }

            return query.FirstOrDefault();
        }

        public void DeleteExercise(Exercise exercise)
        {
            _context.Exercises.Remove(exercise);
            _context.SaveChanges();
        }

        public void PublishExercise(Exercise exercise)
        {
            exercise.IsPublished = true;
            _context.SaveChanges();
        }
    }
}
