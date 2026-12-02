namespace PinskRestaurantBanquet.Models;

public class Client
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string FullName { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
}