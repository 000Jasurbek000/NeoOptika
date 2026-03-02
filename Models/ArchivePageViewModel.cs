namespace Neo_Sites.Models
{
    public class ArchivePageViewModel
    {
        public string? FullName { get; set; }
        public string? Branch { get; set; }
        public List<ArchiveOrderDto>? ArchiveOrders { get; set; }
    }
    public class ArchiveOrderDto
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string? Category { get; set; }
        public string? Model { get; set; }
        public string? Dioptriya { get; set; }
        public int Miqdor { get; set; }
        public string? Izoh { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
