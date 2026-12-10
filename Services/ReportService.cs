using EnglishSandbox.Data;
using EnglishSandbox.Models;

namespace EnglishSandbox.Services
{
    public class ReportService
    {
        private readonly EnglishSandboxContext _context;
        public ReportService(EnglishSandboxContext context)
        {
            _context = context;
        }

        public IEnumerable<object> GetPublishedExercises()
        {
            return _context.Exercises
                .Where(exercise => exercise.IsPublished)
                .Join(
                    _context.Users,
                    exercise => exercise.AuthorId,
                    author => (int?)author.Id,
                    (exercise, author) => new { exercise, author })
                .Join(
                    _context.Competencies,
                    item => item.exercise.CompetencyId,
                    competency => competency.Id,
                    (item, competency) => new
                    {
                        item.exercise.Id,
                        item.exercise.Text,
                        AuthorLogin = item.author.Login,
                        CompetencyName = competency.Name
                    })
                .ToList();
        }

        public IEnumerable<object> GetCompetencyCounts()
        {
            return _context.Competencies
                .Select(competency => new
                {
                    competency.Id,
                    competency.Name,
                    PublishedCount = _context.Exercises.Count(exercise =>
                        exercise.CompetencyId == competency.Id && exercise.IsPublished)
                })
                .ToList();
        }

        public IEnumerable<object> GetTeacherExercises(int teacherId, bool canSeeDrafts)
        {
            return _context.Exercises
                .Where(exercise => exercise.AuthorId == teacherId
                    && (exercise.IsPublished || canSeeDrafts))
                .Join(
                    _context.Competencies,
                    exercise => exercise.CompetencyId,
                    competency => competency.Id,
                    (exercise, competency) => new
                    {
                        exercise.Id,
                        exercise.Text,
                        exercise.IsPublished,
                        CompetencyName = competency.Name
                    })
                .ToList();
        }
    }
}
