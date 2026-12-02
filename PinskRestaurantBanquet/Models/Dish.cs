namespace PinskRestaurantBanquet.Models;

// Наследование от MenuItem
public class Dish : MenuItem
{
    // Вес порции или объем напитка (например, "250 г" или "0.5 л")
    public string WeightOrVolume { get; set; } = string.Empty;

    // Категория блюда (Салат, Горячее, Десерт, Напиток)
    public string Category { get; set; } = string.Empty;

    // Реализация абстрактного метода из базового класса
    public override string GetItemType()
    {
        return "Блюдо";
    }
}