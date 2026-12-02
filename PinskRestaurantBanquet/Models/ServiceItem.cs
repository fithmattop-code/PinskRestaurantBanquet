namespace PinskRestaurantBanquet.Models;

// Также наследуется от MenuItem, демонстрируя полиморфизм
public class ServiceItem : MenuItem
{
    // Описание услуги (например, "Аренда банкетного зала", "Услуги ведущего")
    public string Description { get; set; } = string.Empty;

    public override string GetItemType()
    {
        return "Услуга";
    }
}