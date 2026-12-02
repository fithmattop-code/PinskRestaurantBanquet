using PinskRestaurantBanquet.Data;
using PinskRestaurantBanquet.Models;
using PinskRestaurantBanquet.Services;
using System.ComponentModel;

namespace PinskRestaurantBanquet.Forms;

public partial class FormCreateOrder : Form
{
    private Order _currentOrder;
    private OrderService _orderService;

    public FormCreateOrder()
    {
        InitializeComponent();
        _orderService = new OrderService();

        // Создаем новый пустой заказ
        _currentOrder = new Order
        {
            Client = new Client { FullName = "Не указан" },
            BanquetDate = DateTime.Now,
            GuestCount = 1
        };

        LoadMenu();
        UpdateOrderGrid();

        // Привязываем кнопки
        btnAddToOrder.Click += btnAddToOrder_Click;
        btnRemoveFromOrder.Click += btnRemoveFromOrder_Click;
        btnSaveOrder.Click += btnSaveOrder_Click;

        // Обновляем расчеты при изменении даты (чтобы в Order попадала правильная дата)
        dtpBanquetDate.ValueChanged += (s, e) => _currentOrder.BanquetDate = dtpBanquetDate.Value;
    }

    private void LoadMenu()
    {
        dgvMenuDishes.DataSource = AppData.DishRepository.GetAll();
        dgvMenuServices.DataSource = AppData.ServiceRepository.GetAll();

        // Блюда
        if (dgvMenuDishes.Columns["Id"] != null) dgvMenuDishes.Columns["Id"].Visible = false;
        if (dgvMenuDishes.Columns["Name"] != null) dgvMenuDishes.Columns["Name"].HeaderText = "Название";
        if (dgvMenuDishes.Columns["Price"] != null) dgvMenuDishes.Columns["Price"].HeaderText = "Цена";
        if (dgvMenuDishes.Columns["WeightOrVolume"] != null) dgvMenuDishes.Columns["WeightOrVolume"].HeaderText = "Вес/Объем";
        if (dgvMenuDishes.Columns["Category"] != null) dgvMenuDishes.Columns["Category"].HeaderText = "Категория";

    //услуги
        if (dgvMenuServices.Columns["Id"] != null) dgvMenuServices.Columns["Id"].Visible = false;
        if (dgvMenuServices.Columns["Name"] != null) dgvMenuServices.Columns["Name"].HeaderText = "Название";
        if (dgvMenuServices.Columns["Price"] != null) dgvMenuServices.Columns["Price"].HeaderText = "Цена";
        if (dgvMenuServices.Columns["Description"] != null) dgvMenuServices.Columns["Description"].HeaderText = "Описание";
    }

    private void UpdateOrderGrid()
    {
        // Используем BindingList для безопасного обновления таблицы
        var bindingList = new BindingList<OrderItem>(_currentOrder.Items);

        dgvOrderItems.DataSource = null;
        dgvOrderItems.DataSource = bindingList;

        if (dgvOrderItems.Columns["MenuItem"] != null)
        {
            dgvOrderItems.Columns["MenuItem"].Visible = false;
            dgvOrderItems.Columns["MenuItem"].SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        if (dgvOrderItems.Columns["MenuItemName"] != null)
        {
            dgvOrderItems.Columns["MenuItemName"].HeaderText = "Наименование";
            dgvOrderItems.Columns["MenuItemName"].SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        if (dgvOrderItems.Columns["Quantity"] != null)
        {
            dgvOrderItems.Columns["Quantity"].HeaderText = "Кол-во";
            dgvOrderItems.Columns["Quantity"].SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        if (dgvOrderItems.Columns["TotalPrice"] != null)
        {
            dgvOrderItems.Columns["TotalPrice"].HeaderText = "Сумма";
            dgvOrderItems.Columns["TotalPrice"].SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        CalculateTotals();
    }

    private void CalculateTotals()
    {
        decimal subtotal = _currentOrder.GetSubtotal();
        decimal fee = _orderService.GetServiceFee(_currentOrder);
        decimal total = _orderService.CalculateFinalTotal(_currentOrder);

        lblSubtotal.Text = $"Сумма без сбора: {subtotal:F2} BYN";
        lblServiceFee.Text = $"Сервисный сбор (10%): {fee:F2} BYN";
        lblTotal.Text = $"ИТОГО: {total:F2} BYN";
    }

    private void btnAddToOrder_Click(object sender, EventArgs e)
    {
        int quantity = (int)numQuantity.Value;
        PinskRestaurantBanquet.Models.MenuItem selectedItem = null;

        // Смотрим, какая вкладка открыта, и берем выбранное блюдо/услугу
        if (tabControlMenu.SelectedIndex == 0 && dgvMenuDishes.CurrentRow?.DataBoundItem is Dish dish)
        {
            selectedItem = dish;
        }
        else if (tabControlMenu.SelectedIndex == 1 && dgvMenuServices.CurrentRow?.DataBoundItem is ServiceItem service)
        {
            selectedItem = service;
        }

        if (selectedItem == null)
        {
            MessageBox.Show("Выберите блюдо или услугу из таблицы!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _currentOrder.AddItem(selectedItem, quantity);
            UpdateOrderGrid();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnRemoveFromOrder_Click(object sender, EventArgs e)
    {
        if (dgvOrderItems.CurrentRow?.DataBoundItem is OrderItem selectedOrderItem)
        {
            _currentOrder.Items.Remove(selectedOrderItem);
            UpdateOrderGrid();
        }
    }

    private void btnSaveOrder_Click(object sender, EventArgs e)
    {
        // Валидация
        if (string.IsNullOrWhiteSpace(txtClientName.Text))
        {
            MessageBox.Show("Введите ФИО клиента!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_currentOrder.Items.Count == 0)
        {
            MessageBox.Show("Добавьте хотя бы одно блюдо или услугу в заказ!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Заполняем данные клиента и заказа
        _currentOrder.Client.FullName = txtClientName.Text;
        _currentOrder.Client.PhoneNumber = txtClientPhone.Text;
        _currentOrder.BanquetDate = dtpBanquetDate.Value;
        _currentOrder.GuestCount = (int)numGuestCount.Value;

        // Сохраняем в глобальный репозиторий
        AppData.OrderRepository.Add(_currentOrder);
        AppData.OrderRepository.SaveToFile();

        MessageBox.Show($"Заказ успешно оформлен!\nИтоговая сумма: {_orderService.CalculateFinalTotal(_currentOrder):F2} BYN",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

        // Очищаем форму для нового заказа
        _currentOrder = new Order
        {
            Client = new Client { FullName = "Не указан" },
            BanquetDate = DateTime.Now,
            GuestCount = 1
        };

        txtClientName.Clear();
        txtClientPhone.Clear();
        numGuestCount.Value = 1;
        UpdateOrderGrid();
    }


}