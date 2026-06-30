using Microsoft.AspNetCore.Identity;

namespace LtnSolution.Domain.Entities
{
    public class AppRole : IdentityRole
    {
        public string? Description { get; set; }
        
        public AppRole() : base() { }
        public AppRole(string roleName) : base(roleName) { }
    }
}
