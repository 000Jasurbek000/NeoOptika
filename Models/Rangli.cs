using System.ComponentModel.DataAnnotations;

namespace Neo_Sites.Models
{
    public class Rangli
    {
        public int Id { get; set; }
        public string? Rasm { get; set; }
        public int OrderId { get; set; }
        public string UserId { get; set; } = string.Empty;
        [Required]
        public string Nomi { get; set; } = string.Empty;
        public string? Turi { get; set; }  // rang turi
        public decimal? Dioptriya { get; set; }
        public int Miqdor { get; set; }
        public decimal? Narx { get; set; }
        public string? Izoh { get; set; }

        public string Category { get; set; } = "Цветная линза";
    }
}
