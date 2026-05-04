using Npgsql;
using System;
using System.Windows.Forms;
using TestWF.Forms;
using TestWF.Helpers;

namespace TestWF.Forms
{
    public partial class FormLogin : Form
    {
        public string CurrentUserFIO { get; private set; }
        public string CurrentUserRole { get; private set; }
        public int CurrentUserId { get; private set; }

        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль", "Предупреждение",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionHelper.ConnectionString))
                {
                    conn.Open();
                    string sql = "SELECT user_id, full_name, role FROM users WHERE login = @login AND password_hash = @pwd";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@pwd", password);
                        var reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            CurrentUserId = reader.GetInt32(0);
                            CurrentUserFIO = reader.GetString(1);
                            CurrentUserRole = reader.GetString(2);
                            this.Hide();
                            FormMain mainForm = new FormMain(this, CurrentUserFIO, CurrentUserRole, CurrentUserId);
                            mainForm.ShowDialog();
                            this.Show();
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин или пароль", "Ошибка авторизации",
                                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных: {ex.Message}",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuest_Click(object sender, EventArgs e)
        {
            FormMain mainForm = new FormMain(this, "Гость", "guest", 0);
            this.Hide();
            mainForm.ShowDialog();
            this.Show();
        }
    }
}