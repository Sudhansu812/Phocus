using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Phocus.Models.Entities
{
    [Table("user_t", Schema = "auth")]
    public class User : IdentityUser<Guid>
    {
        [Required, Column("first_name")]
        public string FirstName { get; set; } = string.Empty;

        [Column("last_name")]
        public string LastName { get; set; } = string.Empty;
    }
}
