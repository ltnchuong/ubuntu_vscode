using Microsoft.AspNetCore.Identity;

namespace LtnSolution.Domain.Entities
{
    public class AppUser : IdentityUser
    {
        public string? FullName { get; set; }
        public DateTime? DateOfBirth { get; set; }
    }
}
