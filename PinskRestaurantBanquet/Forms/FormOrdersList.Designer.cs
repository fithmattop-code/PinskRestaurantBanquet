namespace PinskRestaurantBanquet.Forms
{
    partial class FormOrdersList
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtSearchName = new TextBox();
            txtSearchPhone = new TextBox();
            dtpSearchDate = new DateTimePicker();
            btnSearch = new Button();
            btnReset = new Button();
            label4 = new Label();
            cmbSort = new ComboBox();
            dgvOrders = new DataGridView();
            btnExportReceipt = new Button();
            btnDeleteOrder = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(42, 47);
            label1.Name = "label1";
            label1.Size = new Size(114, 20);
            label1.TabIndex = 0;
            label1.Text = "Поиск по ФИО:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 80);
            label2.Name = "label2";
            label2.Size = new Size(146, 20);
            label2.TabIndex = 1;
            label2.Text = "Поиск по телефону:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(112, 14);
            label3.Name = "label3";
            label3.Size = new Size(44, 20);
            label3.TabIndex = 2;
            label3.Text = "Дата:";
            // 
            // txtSearchName
            // 
            txtSearchName.Location = new Point(162, 40);
            txtSearchName.Name = "txtSearchName";
            txtSearchName.Size = new Size(211, 27);
            txtSearchName.TabIndex = 3;
            // 
            // txtSearchPhone
            // 
            txtSearchPhone.Location = new Point(162, 73);
            txtSearchPhone.Name = "txtSearchPhone";
            txtSearchPhone.Size = new Size(211, 27);
            txtSearchPhone.TabIndex = 4;
            // 
            // dtpSearchDate
            // 
            dtpSearchDate.Location = new Point(162, 7);
            dtpSearchDate.Name = "dtpSearchDate";
            dtpSearchDate.ShowCheckBox = true;
            dtpSearchDate.Size = new Size(211, 27);
            dtpSearchDate.TabIndex = 5;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(279, 145);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 6;
            btnSearch.Text = "Найти";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(10, 145);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(94, 29);
            btnReset.TabIndex = 7;
            btnReset.Text = "Сбросить";
            btnReset.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(61, 111);
            label4.Name = "label4";
            label4.Size = new Size(95, 20);
            label4.TabIndex = 8;
            label4.Text = "Сортировка:";
            // 
            // cmbSort
            // 
            cmbSort.FormattingEnabled = true;
            cmbSort.Items.AddRange(new object[] { "По дате (сначала новые)", "По дате (сначала старые)", "По сумме (убывание)", "По сумме (возрастание)" });
            cmbSort.Location = new Point(162, 111);
            cmbSort.Name = "cmbSort";
            cmbSort.Size = new Size(211, 28);
            cmbSort.TabIndex = 9;
            // 
            // dgvOrders
            // 
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrders.Location = new Point(379, 7);
            dgvOrders.Name = "dgvOrders";
            dgvOrders.ReadOnly = true;
            dgvOrders.RowHeadersWidth = 51;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.Size = new Size(738, 243);
            dgvOrders.TabIndex = 10;
            // 
            // btnExportReceipt
            // 
            btnExportReceipt.Location = new Point(937, 256);
            btnExportReceipt.Name = "btnExportReceipt";
            btnExportReceipt.Size = new Size(180, 29);
            btnExportReceipt.TabIndex = 11;
            btnExportReceipt.Text = "Сохранить чек в файл";
            btnExportReceipt.UseVisualStyleBackColor = true;
            // 
            // btnDeleteOrder
            // 
            btnDeleteOrder.BackColor = Color.LightCoral;
            btnDeleteOrder.Location = new Point(379, 256);
            btnDeleteOrder.Name = "btnDeleteOrder";
            btnDeleteOrder.Size = new Size(94, 29);
            btnDeleteOrder.TabIndex = 12;
            btnDeleteOrder.Text = "Удалить заказ";
            btnDeleteOrder.UseVisualStyleBackColor = false;
            // 
            // FormOrdersList
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1144, 428);
            Controls.Add(btnDeleteOrder);
            Controls.Add(btnExportReceipt);
            Controls.Add(dgvOrders);
            Controls.Add(cmbSort);
            Controls.Add(label4);
            Controls.Add(btnReset);
            Controls.Add(btnSearch);
            Controls.Add(dtpSearchDate);
            Controls.Add(txtSearchPhone);
            Controls.Add(txtSearchName);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormOrdersList";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Журнал заказов (Банкеты)";
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textBox1;
        private TextBox txtSearchPhone;
        private DateTimePicker dtpSearchDate;
        private Button btnExportReceipt;
        private Button btnReset;
        private Button btnSearch;
        private Label label4;
        private ComboBox cmbSort;
        private DataGridView dgvOrders;
        private Button btnDeleteOrder;
        private TextBox txtSearchName;
    }
}