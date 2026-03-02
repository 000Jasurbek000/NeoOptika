using System.ComponentModel.DataAnnotations;

namespace Neo_Sites.Models
{
    public class Oprava
    {
        public int Id { get; set; }
        public string? Rasm { get; set; }
        public int OrderId { get; set; }
        public string UserId { get; set; } = string.Empty;
        [Required]
        public string Nomi { get; set; } = string.Empty;
        public string? Turi { get; set; } = string.Empty;  // ayol/erkak/aralash
        public string? Dioptriya { get; set; }
        public int Miqdor { get; set; }
        public decimal? Narx { get; set; }
        public string? Izoh { get; set; }


        public string Category { get; set; } = "Оправа";
    }
}
