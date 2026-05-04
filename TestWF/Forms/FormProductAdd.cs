using Npgsql;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml.Linq;
using TestWF.Helpers;

namespace TestWF.Forms
{
    public partial class FormProductAdd : Form
    {
        private string imagePath = null;
        private static FormProductAdd openInstance = null;

        public FormProductAdd()
        {
            InitializeComponent();
            LoadComboBoxes();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (openInstance != null)
            {
                MessageBox.Show("Окно добавления товара уже открыто", "Внимание",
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

                    // Категории
                    LoadCombo(conn, "SELECT category_id, name FROM categories", cmbCategory, "category_id", "name");
                    // Производители (бренды)
                    LoadCombo(conn, "SELECT brand_id, name FROM brands", cmbBrand, "brand_id", "name");
                    // Поставщики
                    LoadCombo(conn, "SELECT supplier_id, name FROM suppliers", cmbSupplier, "supplier_id", "name");
                    // Единицы измерения
                    LoadCombo(conn, "SELECT unit_id, name FROM units", cmbUnit, "unit_id", "name");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCombo(NpgsqlConnection conn, string sql, ComboBox combo, string valueMember, string displayMember)
        {
            using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                combo.DataSource = dt;
                combo.ValueMember = valueMember;
                combo.DisplayMember = displayMember;
            }
        }

        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                ofd.Title = "Выберите изображение товара";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        Image img = Image.FromFile(ofd.FileName);
                        Image resized = ResizeImage(img, 300, 200);
                        pictureBox.Image = resized;

                        string fileName = Guid.NewGuid().ToString() + ".jpg";
                        string imagesDir = Path.Combine(Application.StartupPath, "ProductImages");
                        if (!Directory.Exists(imagesDir))
                            Directory.CreateDirectory(imagesDir);
                        imagePath = Path.Combine(imagesDir, fileName);
                        resized.Save(imagePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}", "Ошибка",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private Image ResizeImage(Image img, int width, int height)
        {
            return new Bitmap(img, new Size(width, height));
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
                    using (NpgsqlTransaction transaction = conn.BeginTransaction())
                    {
                        string insertProductSql = @"
                            INSERT INTO products (sku, name, description, price, category_id, brand_id, supplier_id, unit_id, discount, image_path, created_at, updated_at)
                            VALUES (@sku, @name, @description, @price, @category_id, @brand_id, @supplier_id, @unit_id, @discount, @image_path, NOW(), NOW())
                            RETURNING product_id";

                        string sku = Guid.NewGuid().ToString().Substring(0, 8);

                        using (NpgsqlCommand cmd = new NpgsqlCommand(insertProductSql, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@sku", sku);
                            cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                            cmd.Parameters.AddWithValue("@description", txtDescription.Text.Trim());
                            cmd.Parameters.AddWithValue("@price", numPrice.Value);
                            cmd.Parameters.AddWithValue("@category_id", cmbCategory.SelectedValue);
                            cmd.Parameters.AddWithValue("@brand_id", cmbBrand.SelectedValue);
                            cmd.Parameters.AddWithValue("@supplier_id", cmbSupplier.SelectedValue);
                            cmd.Parameters.AddWithValue("@unit_id", cmbUnit.SelectedValue);
                            cmd.Parameters.AddWithValue("@discount", numDiscount.Value);
                            cmd.Parameters.AddWithValue("@image_path", imagePath ?? "");

                            int productId = (int)cmd.ExecuteScalar();

                            // Добавляем остатки на склад
                            string insertStockSql = "INSERT INTO stock (product_id, size_id, quantity) VALUES (@product_id, 1, @quantity)";
                            using (NpgsqlCommand stockCmd = new NpgsqlCommand(insertStockSql, conn, transaction))
                            {
                                stockCmd.Parameters.AddWithValue("@product_id", productId);
                                stockCmd.Parameters.AddWithValue("@quantity", (int)numQuantity.Value);
                                stockCmd.ExecuteNonQuery();
                            }
                        }
                        transaction.Commit();
                    }
                }

                MessageBox.Show("Товар успешно добавлен", "Информация",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите наименование товара", "Предупреждение",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            if (cmbCategory.SelectedValue == null)
            {
                MessageBox.Show("Выберите категорию", "Предупреждение",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbBrand.SelectedValue == null)
            {
                MessageBox.Show("Выберите производителя", "Предупреждение",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbSupplier.SelectedValue == null)
            {
                MessageBox.Show("Выберите поставщика", "Предупреждение",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbUnit.SelectedValue == null)
            {
                MessageBox.Show("Выберите единицу измерения", "Предупреждение",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (numPrice.Value < 0)
            {
                MessageBox.Show("Цена не может быть отрицательной", "Предупреждение",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (numQuantity.Value < 0)
            {
                MessageBox.Show("Количество не может быть отрицательным", "Предупреждение",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (numDiscount.Value < 0 || numDiscount.Value > 100)
            {
                MessageBox.Show("Скидка должна быть от 0 до 100", "Предупреждение",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}