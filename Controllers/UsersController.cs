using EnglishSandbox.Models;
using Microsoft.AspNetCore.Mvc;
using EnglishSandbox.Services;
using Microsoft.AspNetCore.Authorization;

namespace EnglishSandbox.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly UserService _userService;

        public UsersController(UserService userService)
        {
            _userService = userService;
        }
        [HttpGet("{id:int}")]
        public ActionResult<User> GetById(int id)
        {
           var foundUser = _userService.GetById(id);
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
            var user = _userService.GetById(id);

            if (user == null)
            {
                return NotFound("Пользователь не найден.");
            }

            if (user.Role != UserRole.Student)
            {
                return Conflict("Назначить преподавателем можно только ученика.");
            }

            _userService.PromoteToTeacher(user);
            return NoContent();
        }
    }
}
