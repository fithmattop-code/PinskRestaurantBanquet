namespace PinskRestaurantBanquet.Models;

public class OrderItem
{
    public string MenuItemName => MenuItem.Name;
    // Сама позиция меню (блюдо или услуга)

    public required MenuItem MenuItem { get; set; }

    // Количество порций/услуг с защитой от отрицательных значений
    private int _quantity;
    public int Quantity
    {
        get => _quantity;
        set
        {
            if (value <= 0) throw new ArgumentException("Количество должно быть больше нуля.");
            _quantity = value;
        }
    }

    // Вычисляемое свойство: общая стоимость этой позиции (Цена * Количество)
    // Это также часть бизнес-логики
    public decimal TotalPrice => MenuItem.Price * Quantity;
    
}