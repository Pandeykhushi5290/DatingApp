using DatingApp.Data;
using DatingApp.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DatingApp.Controllers
{
 
    public class MembersController(AppDbContext context) : BaseApiController
    {
        [HttpGet]
        public async  Task<ActionResult<IReadOnlyList<AppUser>>> GetMember()
        {
            var member =  await context.Users.ToListAsync();
            return member;
        }
        [Authorize]

        [HttpGet("{id}")]

        public async  Task<ActionResult<AppUser>> GetMember(string id)
        {
            var member = await context.Users.FindAsync(id);

            if (member == null) return NotFound();
            return member;
        }

    }
}
