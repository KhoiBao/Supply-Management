namespace SupplyManagement
{
    partial class HoaDonNhap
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnAddRow = new Button();
            txtMaHDNhap = new TextBox();
            dgvChiTiet = new DataGridView();
            cHITIETHDNHAPBindingSource = new BindingSource(components);
            dateTimePicker1 = new DateTimePicker();
            cbNCC = new ComboBox();
            btnRemoveRow = new Button();
            btnSave = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            panel2 = new Panel();
            cboLoaiSP = new ComboBox();
            label11 = new Label();
            label9 = new Label();
            textBox6 = new TextBox();
            label8 = new Label();
            textBox5 = new TextBox();
            label7 = new Label();
            textBox4 = new TextBox();
            label6 = new Label();
            textBox3 = new TextBox();
            label5 = new Label();
            textBox2 = new TextBox();
            label4 = new Label();
            textBox1 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cHITIETHDNHAPBindingSource).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // btnAddRow
            // 
            btnAddRow.Location = new Point(15, 550);
            btnAddRow.Name = "btnAddRow";
            btnAddRow.Size = new Size(95, 48);
            btnAddRow.TabIndex = 0;
            btnAddRow.Text = "Add";
            btnAddRow.UseVisualStyleBackColor = true;
            // 
            // txtMaHDNhap
            // 
            txtMaHDNhap.Location = new Point(169, 16);
            txtMaHDNhap.Name = "txtMaHDNhap";
            txtMaHDNhap.Size = new Size(200, 23);
            txtMaHDNhap.TabIndex = 1;
            // 
            // dgvChiTiet
            // 
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChiTiet.Location = new Point(391, 3);
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.Size = new Size(775, 610);
            dgvChiTiet.TabIndex = 2;
            // 
            // cHITIETHDNHAPBindingSource
            // 
            cHITIETHDNHAPBindingSource.DataSource = typeof(Models.CHITIETHDNHAP);
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(169, 98);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 3;
            // 
            // cbNCC
            // 
            cbNCC.FormattingEnabled = true;
            cbNCC.Location = new Point(169, 60);
            cbNCC.Name = "cbNCC";
            cbNCC.Size = new Size(200, 23);
            cbNCC.TabIndex = 4;
            // 
            // btnRemoveRow
            // 
            btnRemoveRow.Location = new Point(129, 550);
            btnRemoveRow.Name = "btnRemoveRow";
            btnRemoveRow.Size = new Size(93, 48);
            btnRemoveRow.TabIndex = 5;
            btnRemoveRow.Text = "remove";
            btnRemoveRow.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(251, 550);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(89, 48);
            btnSave.TabIndex = 6;
            btnSave.Text = "save";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(43, 98);
            label1.Name = "label1";
            label1.Size = new Size(112, 25);
            label1.TabIndex = 7;
            label1.Text = "Ngày Nhập";
            label1.TextAlign = ContentAlignment.TopRight;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(15, 14);
            label2.Name = "label2";
            label2.Size = new Size(148, 25);
            label2.TabIndex = 8;
            label2.Text = "Mã Phiếu Nhập";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(15, 60);
            label3.Name = "label3";
            label3.Size = new Size(140, 25);
            label3.TabIndex = 12;
            label3.Text = "Nhà Cung Cấp";
            // 
            // panel2
            // 
            panel2.Controls.Add(cboLoaiSP);
            panel2.Controls.Add(label11);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(textBox6);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(textBox5);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(textBox4);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(textBox3);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(textBox2);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(textBox1);
            panel2.Controls.Add(btnAddRow);
            panel2.Controls.Add(dateTimePicker1);
            panel2.Controls.Add(btnRemoveRow);
            panel2.Controls.Add(btnSave);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(txtMaHDNhap);
            panel2.Controls.Add(cbNCC);
            panel2.Controls.Add(dgvChiTiet);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1169, 613);
            panel2.TabIndex = 11;
            // 
            // cboLoaiSP
            // 
            cboLoaiSP.FormattingEnabled = true;
            cboLoaiSP.Location = new Point(169, 227);
            cboLoaiSP.Name = "cboLoaiSP";
            cboLoaiSP.Size = new Size(200, 23);
            cboLoaiSP.TabIndex = 29;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(22, 227);
            label11.Name = "label11";
            label11.Size = new Size(139, 25);
            label11.TabIndex = 28;
            label11.Text = "Loại sản phẩm";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(26, 311);
            label9.Name = "label9";
            label9.Size = new Size(132, 25);
            label9.TabIndex = 24;
            label9.Text = "Đơn giá nhập";
            // 
            // textBox6
            // 
            textBox6.Location = new Point(165, 311);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(204, 23);
            textBox6.TabIndex = 23;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(76, 414);
            label8.Name = "label8";
            label8.Size = new Size(79, 25);
            label8.TabIndex = 22;
            label8.Text = "Ghi chú";
            // 
            // textBox5
            // 
            textBox5.Location = new Point(165, 414);
            textBox5.Multiline = true;
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(204, 111);
            textBox5.TabIndex = 21;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(53, 348);
            label7.Name = "label7";
            label7.Size = new Size(106, 25);
            label7.TabIndex = 20;
            label7.Text = "Thành tiền";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(165, 348);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(204, 23);
            textBox4.TabIndex = 19;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(19, 262);
            label6.Name = "label6";
            label6.Size = new Size(144, 25);
            label6.TabIndex = 18;
            label6.Text = "Số lượng nhập";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(169, 262);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(200, 23);
            textBox3.TabIndex = 17;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(22, 179);
            label5.Name = "label5";
            label5.Size = new Size(136, 25);
            label5.TabIndex = 16;
            label5.Text = "Tên Sản Phẩm";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(169, 179);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(200, 23);
            textBox2.TabIndex = 15;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(22, 140);
            label4.Name = "label4";
            label4.Size = new Size(133, 25);
            label4.TabIndex = 14;
            label4.Text = "Mã Sản Phẩm";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(169, 140);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(200, 23);
            textBox1.TabIndex = 13;
            // 
            // HoaDonNhap
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Name = "HoaDonNhap";
            Size = new Size(1169, 613);
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            ((System.ComponentModel.ISupportInitialize)cHITIETHDNHAPBindingSource).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnAddRow;
        private TextBox txtMaHDNhap;
        private DataGridView dgvChiTiet;
        private DateTimePicker dateTimePicker1;
        private ComboBox cbNCC;
        private Button btnRemoveRow;
        private Button btnSave;
        private BindingSource cHITIETHDNHAPBindingSource;
        private Label label1;
        private Label label2;
        private Panel panel2;
        private Label label3;
        private Label label4;
        private TextBox textBox1;
        private Label label8;
        private TextBox textBox5;
        private Label label7;
        private TextBox textBox4;
        private Label label6;
        private TextBox textBox3;
        private Label label5;
        private TextBox textBox2;
        private Label label9;
        private TextBox textBox6;
        private ComboBox cboLoaiSP;
        private Label label11;
    }
}
