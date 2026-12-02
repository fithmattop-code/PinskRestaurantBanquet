using PinskRestaurantBanquet.Data;

namespace PinskRestaurantBanquet.Forms;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();

        // Привязываем события нажатия на кнопки к нашим методам
        btnManageMenu.Click += btnManageMenu_Click;
        btnCreateOrder.Click += btnCreateOrder_Click;
        btnOrdersList.Click += btnOrdersList_Click;
        btnExit.Click += btnExit_Click;

        // Привязываем событие закрытия формы (крестик)
        this.FormClosing += MainForm_FormClosing;
    }

    // Обработчик кнопки "Управление меню"
    private void btnManageMenu_Click(object sender, EventArgs e)
    {
        // Создаем экземпляр формы
        FormManageMenu manageForm = new FormManageMenu();

        // Открываем её в модальном режиме (пользователь не сможет вернуться в главное меню, пока не закроет эту форму)
        manageForm.ShowDialog();
    }

    // Обработчик кнопки "Создать заказ"
    private void btnCreateOrder_Click(object sender, EventArgs e)
    {
        FormCreateOrder createForm = new FormCreateOrder();
        createForm.ShowDialog();
    }

    // Обработчик кнопки "Список заказов"
    private void btnOrdersList_Click(object sender, EventArgs e)
    {
        FormOrdersList listForm = new FormOrdersList();
        listForm.ShowDialog();
    }

    // Обработчик кнопки "Выход"
    private void btnExit_Click(object sender, EventArgs e)
    {
        // Просто вызываем закрытие текущей формы. 
        // Это автоматически вызовет событие FormClosing, где уже есть и подтверждение, и сохранение.
        this.Close();
    }

    // Обработчик закрытия формы (нажатие на крестик)
    private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        // То же самое подтверждение, если закрывают через крестик
        var result = MessageBox.Show("Вы действительно хотите выйти из программы?",
                                     "Подтверждение выхода",
                                     MessageBoxButtons.YesNo,
                                     MessageBoxIcon.Question);

        if (result == DialogResult.No)
        {
            e.Cancel = true; // Отменяем закрытие
        }
        else
        {
            AppData.SaveAll(); // Сохраняем данные
        }
    }
}