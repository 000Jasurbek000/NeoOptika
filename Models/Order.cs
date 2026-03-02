using System.ComponentModel.DataAnnotations;

namespace Neo_Sites.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty; // qaysi foydalanuvchi


        [Required]
        public string Model { get; set; } = string.Empty; // masalan: Oprava yoki Rangli linza
        public int ProductId { get; set; } // bog‘langan mahsulot Id

        public string? Category { get; set; }
        public decimal? Narx { get; set; } // buyurtma narxi

        public string? Dioptriya { get; set; } // + yoki - qiymat

        public int Miqdor { get; set; } // miqdor

        public string? Izoh { get; set; } = "-"; // agar bo‘lsa izoh, bo‘lmasa "-"

        public string Filial { get; set; } = "-"; // qaysi filialdan olingani
        public bool IsSent { get; set; } = false; // yuborilganmi?
        public DateTime CreatedAt { get; set; } = DateTime.Now; // buyurtma vaqti


    }
}
