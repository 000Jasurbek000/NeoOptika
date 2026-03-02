namespace Neo_Sites.Models
{
    public class Users
    {
        public int Id { get; set; } // Identity
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty; // Tasodifiy login
        public string Parol { get; set; } = string.Empty;
        public string Role { get; set; } = "User"; // Yangi maydon, default qiymat "User"
    }
}
