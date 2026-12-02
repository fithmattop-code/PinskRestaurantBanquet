namespace PinskRestaurantBanquet.Models;

public class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();

    // Привязка к клиенту
    public required Client Client { get; set; }

    // Дата и время проведения банкета
    public DateTime BanquetDate { get; set; }

    // Количество гостей
    private int _guestCount;
    public int GuestCount
    {
        get => _guestCount;
        set
        {
            if (value <= 0) throw new ArgumentException("Количество гостей должно быть больше нуля.");
            _guestCount = value;
        }
    }

    // Список выбранных блюд и услуг
    public List<OrderItem> Items { get; set; } = new();

    // Статус заказа
    public OrderStatus Status { get; set; } = OrderStatus.New;

    // Метод для добавления позиции в заказ (Инкапсуляция логики)
    public void AddItem(MenuItem item, int quantity)
    {
        var existingItem = Items.FirstOrDefault(i => i.MenuItem.Id == item.Id);
        if (existingItem != null)
        {
            // Если блюдо уже есть, просто увеличиваем количество
            existingItem.Quantity += quantity;
        }
        else
        {
            // Иначе создаем новую позицию
            Items.Add(new OrderItem { MenuItem = item, Quantity = quantity });
        }
    }

    // Подсчет итоговой суммы без учета скидок/сборов
    public decimal GetSubtotal()
    {
        return Items.Sum(item => item.TotalPrice);
    }
}