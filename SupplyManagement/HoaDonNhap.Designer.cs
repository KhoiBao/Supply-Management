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
            panel1 = new Panel();
            label3 = new Label();
            groupBox1 = new GroupBox();
            panel2 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cHITIETHDNHAPBindingSource).BeginInit();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // btnAddRow
            // 
            btnAddRow.Location = new Point(16, 37);
            btnAddRow.Name = "btnAddRow";
            btnAddRow.Size = new Size(75, 23);
            btnAddRow.TabIndex = 0;
            btnAddRow.Text = "Add";
            btnAddRow.UseVisualStyleBackColor = true;
            // 
            // txtMaHDNhap
            // 
            txtMaHDNhap.Location = new Point(773, 84);
            txtMaHDNhap.Name = "txtMaHDNhap";
            txtMaHDNhap.Size = new Size(113, 23);
            txtMaHDNhap.TabIndex = 1;
            // 
            // dgvChiTiet
            // 
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChiTiet.Location = new Point(111, 29);
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.Size = new Size(886, 419);
            dgvChiTiet.TabIndex = 2;
            // 
            // cHITIETHDNHAPBindingSource
            // 
            cHITIETHDNHAPBindingSource.DataSource = typeof(Models.CHITIETHDNHAP);
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(737, 21);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 3;
            // 
            // cbNCC
            // 
            cbNCC.FormattingEnabled = true;
            cbNCC.Location = new Point(197, 92);
            cbNCC.Name = "cbNCC";
            cbNCC.Size = new Size(281, 23);
            cbNCC.TabIndex = 4;
            // 
            // btnRemoveRow
            // 
            btnRemoveRow.Location = new Point(16, 90);
            btnRemoveRow.Name = "btnRemoveRow";
            btnRemoveRow.Size = new Size(75, 23);
            btnRemoveRow.TabIndex = 5;
            btnRemoveRow.Text = "remove";
            btnRemoveRow.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(16, 150);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 6;
            btnSave.Text = "save";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(619, 19);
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
            label2.Location = new Point(619, 84);
            label2.Name = "label2";
            label2.Size = new Size(148, 25);
            label2.TabIndex = 8;
            label2.Text = "Mã Phiếu Nhập";
            // 
            // panel1
            // 
            panel1.Controls.Add(cbNCC);
            panel1.Controls.Add(groupBox1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1000, 132);
            panel1.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(24, 84);
            label3.Name = "label3";
            label3.Size = new Size(140, 25);
            label3.TabIndex = 12;
            label3.Text = "Nhà Cung Cấp";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(dateTimePicker1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtMaHDNhap);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(27, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(957, 123);
            groupBox1.TabIndex = 13;
            groupBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(dgvChiTiet);
            panel2.Controls.Add(btnSave);
            panel2.Controls.Add(btnRemoveRow);
            panel2.Controls.Add(btnAddRow);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 132);
            panel2.Name = "panel2";
            panel2.Size = new Size(1000, 462);
            panel2.TabIndex = 11;
            // 
            // HoaDonNhap
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "HoaDonNhap";
            Size = new Size(1000, 594);
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            ((System.ComponentModel.ISupportInitialize)cHITIETHDNHAPBindingSource).EndInit();
            panel1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel2.ResumeLayout(false);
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
        private Panel panel1;
        private Panel panel2;
        private Label label3;
        private GroupBox groupBox1;
    }
}
