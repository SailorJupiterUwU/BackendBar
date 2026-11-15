using Microsoft.AspNetCore.Identity;

namespace BackendBar.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Name { get; set; }

        public int RoleId { get; set; } // Solo si usarás una tabla de Roles propia y no la de Identity
    }
}