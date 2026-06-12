using DatingApp.DTOs;
using DatingApp.Entities;
using DatingApp.Interfaces;
using DatingApp.Services;

namespace DatingApp.Extensions
{
    public static class AppUserExtension
    {
        public static UserDto ToDto(this AppUser user,ITokenService tokenService)
        {
            return new UserDto { Id = user.Id, Email = user.Email, DisplayName = user.DisplayName, Token = tokenservice.CreateToken(user) };

        }
    }
}
