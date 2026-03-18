using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace mvc.Models
{
    public class ApplicationUser : IdentityUser
    {
        public ICollection<Samochod>? Samochody { get; set; }

        [NotMapped]

        public IList<string> RoleNames { get; set; } = null!;
    }
}