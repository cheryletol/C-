using System.ComponentModel.DataAnnotations;

namespace DocumentManagement.Features.Data.Models
{
    public class DocumentType
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Description { get; set; }
    }
}
