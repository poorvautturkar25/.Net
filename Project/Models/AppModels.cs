using System.ComponentModel.DataAnnotations;

namespace CampusLostFound.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        public string Role { get; set; } = "User";
    }

    public class Item
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string Location { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public string Type { get; set; } // "Lost" or "Found"
        public string Status { get; set; } = "Active"; // Active, Resolved
        public int UserId { get; set; }
        public virtual User? User { get; set; }
    }

    public class Claim
    {
        [Key]
        public int Id { get; set; }
        public int ItemId { get; set; }
        public int UserId { get; set; }
        public string Proof { get; set; }
        public string Status { get; set; } = "Pending";
        public virtual Item? Item { get; set; }
        public virtual User? User { get; set; }
    }
}
