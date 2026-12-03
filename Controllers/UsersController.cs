using EnglishSandbox.Models;
using Microsoft.AspNetCore.Mvc;
using EnglishSandbox.Data;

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
    }
}
