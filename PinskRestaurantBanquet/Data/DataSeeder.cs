using PinskRestaurantBanquet.Models;

namespace PinskRestaurantBanquet.Data;

public static class DataSeeder
{
    // Метод проверяет, есть ли блюда. Если нет — заполняет базу тестовыми данными
    public static void SeedData()
    {
        if (!AppData.DishRepository.GetAll().Any())
        {
            var dishes = new List<Dish>
            {
                new Dish { Name = "Салат Цезарь", Price = 18.50m, Category = "Салаты", WeightOrVolume = "220 г" },
                new Dish { Name = "Оливье с колбасой", Price = 12.00m, Category = "Салаты", WeightOrVolume = "200 г" },
                new Dish { Name = "Стейк из говядины", Price = 45.00m, Category = "Горячее", WeightOrVolume = "300 г" },
                new Dish { Name = "Картофель по-деревенски", Price = 8.50m, Category = "Гарниры", WeightOrVolume = "150 г" },
                new Dish { Name = "Вино красное (бутылка)", Price = 35.00m, Category = "Напитки", WeightOrVolume = "0.75 л" }
            };

            foreach (var dish in dishes)
            {
                AppData.DishRepository.Add(dish);
            }
            AppData.DishRepository.SaveToFile();
        }

        if (!AppData.ServiceRepository.GetAll().Any())
        {
            var services = new List<ServiceItem>
            {
                new ServiceItem { Name = "Аренда банкетного зала", Price = 200.00m, Description = "До 30 человек" },
                new ServiceItem { Name = "Услуги ведущего", Price = 150.00m, Description = "На весь вечер" }
            };

            foreach (var service in services)
            {
                AppData.ServiceRepository.Add(service);
            }
            AppData.ServiceRepository.SaveToFile();
        }
    }
}