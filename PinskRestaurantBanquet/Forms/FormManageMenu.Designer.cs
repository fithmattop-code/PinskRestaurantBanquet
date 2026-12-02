namespace PinskRestaurantBanquet.Forms
{
    partial class FormManageMenu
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            btnSaveDishes = new Button();
            btnDeleteDish = new Button();
            btnAddDish = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtDishCategory = new TextBox();
            txtDishName = new TextBox();
            txtDishPrice = new TextBox();
            txtDishWeight = new TextBox();
            dgvDishes = new DataGridView();
            tabPage2 = new TabPage();
            btnSaveServices = new Button();
            btnDeleteService = new Button();
            btnAddService = new Button();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            txtServicePrice = new TextBox();
            txtServiceName = new TextBox();
            txtServiceDesc = new TextBox();
            dgvServices = new DataGridView();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDishes).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvServices).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(2, 5);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(778, 536);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(btnSaveDishes);
            tabPage1.Controls.Add(btnDeleteDish);
            tabPage1.Controls.Add(btnAddDish);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(txtDishCategory);
            tabPage1.Controls.Add(txtDishName);
            tabPage1.Controls.Add(txtDishPrice);
            tabPage1.Controls.Add(txtDishWeight);
            tabPage1.Controls.Add(dgvDishes);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(770, 503);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Блюда";
            tabPage1.UseVisualStyleBackColor = true;

            // 
            // btnSaveDishes
            // 
            btnSaveDishes.Location = new Point(561, 432);
            btnSaveDishes.Name = "btnSaveDishes";
            btnSaveDishes.Size = new Size(177, 29);
            btnSaveDishes.TabIndex = 11;
            btnSaveDishes.Text = "Сохранить изменения";
            btnSaveDishes.UseVisualStyleBackColor = true;
            // 
            // btnDeleteDish
            // 
            btnDeleteDish.Location = new Point(561, 397);
            btnDeleteDish.Name = "btnDeleteDish";
            btnDeleteDish.Size = new Size(177, 29);
            btnDeleteDish.TabIndex = 10;
            btnDeleteDish.Text = "Удалить блюдо";
            btnDeleteDish.UseVisualStyleBackColor = true;
            // 
            // btnAddDish
            // 
            btnAddDish.Location = new Point(561, 362);
            btnAddDish.Name = "btnAddDish";
            btnAddDish.Size = new Size(177, 29);
            btnAddDish.TabIndex = 9;
            btnAddDish.Text = "Добавить блюдо";
            btnAddDish.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(399, 361);
            label4.Name = "label4";
            label4.Size = new Size(87, 20);
            label4.TabIndex = 8;
            label4.Text = "Вес/Объем";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(268, 358);
            label3.Name = "label3";
            label3.Size = new Size(81, 20);
            label3.TabIndex = 7;
            label3.Text = "Категория";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(137, 358);
            label2.Name = "label2";
            label2.Size = new Size(45, 20);
            label2.TabIndex = 6;
            label2.Text = "Цена";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 361);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 5;
            label1.Text = "Название";
            // 
            // txtDishCategory
            // 
            txtDishCategory.Location = new Point(268, 384);
            txtDishCategory.Name = "txtDishCategory";
            txtDishCategory.Size = new Size(125, 27);
            txtDishCategory.TabIndex = 4;
            // 
            // txtDishName
            // 
            txtDishName.Location = new Point(6, 384);
            txtDishName.Name = "txtDishName";
            txtDishName.Size = new Size(125, 27);
            txtDishName.TabIndex = 3;
            // 
            // txtDishPrice
            // 
            txtDishPrice.Location = new Point(137, 384);
            txtDishPrice.Name = "txtDishPrice";
            txtDishPrice.Size = new Size(125, 27);
            txtDishPrice.TabIndex = 2;
            // 
            // txtDishWeight
            // 
            txtDishWeight.Location = new Point(399, 384);
            txtDishWeight.Name = "txtDishWeight";
            txtDishWeight.Size = new Size(125, 27);
            txtDishWeight.TabIndex = 1;
            // 
            // dgvDishes
            // 
            dgvDishes.AllowUserToAddRows = false;
            dgvDishes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDishes.Location = new Point(6, 6);
            dgvDishes.Name = "dgvDishes";
            dgvDishes.RowHeadersWidth = 51;
            dgvDishes.Size = new Size(758, 349);
            dgvDishes.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(btnSaveServices);
            tabPage2.Controls.Add(btnDeleteService);
            tabPage2.Controls.Add(btnAddService);
            tabPage2.Controls.Add(label7);
            tabPage2.Controls.Add(label6);
            tabPage2.Controls.Add(label5);
            tabPage2.Controls.Add(txtServicePrice);
            tabPage2.Controls.Add(txtServiceName);
            tabPage2.Controls.Add(txtServiceDesc);
            tabPage2.Controls.Add(dgvServices);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(770, 503);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Услуги";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnSaveServices
            // 
            btnSaveServices.Location = new Point(489, 433);
            btnSaveServices.Name = "btnSaveServices";
            btnSaveServices.Size = new Size(191, 29);
            btnSaveServices.TabIndex = 9;
            btnSaveServices.Text = "Сохранить изменения";
            btnSaveServices.UseVisualStyleBackColor = true;
            // 
            // btnDeleteService
            // 
            btnDeleteService.Location = new Point(489, 398);
            btnDeleteService.Name = "btnDeleteService";
            btnDeleteService.Size = new Size(191, 29);
            btnDeleteService.TabIndex = 8;
            btnDeleteService.Text = "Удалить услугу";
            btnDeleteService.UseVisualStyleBackColor = true;
            // 
            // btnAddService
            // 
            btnAddService.Location = new Point(489, 363);
            btnAddService.Name = "btnAddService";
            btnAddService.Size = new Size(191, 29);
            btnAddService.TabIndex = 7;
            btnAddService.Text = "Добавить услугу";
            btnAddService.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(268, 363);
            label7.Name = "label7";
            label7.Size = new Size(79, 20);
            label7.TabIndex = 6;
            label7.Text = "Описание";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(137, 363);
            label6.Name = "label6";
            label6.Size = new Size(45, 20);
            label6.TabIndex = 5;
            label6.Text = "Цена";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 363);
            label5.Name = "label5";
            label5.Size = new Size(77, 20);
            label5.TabIndex = 4;
            label5.Text = "Название";
            // 
            // txtServicePrice
            // 
            txtServicePrice.Location = new Point(137, 386);
            txtServicePrice.Name = "txtServicePrice";
            txtServicePrice.Size = new Size(125, 27);
            txtServicePrice.TabIndex = 3;
            // 
            // txtServiceName
            // 
            txtServiceName.Location = new Point(6, 386);
            txtServiceName.Name = "txtServiceName";
            txtServiceName.Size = new Size(125, 27);
            txtServiceName.TabIndex = 2;
            // 
            // txtServiceDesc
            // 
            txtServiceDesc.Location = new Point(268, 386);
            txtServiceDesc.Name = "txtServiceDesc";
            txtServiceDesc.Size = new Size(125, 27);
            txtServiceDesc.TabIndex = 1;
            // 
            // dgvServices
            // 
            dgvServices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvServices.Location = new Point(6, 6);
            dgvServices.Name = "dgvServices";
            dgvServices.RowHeadersWidth = 51;
            dgvServices.Size = new Size(758, 354);
            dgvServices.TabIndex = 0;

            // 
            // FormManageMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 553);
            Controls.Add(tabControl1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormManageMenu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Управление меню и услугами";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDishes).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvServices).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private DataGridView dgvDishes;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;


        private System.Windows.Forms.TextBox txtDishName;
        private System.Windows.Forms.TextBox txtDishPrice;
        private System.Windows.Forms.TextBox txtDishCategory;
        private System.Windows.Forms.TextBox txtDishWeight;
        private System.Windows.Forms.TextBox txtServiceName;
        private System.Windows.Forms.TextBox txtServicePrice;
        private System.Windows.Forms.TextBox txtServiceDesc;
        private Button btnSaveDishes;
        private Button btnDeleteDish;
        private Button btnAddDish;
        private DataGridView dgvServices;
        private Button btnSaveServices;
        private Button btnDeleteService;
        private Button btnAddService;
        private Label label7;
        private Label label6;
        private Label label5;
    }
}