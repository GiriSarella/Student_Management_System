using Microsoft.AspNetCore.Identity;

namespace Student_Management_System.Services
{
    public interface ITokenRepository
    {
       public string CreateJWTToken(IdentityUser user, List<string> roles);
    }
}
