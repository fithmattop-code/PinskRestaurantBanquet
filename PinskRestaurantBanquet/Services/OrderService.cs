using PinskRestaurantBanquet.Models;

namespace PinskRestaurantBanquet.Services;

public class OrderService
{
    // Процент сервисного сбора (например, 10%)
    private const decimal ServiceFeePercentage = 0.10m;

    // Метод расчета итоговой суммы с учетом сбора
    public decimal CalculateFinalTotal(Order order)
    {
        if (order == null) throw new ArgumentNullException(nameof(order));

        // Получаем базовую сумму без сбора (этот метод мы писали в классе Order)
        decimal subtotal = order.GetSubtotal();

        // Вычисляем сервисный сбор
        decimal serviceFee = subtotal * ServiceFeePercentage;

        // Возвращаем итоговую сумму
        return subtotal + serviceFee;
    }

    // Метод для получения суммы сервисного сбора (чтобы вывести в чеке отдельной строкой)
    public decimal GetServiceFee(Order order)
    {
        return order.GetSubtotal() * ServiceFeePercentage;
    }
}