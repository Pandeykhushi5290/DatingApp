using DatingApp.Data;
using DatingApp.DTOs;
using DatingApp.Entities;
using DatingApp.Extensions;
using DatingApp.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace DatingApp.Controllers
{
    public class AccountController(AppDbContext context,ITokenService tokenservice):BaseApiController
    {
        [HttpPost]
        [Route("register")]

        public async Task<ActionResult<AppUser>> Register(RegisterDTO registerdto)
        {
            if(await EmailExists(registerdto.Email)) return BadRequest("Email Taken");
            using var hmac = new HMACSHA512();
            var user = new AppUser
            {
                DisplayName = registerdto.DisplayName,
                Email = registerdto.Email,
                PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(registerdto.Password)),
                PasswordSalt = hmac.Key
            };


            context.Users.Add(user);
            await context.SaveChangesAsync();

            return user;
        }
        [HttpPost]
        [Route("login")]

        public async Task<ActionResult<UserDto>> Login([FromQuery]LoginDto logindto)
        {
            var user = await context.Users.SingleOrDefaultAsync(t => t.Email.ToLower() == logindto.Email.ToLower());
            if (user == null) return Unauthorized("Invalid Email Address");

            using var hmac = new HMACSHA512(user.PasswordSalt);

            var computehash = hmac.ComputeHash(Encoding.UTF8.GetBytes(logindto.Password));

            for(var i=0; i<computehash.Length; i++) 
            {
                if (computehash[i] != user.PasswordHash[i]) return Unauthorized("Invalid Password");
            }

            return user.ToDto(tokenservice);
        
        }
        private async Task<bool> EmailExists(string email)
        {
            return await context.Users.AnyAsync(t=>t.Email.ToLower() == email.ToLower());
        }
    }
}
