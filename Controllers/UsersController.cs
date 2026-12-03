using EnglishSandbox.Models;
using Microsoft.AspNetCore.Mvc;
using EnglishSandbox.Data;
using Microsoft.AspNetCore.Authorization;

namespace EnglishSandbox.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly EnglishSandboxContext _context;

        public UsersController(EnglishSandboxContext context)
        {
            _context = context;
        }
        [HttpGet("{id:int}")]
        public ActionResult<User> GetById(int id)
        {
           var foundUser = _context.Users.FirstOrDefault(user => user.Id == id);
            if (foundUser == null)
            {
                return NotFound();
            }
            return foundUser;

        }
        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpPost("{id:int}/promote-to-teacher")]
        public IActionResult PromoteToTeacher(int id)
        {
            var user = _context.Users.FirstOrDefault(item => item.Id == id);

            if (user == null)
            {
                return NotFound("Пользователь не найден.");
            }

            if (user.Role != UserRole.Student)
            {
                return Conflict("Назначить преподавателем можно только ученика.");
            }

            user.PromoteToTeacher();
            _context.SaveChanges();

            return NoContent();
        }
    }
}
