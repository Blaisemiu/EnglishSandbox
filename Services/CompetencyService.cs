using EnglishSandbox.Data;
using EnglishSandbox.Models;
using Microsoft.EntityFrameworkCore;

namespace EnglishSandbox.Services
{
    public class CompetencyService
    {
        private readonly EnglishSandboxContext _context;
        public CompetencyService(EnglishSandboxContext context)
        {
            _context = context;
        }

        public List<Competency> GetAll()
        {
            return _context.Competencies.OrderBy(competency => competency.Id)
                .ToList();
        }

        public void EnsureDefaultCompetency()
        {
            if (!_context.Competencies.Any())
            {
                Create("Техническая лексика", null);
                
            }
        }

        public Competency Create(string name, string? description)
        {
            var competency = new Competency(name)
            {
                Description = description?.Trim() ?? string.Empty
            };

            _context.Competencies.Add(competency);
            _context.SaveChanges();

            return competency;
        }
    }
}
