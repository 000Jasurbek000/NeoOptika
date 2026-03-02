namespace Neo_Sites.Models
{
    public class Archive
    {
        public int Id { get; set; }
        public string? Filial { get; set; }
        public string? UserFullName { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<ArchiveItem> Items { get; set; } = new();

        // Status ustunlari
        public bool IsPdfDownloaded { get; set; } = false;
        public bool IsTelegramShared { get; set; } = false;
    }


    public class ArchiveItem
    {
        public int Id { get; set; }
        public string? Category { get; set; }
        public string? Model { get; set; }
        public string? Dioptriya { get; set; }
        public int Miqdor { get; set; }
        public string? Izoh { get; set; }
        public int ArchiveId { get; set; }  // foreign key
        public Archive Archive { get; set; } = null!;

    }
}
