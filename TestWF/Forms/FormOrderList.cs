using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;
using TestWF.Helpers;

namespace TestWF.Forms
{
    public partial class FormOrderList : Form
    {
        private string userRole;
        private int currentUserId;
        private DataTable ordersTable;

        public FormOrderList(string role, int userId)
        {
            InitializeComponent();
            userRole = role;
            currentUserId = userId;
            LoadOrders();
            ApplyPermissions();
        }

        private void LoadOrders()
        {
            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionHelper.ConnectionString))
                {
                    conn.Open();
                    string sql = @"
                        SELECT o.order_id, u.full_name AS client, pp.address AS pickup_point,
                               o.order_date, o.delivery_date, o.status, o.total_amount, o.pickup_code
                        FROM orders o
                        LEFT JOIN users u ON o.user_id = u.user_id
                        LEFT JOIN pickup_points pp ON o.pickup_point_id = pp.pickup_point_id
                        ORDER BY o.order_date DESC";

                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, conn))
                    {
                        ordersTable = new DataTable();
                        da.Fill(ordersTable);
                        dgvOrders.DataSource = ordersTable;
                    }
                }

                if (dgvOrders.Columns["order_id"] != null)
                    dgvOrders.Columns["order_id"].HeaderText = "ID заказа";
                if (dgvOrders.Columns["client"] != null)
                    dgvOrders.Columns["client"].HeaderText = "Клиент";
                if (dgvOrders.Columns["pickup_point"] != null)
                    dgvOrders.Columns["pickup_point"].HeaderText = "Пункт выдачи";
                if (dgvOrders.Columns["order_date"] != null)
                    dgvOrders.Columns["order_date"].HeaderText = "Дата заказа";
                if (dgvOrders.Columns["delivery_date"] != null)
                    dgvOrders.Columns["delivery_date"].HeaderText = "Дата доставки";
                if (dgvOrders.Columns["status"] != null)
                    dgvOrders.Columns["status"].HeaderText = "Статус";
                if (dgvOrders.Columns["total_amount"] != null)
                    dgvOrders.Columns["total_amount"].HeaderText = "Сумма";
                if (dgvOrders.Columns["pickup_code"] != null)
                    dgvOrders.Columns["pickup_code"].HeaderText = "Код получения";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyPermissions()
        {
            if (userRole == "Администратор")
            {
                btnAdd.Visible = true;
                btnEdit.Visible = true;
                btnDelete.Visible = true;
            }
            else if (userRole == "Менеджер")
            {
                btnAdd.Visible = false;
                btnEdit.Visible = false;
                btnDelete.Visible = false;
            }
            else
            {
                btnAdd.Visible = false;
                btnEdit.Visible = false;
                btnDelete.Visible = false;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            FormOrderEdit editForm = new FormOrderEdit();
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadOrders();
                MessageBox.Show("Заказ успешно добавлен", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null)
            {
                MessageBox.Show("Выберите заказ для редактирования", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int orderId = Convert.ToInt32(dgvOrders.CurrentRow.Cells["order_id"].Value);
            FormOrderEdit editForm = new FormOrderEdit(orderId);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadOrders();
                MessageBox.Show("Заказ успешно обновлён", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null)
            {
                MessageBox.Show("Выберите заказ для удаления", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int orderId = Convert.ToInt32(dgvOrders.CurrentRow.Cells["order_id"].Value);
            string clientName = dgvOrders.CurrentRow.Cells["client"].Value.ToString();

            DialogResult result = MessageBox.Show($"Удалить заказ №{orderId} для клиента {clientName}?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionHelper.ConnectionString))
                    {
                        conn.Open();
                        string sql = "DELETE FROM orders WHERE order_id = @order_id";
                        using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@order_id", orderId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    LoadOrders();
                    MessageBox.Show("Заказ успешно удалён", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}