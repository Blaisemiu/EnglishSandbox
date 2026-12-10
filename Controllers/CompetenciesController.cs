using Microsoft.AspNetCore.Mvc;
using EnglishSandbox.Services;
using EnglishSandbox.Models;
using EnglishSandbox.Dtos;
using Microsoft.AspNetCore.Authorization;

namespace EnglishSandbox.Controllers
{
    [ApiController]
    [Route("api/competencies")]
    public class CompetenciesController: ControllerBase
    {
        private readonly CompetencyService _competencyService;

        public CompetenciesController(CompetencyService competencyService)
        {
            _competencyService = competencyService;
        }

        [HttpGet]
        public List<Competency> GetAll()
        {
            return _competencyService.GetAll();
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpPost]
        public IActionResult Create([FromBody] CreateCompetencyRequest request)
        {
            var competency = _competencyService.Create(request.Name, request.Description);
            return StatusCode(StatusCodes.Status201Created, competency);
        }
    }
}
