using System.ComponentModel.DataAnnotations;

namespace Sporty.Domain.Entities;

public class Role
{
    public int RoleId { get; set; }
    [Required]
    public required string Name { get; set; }


    // Navigation property for users
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}