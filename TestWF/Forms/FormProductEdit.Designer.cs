namespace TestWF.Forms
{
    partial class FormProductEdit
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.Button btnLoadImage;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.ComboBox cmbBrand;
        private System.Windows.Forms.ComboBox cmbSupplier;
        private System.Windows.Forms.NumericUpDown numPrice;
        private System.Windows.Forms.ComboBox cmbUnit;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.NumericUpDown numDiscount;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.Label lblImage;
        private System.Windows.Forms.ToolTip toolTip;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pictureBox = new PictureBox();
            btnLoadImage = new Button();
            txtId = new TextBox();
            txtName = new TextBox();
            cmbCategory = new ComboBox();
            txtDescription = new TextBox();
            cmbBrand = new ComboBox();
            cmbSupplier = new ComboBox();
            numPrice = new NumericUpDown();
            cmbUnit = new ComboBox();
            numQuantity = new NumericUpDown();
            numDiscount = new NumericUpDown();
            btnSave = new Button();
            btnCancel = new Button();
            lblId = new Label();
            lblName = new Label();
            lblCategory = new Label();
            lblDescription = new Label();
            lblBrand = new Label();
            lblSupplier = new Label();
            lblPrice = new Label();
            lblUnit = new Label();
            lblQuantity = new Label();
            lblDiscount = new Label();
            lblImage = new Label();
            toolTip = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDiscount).BeginInit();
            SuspendLayout();
            // 
            // pictureBox
            // 
            pictureBox.BorderStyle = BorderStyle.FixedSingle;
            pictureBox.Location = new Point(15, 44);
            pictureBox.Margin = new Padding(3, 4, 3, 4);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(300, 250);
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox.TabIndex = 1;
            pictureBox.TabStop = false;
            // 
            // btnLoadImage
            // 
            btnLoadImage.Location = new Point(100, 300);
            btnLoadImage.Margin = new Padding(3, 4, 3, 4);
            btnLoadImage.Name = "btnLoadImage";
            btnLoadImage.Size = new Size(120, 38);
            btnLoadImage.TabIndex = 2;
            btnLoadImage.Text = "Заменить фото";
            btnLoadImage.UseVisualStyleBackColor = true;
            btnLoadImage.Click += btnLoadImage_Click;
            // 
            // txtId
            // 
            txtId.BackColor = SystemColors.ControlLight;
            txtId.Location = new Point(500, 41);
            txtId.Margin = new Padding(3, 4, 3, 4);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(100, 27);
            txtId.TabIndex = 4;
            toolTip.SetToolTip(txtId, "ID товара (автоматически)");
            // 
            // txtName
            // 
            txtName.Location = new Point(500, 85);
            txtName.Margin = new Padding(3, 4, 3, 4);
            txtName.Name = "txtName";
            txtName.Size = new Size(300, 27);
            txtName.TabIndex = 6;
            toolTip.SetToolTip(txtName, "Введите наименование товара");
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Location = new Point(500, 128);
            cmbCategory.Margin = new Padding(3, 4, 3, 4);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(300, 28);
            cmbCategory.TabIndex = 8;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(500, 172);
            txtDescription.Margin = new Padding(3, 4, 3, 4);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(300, 74);
            txtDescription.TabIndex = 10;
            // 
            // cmbBrand
            // 
            cmbBrand.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBrand.Location = new Point(500, 262);
            cmbBrand.Margin = new Padding(3, 4, 3, 4);
            cmbBrand.Name = "cmbBrand";
            cmbBrand.Size = new Size(300, 28);
            cmbBrand.TabIndex = 12;
            cmbBrand.SelectedIndexChanged += cmbBrand_SelectedIndexChanged;
            // 
            // cmbSupplier
            // 
            cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSupplier.Location = new Point(500, 300);
            cmbSupplier.Margin = new Padding(3, 4, 3, 4);
            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.Size = new Size(300, 28);
            cmbSupplier.TabIndex = 14;
            // 
            // numPrice
            // 
            numPrice.DecimalPlaces = 2;
            numPrice.Location = new Point(100, 360);
            numPrice.Margin = new Padding(3, 4, 3, 4);
            numPrice.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            numPrice.Name = "numPrice";
            numPrice.Size = new Size(120, 27);
            numPrice.TabIndex = 16;
            toolTip.SetToolTip(numPrice, "Введите цену товара (не отрицательное число)");
            // 
            // cmbUnit
            // 
            cmbUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUnit.Location = new Point(362, 359);
            cmbUnit.Margin = new Padding(3, 4, 3, 4);
            cmbUnit.Name = "cmbUnit";
            cmbUnit.Size = new Size(120, 28);
            cmbUnit.TabIndex = 18;
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(600, 360);
            numQuantity.Margin = new Padding(3, 4, 3, 4);
            numQuantity.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(100, 27);
            numQuantity.TabIndex = 20;
            toolTip.SetToolTip(numQuantity, "Введите количество на складе (целое число)");
            // 
            // numDiscount
            // 
            numDiscount.Location = new Point(790, 360);
            numDiscount.Margin = new Padding(3, 4, 3, 4);
            numDiscount.Name = "numDiscount";
            numDiscount.Size = new Size(80, 27);
            numDiscount.TabIndex = 22;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.LightGreen;
            btnSave.Location = new Point(500, 450);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 44);
            btnSave.TabIndex = 23;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(620, 450);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 44);
            btnCancel.TabIndex = 24;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(340, 44);
            lblId.Name = "lblId";
            lblId.Size = new Size(27, 20);
            lblId.TabIndex = 3;
            lblId.Text = "ID:";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(340, 88);
            lblName.Name = "lblName";
            lblName.Size = new Size(119, 20);
            lblName.TabIndex = 5;
            lblName.Text = "Наименование:";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(340, 131);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(84, 20);
            lblCategory.TabIndex = 7;
            lblCategory.Text = "Категория:";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(340, 175);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(82, 20);
            lblDescription.TabIndex = 9;
            lblDescription.Text = "Описание:";
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Location = new Point(340, 262);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(121, 20);
            lblBrand.TabIndex = 11;
            lblBrand.Text = "Производитель:";
            // 
            // lblSupplier
            // 
            lblSupplier.AutoSize = true;
            lblSupplier.Location = new Point(340, 306);
            lblSupplier.Name = "lblSupplier";
            lblSupplier.Size = new Size(89, 20);
            lblSupplier.TabIndex = 13;
            lblSupplier.Text = "Поставщик:";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(15, 362);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(48, 20);
            lblPrice.TabIndex = 15;
            lblPrice.Text = "Цена:";
            // 
            // lblUnit
            // 
            lblUnit.AutoSize = true;
            lblUnit.Location = new Point(250, 362);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(106, 20);
            lblUnit.TabIndex = 17;
            lblUnit.Text = "Единица изм.:";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(500, 362);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(93, 20);
            lblQuantity.TabIndex = 19;
            lblQuantity.Text = "Количество:";
            // 
            // lblDiscount
            // 
            lblDiscount.AutoSize = true;
            lblDiscount.Location = new Point(720, 362);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new Size(60, 20);
            lblDiscount.TabIndex = 21;
            lblDiscount.Text = "Скидка:";
            // 
            // lblImage
            // 
            lblImage.AutoSize = true;
            lblImage.Location = new Point(15, 19);
            lblImage.Name = "lblImage";
            lblImage.Size = new Size(47, 20);
            lblImage.TabIndex = 0;
            lblImage.Text = "Фото:";
            // 
            // toolTip
            // 
            toolTip.Popup += toolTip_Popup;
            // 
            // FormProductEdit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(915, 526);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(numDiscount);
            Controls.Add(lblDiscount);
            Controls.Add(numQuantity);
            Controls.Add(lblQuantity);
            Controls.Add(cmbUnit);
            Controls.Add(lblUnit);
            Controls.Add(numPrice);
            Controls.Add(lblPrice);
            Controls.Add(cmbSupplier);
            Controls.Add(lblSupplier);
            Controls.Add(cmbBrand);
            Controls.Add(lblBrand);
            Controls.Add(txtDescription);
            Controls.Add(lblDescription);
            Controls.Add(cmbCategory);
            Controls.Add(lblCategory);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(txtId);
            Controls.Add(lblId);
            Controls.Add(btnLoadImage);
            Controls.Add(pictureBox);
            Controls.Add(lblImage);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormProductEdit";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Редактирование товара";
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDiscount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}