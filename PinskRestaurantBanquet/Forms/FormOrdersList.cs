using PinskRestaurantBanquet.Data;
using PinskRestaurantBanquet.Models;
using PinskRestaurantBanquet.Services;
using System.Text;

namespace PinskRestaurantBanquet.Forms;

public partial class FormOrdersList : Form
{
    private List<Order> _allOrders;
    private OrderService _orderService;

    public FormOrdersList()
    {
        InitializeComponent();
        _orderService = new OrderService();
        _allOrders = AppData.OrderRepository.GetAll();

        // Привязываем события
        btnSearch.Click += btnSearch_Click;
        btnReset.Click += btnReset_Click;
        cmbSort.SelectedIndexChanged += cmbSort_SelectedIndexChanged;
        btnExportReceipt.Click += btnExportReceipt_Click;
        btnDeleteOrder.Click += btnDeleteOrder_Click;

        // По умолчанию выберем первую сортировку
        cmbSort.SelectedIndex = 0;

        UpdateGrid(_allOrders);
    }

    private void UpdateGrid(List<Order> orders)
    {
        // Чтобы таблица не падала, используем анонимный тип для отображения данных
        var displayList = orders.Select(o => new
        {
            Id = o.Id,
            Клиент = o.Client.FullName,
            Телефон = o.Client.PhoneNumber,
            ДатаБанкета = o.BanquetDate.ToString("dd.MM.yyyy HH:mm"),
            Гостей = o.GuestCount,
            СуммаСбора = _orderService.CalculateFinalTotal(o),
            Статус = o.Status.ToString()
        }).ToList();

        dgvOrders.DataSource = null;
        dgvOrders.DataSource = displayList;

        if (dgvOrders.Columns["Id"] != null) dgvOrders.Columns["Id"].Visible = false;
        if (dgvOrders.Columns["СуммаСбора"] != null) dgvOrders.Columns["СуммаСбора"].HeaderText = "Итого (BYN)";
    }

    private void btnSearch_Click(object sender, EventArgs e)
    {
        var query = _allOrders.AsQueryable();

        // 1. Поиск по ФИО
        if (!string.IsNullOrWhiteSpace(txtSearchName.Text))
            query = query.Where(o => o.Client.FullName.Contains(txtSearchName.Text, StringComparison.OrdinalIgnoreCase));

        // 2. Поиск по телефону
        if (!string.IsNullOrWhiteSpace(txtSearchPhone.Text))
            query = query.Where(o => o.Client.PhoneNumber.Contains(txtSearchPhone.Text));

        // 3. Поиск по дате (если стоит галочка)
        if (dtpSearchDate.Checked)
            query = query.Where(o => o.BanquetDate.Date == dtpSearchDate.Value.Date);

        UpdateGrid(query.ToList());
    }

    private void btnReset_Click(object sender, EventArgs e)
    {
        txtSearchName.Clear();
        txtSearchPhone.Clear();
        dtpSearchDate.Checked = false;
        UpdateGrid(_allOrders);
    }

    private void cmbSort_SelectedIndexChanged(object sender, EventArgs e)
    {
        var currentList = (dgvOrders.DataSource as IEnumerable<dynamic>)?.Select(x => (Guid)x.Id).ToList();
        if (currentList == null) return;

        // Берем текущие отфильтрованные заказы и сортируем их
        var ordersToSort = _allOrders.Where(o => currentList.Contains(o.Id)).ToList();

        switch (cmbSort.SelectedIndex)
        {
            case 0: // По дате (сначала новые)
                ordersToSort = ordersToSort.OrderByDescending(o => o.BanquetDate).ToList();
                break;
            case 1: // По дате (сначала старые)
                ordersToSort = ordersToSort.OrderBy(o => o.BanquetDate).ToList();
                break;
            case 2: // По сумме (убывание)
                ordersToSort = ordersToSort.OrderByDescending(o => _orderService.CalculateFinalTotal(o)).ToList();
                break;
            case 3: // По сумме (возрастание)
                ordersToSort = ordersToSort.OrderBy(o => _orderService.CalculateFinalTotal(o)).ToList();
                break;
        }
        UpdateGrid(ordersToSort);
    }

    private void btnDeleteOrder_Click(object sender, EventArgs e)
    {
        if (dgvOrders.CurrentRow == null) return;

        // Получаем Id выбранного заказа
        Guid orderId = (Guid)dgvOrders.CurrentRow.Cells["Id"].Value;
        var order = _allOrders.FirstOrDefault(o => o.Id == orderId);

        if (order != null)
        {
            // Подтверждение необратимого действия (требование методички)
            var result = MessageBox.Show($"Вы действительно хотите удалить заказ клиента {order.Client.FullName}?",
                                         "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                AppData.OrderRepository.Delete(order.Id);
                _allOrders.Remove(order);
                UpdateGrid(_allOrders);
                MessageBox.Show("Заказ успешно удален.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }

    private void btnExportReceipt_Click(object sender, EventArgs e)
    {
        if (dgvOrders.CurrentRow == null)
        {
            MessageBox.Show("Выберите заказ из таблицы для формирования чека.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Guid orderId = (Guid)dgvOrders.CurrentRow.Cells["Id"].Value;
        var order = _allOrders.FirstOrDefault(o => o.Id == orderId);

        if (order != null)
        {
            // Формируем текст чека (Выполнение требования методички: сохранение в текстовый файл)
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=========================================");
            sb.AppendLine("       РЕСТОРАН \"ПИНСК\" (БАНКЕТНЫЙ ЗАЛ)     ");
            sb.AppendLine("=========================================");
            sb.AppendLine($"Клиент: {order.Client.FullName}");
            sb.AppendLine($"Телефон: {order.Client.PhoneNumber}");
            sb.AppendLine($"Дата банкета: {order.BanquetDate:dd.MM.yyyy HH:mm}");
            sb.AppendLine($"Количество гостей: {order.GuestCount}");
            sb.AppendLine("-----------------------------------------");
            sb.AppendLine("Состав заказа:");

            foreach (var item in order.Items)
            {
                // Добавляем :F2 для форматирования до 2 знаков
                sb.AppendLine($"{item.MenuItem.Name} x {item.Quantity} шт. = {item.TotalPrice:F2} BYN");
            }

            sb.AppendLine("-----------------------------------------");
            // Также применяем :F2 ко всем суммам
            sb.AppendLine($"Сумма без сбора: {order.GetSubtotal():F2} BYN");
            sb.AppendLine($"Сервисный сбор (10%): {_orderService.GetServiceFee(order):F2} BYN");
            sb.AppendLine($"ИТОГО К ОПЛАТЕ: {_orderService.CalculateFinalTotal(order):F2} BYN");
            sb.AppendLine("=========================================");
            sb.AppendLine("     Спасибо за выбор нашего ресторана!    ");

            // Сохраняем в файл
            string fileName = $"Чек_Заказ_{order.Client.FullName.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";


            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Receipts", fileName);
            try
            {
                File.WriteAllText(filePath, sb.ToString());
                MessageBox.Show($"Чек успешно сохранен в файл:\n{filePath}", "Экспорт завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Открываем блокнот с чеком (по желанию)
                System.Diagnostics.Process.Start("notepad.exe", filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении файла: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}