using Npgsql;
using System;
using System.Data;
using System.Net;
using System.Windows.Forms;
using TestWF.Helpers;

namespace TestWF.Forms
{
    public partial class FormOrderEdit : Form
    {
        private int? editingOrderId = null;
        private static FormOrderEdit openInstance = null;

        public FormOrderEdit()
        {
            InitializeComponent();
            LoadComboBoxes();
            this.Text = "Добавление заказа";
            txtOrderId.Visible = false;
            lblOrderId.Visible = false;
        }

        public FormOrderEdit(int orderId)
        {
            InitializeComponent();
            editingOrderId = orderId;
            LoadComboBoxes();
            LoadOrderData();
            this.Text = "Редактирование заказа";
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (openInstance != null)
            {
                MessageBox.Show("Окно работы с заказом уже открыто", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }
            openInstance = this;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            openInstance = null;
        }

        private void LoadComboBoxes()
        {
            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionHelper.ConnectionString))
                {
                    conn.Open();

                    string clientsSql = "SELECT user_id, full_name FROM users WHERE role IN ('Авторизированный клиент', 'Менеджер', 'Администратор') ORDER BY full_name";
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(clientsSql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        cmbClient.DataSource = dt;
                        cmbClient.DisplayMember = "full_name";
                        cmbClient.ValueMember = "user_id";
                    }

                    string pointsSql = "SELECT pickup_point_id, address FROM pickup_points ORDER BY address";
                    using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(pointsSql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        cmbPickupPoint.DataSource = dt;
                        cmbPickupPoint.DisplayMember = "address";
                        cmbPickupPoint.ValueMember = "pickup_point_id";
                    }

                    cmbStatus.Items.Clear();
                    cmbStatus.Items.AddRange(new string[] { "Новый", "В обработке", "Отправлен", "Доставлен", "Отменён" });
                    cmbStatus.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadOrderData()
        {
            if (!editingOrderId.HasValue) return;

            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionHelper.ConnectionString))
                {
                    conn.Open();
                    string sql = "SELECT order_id, user_id, pickup_point_id, order_date, delivery_date, status, pickup_code FROM orders WHERE order_id = @order_id";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@order_id", editingOrderId.Value);
                        var reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            txtOrderId.Text = reader["order_id"].ToString();

                            int userId = reader.GetInt32(1);
                            foreach (DataRowView item in cmbClient.Items)
                            {
                                if (Convert.ToInt32(item["user_id"]) == userId)
                                {
                                    cmbClient.SelectedItem = item;
                                    break;
                                }
                            }

                            int pointId = reader.GetInt32(2);
                            foreach (DataRowView item in cmbPickupPoint.Items)
                            {
                                if (Convert.ToInt32(item["pickup_point_id"]) == pointId)
                                {
                                    cmbPickupPoint.SelectedItem = item;
                                    break;
                                }
                            }

                            dtpOrderDate.Value = reader.GetDateTime(3);

                            if (!reader.IsDBNull(4))
                                dtpDeliveryDate.Value = reader.GetDateTime(4);
                            else
                                dtpDeliveryDate.Checked = false;

                            cmbStatus.SelectedItem = reader["status"].ToString();
                            txtPickupCode.Text = reader["pickup_code"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказа: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateFields()
        {
            if (cmbClient.SelectedValue == null)
            {
                MessageBox.Show("Выберите клиента", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbPickupPoint.SelectedValue == null)
            {
                MessageBox.Show("Выберите пункт выдачи", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPickupCode.Text))
            {
                MessageBox.Show("Введите код получения", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dtpDeliveryDate.Checked && dtpDeliveryDate.Value < dtpOrderDate.Value)
            {
                MessageBox.Show("Дата доставки не может быть раньше даты заказа", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionHelper.ConnectionString))
                {
                    conn.Open();

                    if (editingOrderId.HasValue)
                    {
                        string sql = @"
                            UPDATE orders 
                            SET user_id = @user_id, pickup_point_id = @pickup_point_id,
                                order_date = @order_date, delivery_date = @delivery_date,
                                status = @status, pickup_code = @pickup_code
                            WHERE order_id = @order_id";

                        using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@order_id", editingOrderId.Value);
                            cmd.Parameters.AddWithValue("@user_id", cmbClient.SelectedValue);
                            cmd.Parameters.AddWithValue("@pickup_point_id", cmbPickupPoint.SelectedValue);
                            cmd.Parameters.AddWithValue("@order_date", dtpOrderDate.Value);
                            cmd.Parameters.AddWithValue("@delivery_date", dtpDeliveryDate.Checked ? dtpDeliveryDate.Value : (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@status", cmbStatus.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@pickup_code", txtPickupCode.Text.Trim());
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        string sql = @"
                            INSERT INTO orders (user_id, pickup_point_id, order_date, delivery_date, status, pickup_code, total_amount)
                            VALUES (@user_id, @pickup_point_id, @order_date, @delivery_date, @status, @pickup_code, 0)";

                        using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@user_id", cmbClient.SelectedValue);
                            cmd.Parameters.AddWithValue("@pickup_point_id", cmbPickupPoint.SelectedValue);
                            cmd.Parameters.AddWithValue("@order_date", dtpOrderDate.Value);
                            cmd.Parameters.AddWithValue("@delivery_date", dtpDeliveryDate.Checked ? dtpDeliveryDate.Value : (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@status", cmbStatus.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@pickup_code", txtPickupCode.Text.Trim());
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}