using System.ComponentModel.DataAnnotations;
using System.Collections.Generic; // WAJIB: Untuk ICollection

// NAMESPACE DIUBAH menjadi TrainingUTS.Shared.Models (Sesuai nama proyek)
namespace TrainingUTS.Shared.Models
{
    public class Trainer
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Nama Trainer wajib diisi.")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty; // Fixed: Nullability Warning

        [Required(ErrorMessage = "Keahlian Trainer wajib diisi.")]
        public string Skill { get; set; } = string.Empty; // Fixed: Nullability Warning

        [Required(ErrorMessage = "Email Trainer wajib diisi.")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty; // Fixed: Nullability Warning

        // Fixed: Nullability Warning. Menginisialisasi ICollection.
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
