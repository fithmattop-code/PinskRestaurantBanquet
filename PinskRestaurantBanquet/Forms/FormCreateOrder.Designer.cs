namespace PinskRestaurantBanquet.Forms
{
    partial class FormCreateOrder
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
            groupBox1 = new GroupBox();
            numGuestCount = new NumericUpDown();
            dtpBanquetDate = new DateTimePicker();
            txtClientPhone = new TextBox();
            txtClientName = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            tabControlMenu = new TabControl();
            ewf = new TabPage();
            dgvMenuDishes = new DataGridView();
            wef = new TabPage();
            dgvMenuServices = new DataGridView();
            label5 = new Label();
            numQuantity = new NumericUpDown();
            btnAddToOrder = new Button();
            label6 = new Label();
            dgvOrderItems = new DataGridView();
            btnRemoveFromOrder = new Button();
            lblSubtotal = new Label();
            lblServiceFee = new Label();
            lblTotal = new Label();
            btnSaveOrder = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numGuestCount).BeginInit();
            tabControlMenu.SuspendLayout();
            ewf.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMenuDishes).BeginInit();
            wef.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMenuServices).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderItems).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(numGuestCount);
            groupBox1.Controls.Add(dtpBanquetDate);
            groupBox1.Controls.Add(txtClientPhone);
            groupBox1.Controls.Add(txtClientName);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(391, 271);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Данные клиента";
            // 
            // numGuestCount
            // 
            numGuestCount.Location = new Point(135, 189);
            numGuestCount.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            numGuestCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numGuestCount.Name = "numGuestCount";
            numGuestCount.Size = new Size(250, 27);
            numGuestCount.TabIndex = 7;
            numGuestCount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // dtpBanquetDate
            // 
            dtpBanquetDate.Location = new Point(135, 139);
            dtpBanquetDate.Name = "dtpBanquetDate";
            dtpBanquetDate.Size = new Size(250, 27);
            dtpBanquetDate.TabIndex = 6;
            // 
            // txtClientPhone
            // 
            txtClientPhone.Location = new Point(135, 94);
            txtClientPhone.Name = "txtClientPhone";
            txtClientPhone.Size = new Size(250, 27);
            txtClientPhone.TabIndex = 5;
            // 
            // txtClientName
            // 
            txtClientName.Location = new Point(135, 37);
            txtClientName.Name = "txtClientName";
            txtClientName.Size = new Size(250, 27);
            txtClientName.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(9, 196);
            label4.Name = "label4";
            label4.Size = new Size(107, 20);
            label4.TabIndex = 3;
            label4.Text = "Кол-во гостей";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(8, 146);
            label3.Name = "label3";
            label3.Size = new Size(100, 20);
            label3.TabIndex = 2;
            label3.Text = "Дата банкета";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(9, 97);
            label2.Name = "label2";
            label2.Size = new Size(69, 20);
            label2.TabIndex = 1;
            label2.Text = "Телефон";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 40);
            label1.Name = "label1";
            label1.Size = new Size(101, 20);
            label1.TabIndex = 0;
            label1.Text = "ФИО клиента";
            // 
            // tabControlMenu
            // 
            tabControlMenu.Controls.Add(ewf);
            tabControlMenu.Controls.Add(wef);
            tabControlMenu.Location = new Point(409, 13);
            tabControlMenu.Name = "tabControlMenu";
            tabControlMenu.SelectedIndex = 0;
            tabControlMenu.Size = new Size(551, 316);
            tabControlMenu.TabIndex = 1;
            // 
            // ewf
            // 
            ewf.Controls.Add(dgvMenuDishes);
            ewf.Location = new Point(4, 29);
            ewf.Name = "ewf";
            ewf.Padding = new Padding(3);
            ewf.Size = new Size(543, 283);
            ewf.TabIndex = 0;
            ewf.Text = "Блюда";
            ewf.UseVisualStyleBackColor = true;
            // 
            // dgvMenuDishes
            // 
            dgvMenuDishes.AllowUserToAddRows = false;
            dgvMenuDishes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMenuDishes.Location = new Point(6, 6);
            dgvMenuDishes.Name = "dgvMenuDishes";
            dgvMenuDishes.ReadOnly = true;
            dgvMenuDishes.RowHeadersWidth = 51;
            dgvMenuDishes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMenuDishes.Size = new Size(531, 271);
            dgvMenuDishes.TabIndex = 4;
            // 
            // wef
            // 
            wef.Controls.Add(dgvMenuServices);
            wef.Location = new Point(4, 29);
            wef.Name = "wef";
            wef.Padding = new Padding(3);
            wef.Size = new Size(543, 283);
            wef.TabIndex = 1;
            wef.Text = "Услуги";
            wef.UseVisualStyleBackColor = true;
            // 
            // dgvMenuServices
            // 
            dgvMenuServices.AllowUserToAddRows = false;
            dgvMenuServices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMenuServices.Location = new Point(6, 6);
            dgvMenuServices.Name = "dgvMenuServices";
            dgvMenuServices.ReadOnly = true;
            dgvMenuServices.RowHeadersWidth = 51;
            dgvMenuServices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMenuServices.Size = new Size(531, 271);
            dgvMenuServices.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(407, 331);
            label5.Name = "label5";
            label5.Size = new Size(58, 20);
            label5.TabIndex = 1;
            label5.Text = "Кол-во";
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(471, 329);
            numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(150, 27);
            numQuantity.TabIndex = 2;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAddToOrder
            // 
            btnAddToOrder.Location = new Point(627, 327);
            btnAddToOrder.Name = "btnAddToOrder";
            btnAddToOrder.Size = new Size(172, 29);
            btnAddToOrder.TabIndex = 3;
            btnAddToOrder.Text = "Добавить в заказ >>";
            btnAddToOrder.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(966, 12);
            label6.Name = "label6";
            label6.Size = new Size(113, 20);
            label6.TabIndex = 4;
            label6.Text = "Текущий заказ:";
            // 
            // dgvOrderItems
            // 
            dgvOrderItems.AllowUserToAddRows = false;
            dgvOrderItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderItems.Location = new Point(966, 42);
            dgvOrderItems.Name = "dgvOrderItems";
            dgvOrderItems.ReadOnly = true;
            dgvOrderItems.RowHeadersWidth = 51;
            dgvOrderItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderItems.Size = new Size(501, 291);
            dgvOrderItems.TabIndex = 5;
            // 
            // btnRemoveFromOrder
            // 
            btnRemoveFromOrder.Location = new Point(1233, 343);
            btnRemoveFromOrder.Name = "btnRemoveFromOrder";
            btnRemoveFromOrder.Size = new Size(234, 29);
            btnRemoveFromOrder.TabIndex = 6;
            btnRemoveFromOrder.Text = "Удалить позицию";
            btnRemoveFromOrder.UseVisualStyleBackColor = true;
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(1005, 338);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(195, 20);
            lblSubtotal.TabIndex = 7;
            lblSubtotal.Text = "Сумма без сбора: 0.00 BYN";
            // 
            // lblServiceFee
            // 
            lblServiceFee.AutoSize = true;
            lblServiceFee.Location = new Point(966, 358);
            lblServiceFee.Name = "lblServiceFee";
            lblServiceFee.Size = new Size(234, 20);
            lblServiceFee.TabIndex = 8;
            lblServiceFee.Text = "Сервисный сбор (10%): 0.00 BYN";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTotal.Location = new Point(1307, 421);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(160, 25);
            lblTotal.TabIndex = 9;
            lblTotal.Text = "ИТОГО: 0.00 BYN";
            // 
            // btnSaveOrder
            // 
            btnSaveOrder.BackColor = Color.LightGreen;
            btnSaveOrder.Location = new Point(1268, 374);
            btnSaveOrder.Name = "btnSaveOrder";
            btnSaveOrder.Size = new Size(199, 44);
            btnSaveOrder.TabIndex = 10;
            btnSaveOrder.Text = "Оформить заказ";
            btnSaveOrder.UseVisualStyleBackColor = false;
            // 
            // FormCreateOrder
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1489, 491);
            Controls.Add(btnSaveOrder);
            Controls.Add(lblTotal);
            Controls.Add(lblServiceFee);
            Controls.Add(lblSubtotal);
            Controls.Add(btnRemoveFromOrder);
            Controls.Add(dgvOrderItems);
            Controls.Add(label6);
            Controls.Add(btnAddToOrder);
            Controls.Add(numQuantity);
            Controls.Add(tabControlMenu);
            Controls.Add(label5);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormCreateOrder";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Оформление банкета";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numGuestCount).EndInit();
            tabControlMenu.ResumeLayout(false);
            ewf.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMenuDishes).EndInit();
            wef.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMenuServices).EndInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private DateTimePicker dtpBanquetDate;
        private TextBox txtClientPhone;
        private TextBox txtClientName;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TabControl tabControlMenu;
        private TabPage ewf;
        private TabPage wef;
        private System.Windows.Forms.NumericUpDown numGuestCount;
        private NumericUpDown numQuantity;
        private Label label5;
        private DataGridView dgvMenuServices;
        private DataGridView dgvMenuDishes;
        private Button btnAddToOrder;
        private Label label6;
        private DataGridView dgvOrderItems;
        private Button btnRemoveFromOrder;
        private Label label7;
        private Label label8;
        private Label label9;
        private Button btnSaveOrder;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblServiceFee;
        private System.Windows.Forms.Label lblTotal;
    }
}