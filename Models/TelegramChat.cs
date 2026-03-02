using System.ComponentModel.DataAnnotations;

namespace Neo_Sites.Models
{
    public class TelegramChat
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "To‘liq ism")]
        public string? FullName { get; set; }

        [Required]
        [Display(Name = "Chat ID")]
        public string? ChatId { get; set; }
    }
}
