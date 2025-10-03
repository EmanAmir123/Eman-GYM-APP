using System.ComponentModel.DataAnnotations;

namespace EmanApp.Models
{
    public class Member
    {
        public int Id { get; set; }

        [Required, MinLength(3, ErrorMessage = "Name must be at least 3 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required, Range(16, 120, ErrorMessage = "Age must be 16 or older.")]
        public int Age { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, RegularExpression(@"^\D*(\d\D*){10,}$", ErrorMessage = "Phone must contain at least 10 digits.")]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public MembershipType MembershipType { get; set; }

        public int? YearlyDiscount { get; set; }
    }
}
