using System.Text.Json.Serialization;


namespace PinskRestaurantBanquet.Models;

// Указываем JSON-сериализатору, какие есть наследники
[JsonDerivedType(typeof(Dish), typeDiscriminator: "dish")]
[JsonDerivedType(typeof(ServiceItem), typeDiscriminator: "service")]

// Абстрактный класс, который нельзя создать напрямую. 
// Он служит основой для всех позиций, которые можно добавить в заказ.
public abstract class MenuItem
{
    // Уникальный идентификатор (GUID), чтобы различать объекты
    public Guid Id { get; set; } = Guid.NewGuid();

    // Название позиции
    public required string Name { get; set; }

    // Цена с защитой от отрицательных значений (Инкапсуляция)
    private decimal _price;
    public decimal Price
    {
        get => _price;
        set
        {
            if (value < 0) throw new ArgumentException("Цена не может быть отрицательной.");
            _price = value;
        }
    }

    // Абстрактный метод, который заставит наследников реализовать свой тип (Полиморфизм)
    public abstract string GetItemType();
}