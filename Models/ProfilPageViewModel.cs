namespace Neo_Sites.Models
{
    public class ProfilPageViewModel
    {
        public List<ProfileOrderDto> ProfileOrders { get; set; } = new();
        public List<Order> Orders { get; set; } = new();
    }
}
