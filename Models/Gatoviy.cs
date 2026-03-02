using System.ComponentModel.DataAnnotations;

namespace Neo_Sites.Models
{
    public class Gatoviy
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public decimal? Narx { get; set; }
        public string? Nomi { get; set; }
        public string? Dioptriya { get; set; }
        public int Miqdor { get; set; }
        public string? Izoh { get; set; }
        public string Filial { get; set; } = "-";
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string Category { get; set; } = "Готовые";
    }
}
