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
    public partial class FormProductEdit : Form
    {
        private int productId;
        private string currentImagePath = null;
        private string newImagePath = null;
        private static FormProductEdit openInstance = null;

        public FormProductEdit(int productId)
        {
            InitializeComponent();
            this.productId = productId;
            LoadComboBoxes();
            LoadProductData();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (openInstance != null)
            {
                MessageBox.Show("Окно редактирования товара уже открыто", "Внимание",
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
                    LoadCombo(conn, "SELECT category_id, name FROM categories", cmbCategory, "category_id", "name");
                    LoadCombo(conn, "SELECT brand_id, name FROM brands", cmbBrand, "brand_id", "name");
                    LoadCombo(conn, "SELECT supplier_id, name FROM suppliers", cmbSupplier, "supplier_id", "name");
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

        private void LoadProductData()
        {
            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(ConnectionHelper.ConnectionString))
                {
                    conn.Open();
                    string sql = @"
                        SELECT p.product_id, p.name, p.description, p.price, p.category_id, p.brand_id, 
                               p.supplier_id, p.unit_id, p.discount, p.image_path, COALESCE(st.quantity, 0) AS quantity
                        FROM products p
                        LEFT JOIN stock st ON p.product_id = st.product_id
                        WHERE p.product_id = @product_id";

                    using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@product_id", productId);
                        var reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            txtId.Text = reader["product_id"].ToString();
                            txtName.Text = reader["name"].ToString();
                            txtDescription.Text = reader["description"].ToString();
                            numPrice.Value = Convert.ToDecimal(reader["price"]);
                            numDiscount.Value = Convert.ToInt32(reader["discount"]);
                            numQuantity.Value = Convert.ToInt32(reader["quantity"]);
                            currentImagePath = reader["image_path"].ToString();

                            // Установка выбранных значений в ComboBox
                            SetComboValue(cmbCategory, reader["category_id"]);
                            SetComboValue(cmbBrand, reader["brand_id"]);
                            SetComboValue(cmbSupplier, reader["supplier_id"]);
                            SetComboValue(cmbUnit, reader["unit_id"]);

                            // Загрузка изображения
                            if (!string.IsNullOrEmpty(currentImagePath) && File.Exists(currentImagePath))
                            {
                                pictureBox.Image = Image.FromFile(currentImagePath);
                            }
                            else
                            {
                                pictureBox.Image = null;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных товара: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetComboValue(ComboBox combo, object value)
        {
            for (int i = 0; i < combo.Items.Count; i++)
            {
                DataRowView drv = combo.Items[i] as DataRowView;
                if (drv != null && drv[combo.ValueMember].ToString() == value.ToString())
                {
                    combo.SelectedIndex = i;
                    break;
                }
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
                        newImagePath = Path.Combine(imagesDir, fileName);
                        resized.Save(newImagePath, System.Drawing.Imaging.ImageFormat.Jpeg);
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
                        string updateProductSql = @"
                            UPDATE products 
                            SET name = @name, description = @description, price = @price, 
                                category_id = @category_id, brand_id = @brand_id, 
                                supplier_id = @supplier_id, unit_id = @unit_id, 
                                discount = @discount, image_path = @image_path, updated_at = NOW()
                            WHERE product_id = @product_id";

                        using (NpgsqlCommand cmd = new NpgsqlCommand(updateProductSql, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@product_id", productId);
                            cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                            cmd.Parameters.AddWithValue("@description", txtDescription.Text.Trim());
                            cmd.Parameters.AddWithValue("@price", numPrice.Value);
                            cmd.Parameters.AddWithValue("@category_id", cmbCategory.SelectedValue);
                            cmd.Parameters.AddWithValue("@brand_id", cmbBrand.SelectedValue);
                            cmd.Parameters.AddWithValue("@supplier_id", cmbSupplier.SelectedValue);
                            cmd.Parameters.AddWithValue("@unit_id", cmbUnit.SelectedValue);
                            cmd.Parameters.AddWithValue("@discount", numDiscount.Value);
                            cmd.Parameters.AddWithValue("@image_path", newImagePath ?? currentImagePath ?? "");
                            cmd.ExecuteNonQuery();
                        }

                        // Обновление остатков
                        string updateStockSql = @"
                            UPDATE stock SET quantity = @quantity 
                            WHERE product_id = @product_id AND size_id = 1";
                        using (NpgsqlCommand stockCmd = new NpgsqlCommand(updateStockSql, conn, transaction))
                        {
                            stockCmd.Parameters.AddWithValue("@product_id", productId);
                            stockCmd.Parameters.AddWithValue("@quantity", (int)numQuantity.Value);
                            if (stockCmd.ExecuteNonQuery() == 0)
                            {
                                string insertStockSql = "INSERT INTO stock (product_id, size_id, quantity) VALUES (@product_id, 1, @quantity)";
                                using (NpgsqlCommand insertCmd = new NpgsqlCommand(insertStockSql, conn, transaction))
                                {
                                    insertCmd.Parameters.AddWithValue("@product_id", productId);
                                    insertCmd.Parameters.AddWithValue("@quantity", (int)numQuantity.Value);
                                    insertCmd.ExecuteNonQuery();
                                }
                            }
                        }

                        transaction.Commit();
                    }
                }

                // Удаление старого изображения, если было заменено
                if (newImagePath != null && !string.IsNullOrEmpty(currentImagePath) && File.Exists(currentImagePath))
                {
                    File.Delete(currentImagePath);
                }

                MessageBox.Show("Товар успешно обновлён", "Информация",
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

        private void toolTip_Popup(object sender, PopupEventArgs e)
        {

        }

        private void cmbBrand_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}