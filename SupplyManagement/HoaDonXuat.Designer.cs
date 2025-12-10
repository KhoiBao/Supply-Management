namespace SupplyManagement
{
    partial class HoaDonXuat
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
            dgvChiTietXuat = new DataGridView();
            btnSave = new Button();
            btnRemoveRow = new Button();
            btnAddRow = new Button();
            panel1 = new Panel();
            panel2 = new Panel();
            label1 = new Label();
            label2 = new Label();
            dateTimePicker1 = new DateTimePicker();
            txtMaHDXuat = new TextBox();
            label3 = new Label();
            cbNCC = new ComboBox();
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietXuat).BeginInit();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvChiTietXuat
            // 
            dgvChiTietXuat.AllowUserToDeleteRows = false;
            dgvChiTietXuat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChiTietXuat.Location = new Point(135, 156);
            dgvChiTietXuat.Name = "dgvChiTietXuat";
            dgvChiTietXuat.Size = new Size(886, 419);
            dgvChiTietXuat.TabIndex = 8;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(40, 277);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 10;
            btnSave.Text = "save";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnRemoveRow
            // 
            btnRemoveRow.Location = new Point(40, 217);
            btnRemoveRow.Name = "btnRemoveRow";
            btnRemoveRow.Size = new Size(75, 23);
            btnRemoveRow.TabIndex = 9;
            btnRemoveRow.Text = "remove";
            btnRemoveRow.UseVisualStyleBackColor = true;
            // 
            // btnAddRow
            // 
            btnAddRow.Location = new Point(40, 164);
            btnAddRow.Name = "btnAddRow";
            btnAddRow.Size = new Size(75, 23);
            btnAddRow.TabIndex = 7;
            btnAddRow.Text = "Add";
            btnAddRow.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(groupBox1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1115, 135);
            panel1.TabIndex = 11;
            // 
            // panel2
            // 
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1115, 655);
            panel2.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(182, 15);
            label1.Name = "label1";
            label1.Size = new Size(112, 25);
            label1.TabIndex = 16;
            label1.Text = "Ngày Nhập";
            label1.TextAlign = ContentAlignment.TopRight;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(149, 50);
            label2.Name = "label2";
            label2.Size = new Size(148, 25);
            label2.TabIndex = 17;
            label2.Text = "Mã Phiếu Nhập";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(300, 17);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 14;
            // 
            // txtMaHDXuat
            // 
            txtMaHDXuat.Location = new Point(300, 50);
            txtMaHDXuat.Name = "txtMaHDXuat";
            txtMaHDXuat.Size = new Size(100, 23);
            txtMaHDXuat.TabIndex = 13;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(154, 82);
            label3.Name = "label3";
            label3.Size = new Size(140, 25);
            label3.TabIndex = 18;
            label3.Text = "Nhà Cung Cấp";
            // 
            // cbNCC
            // 
            cbNCC.FormattingEnabled = true;
            cbNCC.Location = new Point(300, 87);
            cbNCC.Name = "cbNCC";
            cbNCC.Size = new Size(475, 23);
            cbNCC.TabIndex = 15;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(cbNCC);
            groupBox1.Controls.Add(dateTimePicker1);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtMaHDXuat);
            groupBox1.Location = new Point(101, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(932, 127);
            groupBox1.TabIndex = 19;
            groupBox1.TabStop = false;
            // 
            // HoaDonXuat
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(dgvChiTietXuat);
            Controls.Add(btnSave);
            Controls.Add(btnRemoveRow);
            Controls.Add(btnAddRow);
            Controls.Add(panel2);
            Name = "HoaDonXuat";
            Size = new Size(1115, 655);
            ((System.ComponentModel.ISupportInitialize)dgvChiTietXuat).EndInit();
            panel1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvChiTietXuat;
        private Button btnSave;
        private Button btnRemoveRow;
        private Button btnAddRow;
        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private Label label2;
        private DateTimePicker dateTimePicker1;
        private TextBox txtMaHDXuat;
        private Label label3;
        private ComboBox cbNCC;
        private GroupBox groupBox1;
    }
}
