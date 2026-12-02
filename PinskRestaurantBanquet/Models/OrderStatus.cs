namespace PinskRestaurantBanquet.Models;

// Перечисление для статуса заказа
public enum OrderStatus
{
    New,        // Новый
    Confirmed,  // Подтвержден
    Completed,  // Выполнен
    Cancelled   // Отменен
}