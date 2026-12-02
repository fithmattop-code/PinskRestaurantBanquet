namespace PinskRestaurantBanquet.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnManageMenu = new Button();
            btnCreateOrder = new Button();
            btnOrdersList = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // btnManageMenu
            // 
            btnManageMenu.Font = new Font("Microsoft Sans Serif", 8.25F);
            btnManageMenu.Location = new Point(237, 269);
            btnManageMenu.Name = "btnManageMenu";
            btnManageMenu.Size = new Size(300, 50);
            btnManageMenu.TabIndex = 0;
            btnManageMenu.Text = "Управление меню (Блюда и Услуги)";
            btnManageMenu.UseVisualStyleBackColor = true;
            // 
            // btnCreateOrder
            // 
            btnCreateOrder.Font = new Font("Microsoft Sans Serif", 8.25F);
            btnCreateOrder.Location = new Point(237, 113);
            btnCreateOrder.Name = "btnCreateOrder";
            btnCreateOrder.Size = new Size(300, 50);
            btnCreateOrder.TabIndex = 1;
            btnCreateOrder.Text = "Создать заказ (Банкет)";
            btnCreateOrder.UseVisualStyleBackColor = true;
            // 
            // btnOrdersList
            // 
            btnOrdersList.Font = new Font("Microsoft Sans Serif", 8.25F);
            btnOrdersList.Location = new Point(237, 186);
            btnOrdersList.Name = "btnOrdersList";
            btnOrdersList.Size = new Size(300, 50);
            btnOrdersList.TabIndex = 2;
            btnOrdersList.Text = "Список заказов (Поиск и Сортировка)";
            btnOrdersList.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.LightCoral;
            btnExit.Font = new Font("Microsoft Sans Serif", 8.25F);
            btnExit.Location = new Point(237, 365);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(300, 50);
            btnExit.TabIndex = 3;
            btnExit.Text = "Выход";
            btnExit.UseVisualStyleBackColor = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 553);
            Controls.Add(btnExit);
            Controls.Add(btnOrdersList);
            Controls.Add(btnCreateOrder);
            Controls.Add(btnManageMenu);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ресторан \"Пинск\" - Управление банкетами";
            ResumeLayout(false);
        }

        #endregion

        private Button btnManageMenu;
        private Button btnCreateOrder;
        private Button btnOrdersList;
        private Button btnExit;
    }
}