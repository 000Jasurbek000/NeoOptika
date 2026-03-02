using Microsoft.EntityFrameworkCore;

namespace Neo_Sites.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Users> Users { get; set; }
        public DbSet<Rangli> Rangli { get; set; }
        public DbSet<Rangsiz> Rangsiz { get; set; }
        public DbSet<Kapliya> Kapliyalar { get; set; }
        public DbSet<Aksessuar> Aksessuar { get; set; }
        public DbSet<Oprava> Opravalar { get; set; }
        public DbSet<Antikompyuter> Antikompyuter { get; set; }
        public DbSet<Gatoviy> Gatoviy { get; set; }
        public DbSet<Order> Orders { get; set; }

        // Yangi arxiv jadvallari
        public DbSet<Archive> Archives { get; set; }
        public DbSet<ArchiveItem> ArchiveItems { get; set; }

        public DbSet<FeedBack> Feedbacks { get; set; }

        public DbSet<TelegramChat> TelegramChats { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Archive va ArchiveItem orasidagi relation aniq belgilash
            modelBuilder.Entity<ArchiveItem>()
                .HasOne(ai => ai.Archive)          // ArchiveItem ning Archive propertysi
                .WithMany(a => a.Items)           // Archive ning Items kolleksiyasi
                .HasForeignKey(ai => ai.ArchiveId) // foreign key aniq belgilanadi
                .OnDelete(DeleteBehavior.Cascade);
        }

    }
}
