using PinskRestaurantBanquet.Data;
using PinskRestaurantBanquet.Models;

namespace PinskRestaurantBanquet.Forms;

public partial class FormManageMenu : Form
{
    // Используем обычные списки, чтобы избежать багов с сортировкой
    private List<Dish> _dishes;
    private List<ServiceItem> _services;

    public FormManageMenu()
    {
        InitializeComponent();
        LoadData();

        // Оживляем кнопки
        btnAddDish.Click += btnAddDish_Click;
        btnDeleteDish.Click += btnDeleteDish_Click;
        btnSaveDishes.Click += btnSaveDishes_Click;

        btnAddService.Click += btnAddService_Click;
        btnDeleteService.Click += btnDeleteService_Click;
        btnSaveServices.Click += btnSaveServices_Click;
    }

    private void LoadData()
    {
        // Берем данные из памяти (они уже загружены из файлов при старте)
        _dishes = AppData.DishRepository.GetAll();
        _services = AppData.ServiceRepository.GetAll();

        RefreshGrids();
    }

    // Метод для принудительного обновления таблиц и настройки столбцов
    private void RefreshGrids()
    {
        // --- ТАБЛИЦА БЛЮД ---
        dgvDishes.DataSource = null;
        dgvDishes.DataSource = _dishes;

        if (dgvDishes.Columns["Id"] != null) dgvDishes.Columns["Id"].Visible = false;
        if (dgvDishes.Columns["Name"] != null) dgvDishes.Columns["Name"].HeaderText = "Название";
        if (dgvDishes.Columns["Price"] != null) dgvDishes.Columns["Price"].HeaderText = "Цена (BYN)";
        if (dgvDishes.Columns["Category"] != null) dgvDishes.Columns["Category"].HeaderText = "Категория";
        if (dgvDishes.Columns["WeightOrVolume"] != null) dgvDishes.Columns["WeightOrVolume"].HeaderText = "Вес/Объем";

        // --- ТАБЛИЦА УСЛУГ ---
        dgvServices.DataSource = null;
        dgvServices.DataSource = _services;

        if (dgvServices.Columns["Id"] != null) dgvServices.Columns["Id"].Visible = false;
        if (dgvServices.Columns["Name"] != null) dgvServices.Columns["Name"].HeaderText = "Название";
        if (dgvServices.Columns["Price"] != null) dgvServices.Columns["Price"].HeaderText = "Цена (BYN)";
        if (dgvServices.Columns["Description"] != null) dgvServices.Columns["Description"].HeaderText = "Описание";
    }

    // --- БЛЮДА ---
    private void btnAddDish_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtDishName.Text) || string.IsNullOrWhiteSpace(txtDishPrice.Text))
        {
            MessageBox.Show("Заполните название и цену блюда!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            if (!decimal.TryParse(txtDishPrice.Text, out decimal price))
            {
                throw new FormatException("Цена должна быть числом (например, 15,50)");
            }

            var newDish = new Dish
            {
                Name = txtDishName.Text,
                Price = price,
                Category = txtDishCategory.Text,
                WeightOrVolume = txtDishWeight.Text
            };

            AppData.DishRepository.Add(newDish); // Добавляем в файл (в память)
            RefreshGrids(); // Обновляем таблицу на экране

            txtDishName.Clear();
            txtDishPrice.Clear();
            txtDishCategory.Clear();
            txtDishWeight.Clear();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка добавления", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnDeleteDish_Click(object sender, EventArgs e)
    {
        if (dgvDishes.CurrentRow?.DataBoundItem is Dish selectedDish)
        {
            var result = MessageBox.Show($"Удалить блюдо \"{selectedDish.Name}\"?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                AppData.DishRepository.Delete(selectedDish.Id);
                RefreshGrids();
            }
        }
    }

    private void btnSaveDishes_Click(object sender, EventArgs e)
    {
        AppData.DishRepository.SaveToFile();
        MessageBox.Show("Данные о блюдах сохранены в файл!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // --- УСЛУГИ ---
    private void btnAddService_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtServiceName.Text) || string.IsNullOrWhiteSpace(txtServicePrice.Text))
        {
            MessageBox.Show("Заполните название и цену услуги!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            if (!decimal.TryParse(txtServicePrice.Text, out decimal price))
                throw new FormatException("Цена должна быть числом.");

            var newService = new ServiceItem
            {
                Name = txtServiceName.Text,
                Price = price,
                Description = txtServiceDesc.Text
            };

            AppData.ServiceRepository.Add(newService);
            RefreshGrids();

            txtServiceName.Clear();
            txtServicePrice.Clear();
            txtServiceDesc.Clear();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка добавления", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnDeleteService_Click(object sender, EventArgs e)
    {
        if (dgvServices.CurrentRow?.DataBoundItem is ServiceItem selectedService)
        {
            var result = MessageBox.Show($"Удалить услугу \"{selectedService.Name}\"?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                AppData.ServiceRepository.Delete(selectedService.Id);
                RefreshGrids();
            }
        }
    }

    private void btnSaveServices_Click(object sender, EventArgs e)
    {
        AppData.ServiceRepository.SaveToFile();
        MessageBox.Show("Данные об услугах сохранены в файл!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}