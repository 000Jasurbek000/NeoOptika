using System.ComponentModel.DataAnnotations;

namespace Neo_Sites.Models
{
    public class Aksessuar
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string? Rasm { get; set; }
        [Required]
        public string Nomi { get; set; } = string.Empty;
        public string? Turi { get; set; } = string.Empty; // kategoriya
        public string? Dioptriya { get; set; }
        public int Miqdor { get; set; }
        public decimal? Narx { get; set; }
        public string? Izoh { get; set; }

        public string Category { get; set; } = "Аксессуар";
    }
}
