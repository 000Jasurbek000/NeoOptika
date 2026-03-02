namespace Neo_Sites.Models
{
    public class ProfileOrderDto
    {
        public int Id { get; set; }
        public string? Model { get; set; }
        public int OrderId { get; set; }
        public string? Dioptriya { get; set; }
        public int Miqdor { get; set; }
        public decimal Narx { get; set; }
        public string? Izoh { get; set; }
        public string? Category { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
