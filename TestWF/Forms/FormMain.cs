using Npgsql;
using TestWF.Forms;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TestWF.Forms;
using TestWF.Helpers;

namespace TestWF.Forms
{
    public partial class FormMain : Form
    {
        private FormLogin loginForm;
        private string currentUserFIO;
        private string currentUserRole;
        private int currentUserId;
        private DataTable productsTable;

        public FormMain(FormLogin loginForm, string fio, string role, int userId)
        {
            InitializeComponent();
            this.loginForm = loginForm;
            this.currentUserFIO = fio;
            this.currentUserRole = role;
            this.currentUserId = userId;

            this.MinimumSize = new System.Drawing.Size(900, 500);

            lblUserFIO.Text = $"Пользователь: {currentUserFIO}";
            ApplyRolePermissions();
            LoadProducts();
            LoadSuppliersFilter();
        }

        private void ApplyRolePermissions()
        {
            if (currentUserRole == "guest" || currentUserRole == "Авторизированный клиент")
            {
                panelFilters.Visible = false;
                btnAdd.Visible = false;
                btnEdit.Visible = false;
                btnDelete.Visible = false;
                btnOrders.Visible = false;
            }
            else if (currentUserRole == "Менеджер")
            {
                panelFilters.Visible = true;
                btnAdd.Visible = false;
                btnEdit.Visible = false;
                btnDelete.Visible = false;
                btnOrders.Visible = true;
            }
            else if (currentUserRole == "Администратор")
            {
                panelFilters.Visible = true;
                btnAdd.Visible = true;
                btnEdit.Visible = true;
                btnDelete.Visible = true;
                btnOrders.Visible = true;
            }
        }

        private void LoadProducts()
        {
            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionHelper.ConnectionString))
                {
                    conn.Open();
                    string sql = @"
                        SELECT p.product_id, p.name, c.name AS category, 
                               COALESCE(p.description, '') AS description,
                               b.name AS brand, s.name AS supplier, 
                               p.price, u.name AS unit, 
                               COALESCE(st.quantity, 0) AS quantity, 
                               COALESCE(p.discount, 0) AS discount,
                               p.image_path
                        FROM products p
                        LEFT JOIN categories c ON p.category_id = c.category_id
                        LEFT JOIN brands b ON p.brand_id = b.brand_id
                        LEFT JOIN suppliers s ON p.supplier_id = s.supplier_id
                        LEFT JOIN units u ON p.unit_id = u.unit_id
                        LEFT JOIN stock st ON p.product_id = st.product_id
                        GROUP BY p.product_id, c.name, b.name, s.name, u.name, st.quantity, p.discount, p.image_path";

                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, conn))
                    {
                        productsTable = new DataTable();
                        da.Fill(productsTable);
                        ApplyFiltersAndSort();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSuppliersFilter()
        {
            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionHelper.ConnectionString))
                {
                    conn.Open();
                    string sql = "SELECT DISTINCT name FROM suppliers ORDER BY name";
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        DataRow row = dt.NewRow();
                        row["name"] = "Все поставщики";
                        dt.Rows.InsertAt(row, 0);
                        cmbSupplier.DataSource = dt;
                        cmbSupplier.DisplayMember = "name";
                        cmbSupplier.ValueMember = "name";
                        cmbSupplier.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyFiltersAndSort()
        {
            if (productsTable == null) return;

            DataView dv = productsTable.DefaultView;

            // Поиск в реальном времени
            string searchText = txtSearch.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(searchText))
            {
                dv.RowFilter = $"name LIKE '%{searchText.Replace("'", "''")}%' OR category LIKE '%{searchText.Replace("'", "''")}%' OR description LIKE '%{searchText.Replace("'", "''")}%' OR brand LIKE '%{searchText.Replace("'", "''")}%'";
            }
            else
            {
                dv.RowFilter = "";
            }

            // Фильтр по поставщику
            string supplierFilter = cmbSupplier.SelectedValue?.ToString();
            if (supplierFilter != null && supplierFilter != "Все поставщики" && !string.IsNullOrEmpty(supplierFilter))
            {
                if (!string.IsNullOrEmpty(dv.RowFilter))
                    dv.RowFilter += $" AND supplier = '{supplierFilter.Replace("'", "''")}'";
                else
                    dv.RowFilter = $"supplier = '{supplierFilter.Replace("'", "''")}'";
            }

            // Сортировка по количеству
            string sortOrder = cmbSortStock.SelectedItem?.ToString();
            if (sortOrder == "По возрастанию")
                dv.Sort = "quantity ASC";
            else if (sortOrder == "По убыванию")
                dv.Sort = "quantity DESC";
            else
                dv.Sort = "";

            dgvProducts.DataSource = dv;
            ApplyRowFormatting();
        }

        private void ApplyRowFormatting()
        {
            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                if (row.IsNewRow) continue;

                int quantity = Convert.ToInt32(row.Cells["quantity"].Value);
                int discount = Convert.ToInt32(row.Cells["discount"].Value);

                if (quantity == 0)
                {
                    row.DefaultCellStyle.BackColor = Color.LightBlue;
                }
                else if (discount > 15)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(46, 139, 87);
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                }
            }
        }

        private void dgvProducts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == dgvProducts.Columns["price"].Index && e.RowIndex >= 0)
            {
                decimal price = Convert.ToDecimal(e.Value);
                int discount = Convert.ToInt32(dgvProducts.Rows[e.RowIndex].Cells["discount"].Value);
                if (discount > 0)
                {
                    decimal finalPrice = price * (1 - discount / 100.0m);
                    e.Value = $"{price:C} (со скидкой: {finalPrice:C})";
                    e.CellStyle.Font = new Font(dgvProducts.Font, FontStyle.Strikeout);
                }
                else
                {
                    e.Value = $"{price:C}";
                }
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFiltersAndSort();
        }

        private void cmbSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFiltersAndSort();
        }

        private void cmbSortStock_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFiltersAndSort();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            FormProductAdd addForm = new FormProductAdd();
            addForm.ShowDialog();
            LoadProducts();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Выберите товар для редактирования", "Предупреждение",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productId = Convert.ToInt32(dgvProducts.CurrentRow.Cells["product_id"].Value);
            FormProductEdit editForm = new FormProductEdit(productId);
            editForm.ShowDialog();
            LoadProducts();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Выберите товар для удаления", "Предупреждение",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productId = Convert.ToInt32(dgvProducts.CurrentRow.Cells["product_id"].Value);
            string productName = dgvProducts.CurrentRow.Cells["name"].Value.ToString();

            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionHelper.ConnectionString))
                {
                    conn.Open();
                    string checkSql = "SELECT COUNT(*) FROM order_items WHERE product_id = @product_id";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(checkSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@product_id", productId);
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show($"Невозможно удалить товар. Он присутствует в {count} заказах.",
                                            "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка проверки: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show($"Удалить товар \"{productName}\"?",
                                                  "Подтверждение", MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionHelper.ConnectionString))
                    {
                        conn.Open();
                        string deleteSql = "DELETE FROM products WHERE product_id = @product_id";
                        using (NpgsqlCommand cmd = new NpgsqlCommand(deleteSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@product_id", productId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Товар успешно удалён", "Информация",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadProducts();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            FormOrderList orderForm = new FormOrderList(currentUserRole, currentUserId);
            orderForm.ShowDialog();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (loginForm != null)
            {
                loginForm.Close();
            }
        }
    }
}