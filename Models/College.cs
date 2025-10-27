using System.ComponentModel.DataAnnotations;

namespace Esports_CMS.Models
{
    public class College
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? LogoPath { get; set; }
    }
}
