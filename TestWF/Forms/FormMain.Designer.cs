namespace TestWF.Forms
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Label lblUserFIO;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel panelFilters;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbSupplier;
        private System.Windows.Forms.ComboBox cmbSortStock;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnOrders;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.Label lblSort;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvProducts = new DataGridView();
            lblUserFIO = new Label();
            btnLogout = new Button();
            panelFilters = new Panel();
            lblSearch = new Label();
            txtSearch = new TextBox();
            lblSupplier = new Label();
            cmbSupplier = new ComboBox();
            lblSort = new Label();
            cmbSortStock = new ComboBox();
            btnRefresh = new Button();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnOrders = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            panelFilters.SuspendLayout();
            SuspendLayout();
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Location = new Point(12, 100);
            dgvProducts.Margin = new Padding(3, 4, 3, 4);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersWidth = 51;
            dgvProducts.RowTemplate.Height = 24;
            dgvProducts.Size = new Size(1317, 569);
            dgvProducts.TabIndex = 0;
            dgvProducts.CellFormatting += dgvProducts_CellFormatting;
            // 
            // lblUserFIO
            // 
            lblUserFIO.AutoSize = true;
            lblUserFIO.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            lblUserFIO.Location = new Point(12, 19);
            lblUserFIO.Name = "lblUserFIO";
            lblUserFIO.Size = new Size(149, 20);
            lblUserFIO.TabIndex = 1;
            lblUserFIO.Text = "Пользователь:";
            lblUserFIO.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.BackColor = Color.LightCoral;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Location = new Point(1227, 12);
            btnLogout.Margin = new Padding(3, 4, 3, 4);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(100, 38);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "Выход";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // panelFilters
            // 
            panelFilters.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelFilters.BackColor = Color.FromArgb(240, 240, 240);
            panelFilters.BorderStyle = BorderStyle.FixedSingle;
            panelFilters.Controls.Add(lblSearch);
            panelFilters.Controls.Add(txtSearch);
            panelFilters.Controls.Add(lblSupplier);
            panelFilters.Controls.Add(cmbSupplier);
            panelFilters.Controls.Add(lblSort);
            panelFilters.Controls.Add(cmbSortStock);
            panelFilters.Controls.Add(btnRefresh);
            panelFilters.Controls.Add(btnAdd);
            panelFilters.Controls.Add(btnEdit);
            panelFilters.Controls.Add(btnDelete);
            panelFilters.Controls.Add(btnOrders);
            panelFilters.Location = new Point(12, 56);
            panelFilters.Margin = new Padding(3, 4, 3, 4);
            panelFilters.Name = "panelFilters";
            panelFilters.Size = new Size(1317, 43);
            panelFilters.TabIndex = 3;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(8, 12);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(55, 20);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Поиск:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(65, 8);
            txtSearch.Margin = new Padding(3, 4, 3, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(180, 27);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblSupplier
            // 
            lblSupplier.AutoSize = true;
            lblSupplier.Location = new Point(260, 12);
            lblSupplier.Name = "lblSupplier";
            lblSupplier.Size = new Size(89, 20);
            lblSupplier.TabIndex = 2;
            lblSupplier.Text = "Поставщик:";
            // 
            // cmbSupplier
            // 
            cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSupplier.FormattingEnabled = true;
            cmbSupplier.Location = new Point(350, 8);
            cmbSupplier.Margin = new Padding(3, 4, 3, 4);
            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.Size = new Size(150, 28);
            cmbSupplier.TabIndex = 3;
            cmbSupplier.SelectedIndexChanged += cmbSupplier_SelectedIndexChanged;
            // 
            // lblSort
            // 
            lblSort.AutoSize = true;
            lblSort.Location = new Point(515, 12);
            lblSort.Name = "lblSort";
            lblSort.Size = new Size(166, 20);
            lblSort.TabIndex = 4;
            lblSort.Text = "Сортировка по кол-ву:";
            // 
            // cmbSortStock
            // 
            cmbSortStock.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSortStock.FormattingEnabled = true;
            cmbSortStock.Items.AddRange(new object[] { "Без сортировки", "По возрастанию", "По убыванию" });
            cmbSortStock.Location = new Point(689, 9);
            cmbSortStock.Margin = new Padding(3, 4, 3, 4);
            cmbSortStock.Name = "cmbSortStock";
            cmbSortStock.Size = new Size(130, 28);
            cmbSortStock.TabIndex = 5;
            cmbSortStock.SelectedIndexChanged += cmbSortStock_SelectedIndexChanged;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.LightBlue;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Location = new Point(834, 7);
            btnRefresh.Margin = new Padding(3, 4, 3, 4);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(89, 31);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "Обновить";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.LightGreen;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Location = new Point(929, 7);
            btnAdd.Margin = new Padding(3, 4, 3, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(89, 31);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.LightYellow;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Location = new Point(1024, 7);
            btnEdit.Margin = new Padding(3, 4, 3, 4);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(89, 31);
            btnEdit.TabIndex = 8;
            btnEdit.Text = "Изменить";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.LightCoral;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Location = new Point(1119, 7);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(30, 31);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "✖";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnOrders
            // 
            btnOrders.BackColor = Color.LightSkyBlue;
            btnOrders.FlatStyle = FlatStyle.Flat;
            btnOrders.Location = new Point(1155, 7);
            btnOrders.Margin = new Padding(3, 4, 3, 4);
            btnOrders.Name = "btnOrders";
            btnOrders.Size = new Size(76, 31);
            btnOrders.TabIndex = 10;
            btnOrders.Text = "Заказы";
            btnOrders.UseVisualStyleBackColor = false;
            btnOrders.Click += btnOrders_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1341, 694);
            Controls.Add(panelFilters);
            Controls.Add(btnLogout);
            Controls.Add(lblUserFIO);
            Controls.Add(dgvProducts);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(900, 613);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Список товаров";
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            panelFilters.ResumeLayout(false);
            panelFilters.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}