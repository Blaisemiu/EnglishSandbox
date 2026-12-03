using Microsoft.AspNetCore.Mvc;
using EnglishSandbox.Data;
using EnglishSandbox.Models;

namespace EnglishSandbox.Controllers
{
    [ApiController]
    [Route("api/competencies")]
    public class CompetenciesController: ControllerBase
    {
        private readonly EnglishSandboxContext _context;

        public CompetenciesController(EnglishSandboxContext context)
        {
            _context = context;
        }

        [HttpGet]
        public List<Competency> GetAll()
        {
            return _context.Competencies.OrderBy(competency => competency.Id).ToList();
        }
    }
}
