using PinskRestaurantBanquet.Models;

namespace PinskRestaurantBanquet.Data;

// Статический класс, доступный из любой точки программы
public static class AppData
{
    // Инициализируем репозитории при первом обращении
    public static JsonRepository<Dish> DishRepository { get; } = new("dishes.json");
    public static JsonRepository<ServiceItem> ServiceRepository { get; } = new("services.json");
    public static JsonRepository<Client> ClientRepository { get; } = new("clients.json");
    public static JsonRepository<Order> OrderRepository { get; } = new("orders.json");

    // Метод для сохранения всех изменений разом
    public static void SaveAll()
    {
        DishRepository.SaveToFile();
        ServiceRepository.SaveToFile();
        ClientRepository.SaveToFile();
        OrderRepository.SaveToFile();
    }
}