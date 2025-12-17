namespace SupplyManagement
{
    partial class ListSP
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
            dgvSP = new DataGridView();
            mASPDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            mALOAIDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            tENSPDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            nSXDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            hSDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            dVTDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            gIABANDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            mANCCDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            sOLUONGNHAPDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            sOLUONGBANDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            sOLUONGTONDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            vTONKHOBindingSource = new BindingSource(components);
            panel2 = new Panel();
            btnTimKiem = new Button();
            txtTimKiem = new TextBox();
            cboLoaiSP = new ComboBox();
            label6 = new Label();
            groupBox1 = new GroupBox();
            btnViewListHSD = new Button();
            txtHetHang = new TextBox();
            label4 = new Label();
            txtHetHan = new TextBox();
            label3 = new Label();
            txtCountSP = new TextBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvSP).BeginInit();
            ((System.ComponentModel.ISupportInitialize)vTONKHOBindingSource).BeginInit();
            panel2.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvSP
            // 
            dgvSP.AllowUserToAddRows = false;
            dgvSP.AllowUserToDeleteRows = false;
            dgvSP.AutoGenerateColumns = false;
            dgvSP.BackgroundColor = SystemColors.Info;
            dgvSP.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSP.Columns.AddRange(new DataGridViewColumn[] { mASPDataGridViewTextBoxColumn, mALOAIDataGridViewTextBoxColumn, tENSPDataGridViewTextBoxColumn, nSXDataGridViewTextBoxColumn, hSDDataGridViewTextBoxColumn, dVTDataGridViewTextBoxColumn, gIABANDataGridViewTextBoxColumn, mANCCDataGridViewTextBoxColumn, sOLUONGNHAPDataGridViewTextBoxColumn, sOLUONGBANDataGridViewTextBoxColumn, sOLUONGTONDataGridViewTextBoxColumn });
            dgvSP.DataSource = vTONKHOBindingSource;
            dgvSP.Dock = DockStyle.Fill;
            dgvSP.Location = new Point(0, 165);
            dgvSP.Name = "dgvSP";
            dgvSP.ReadOnly = true;
            dgvSP.Size = new Size(1132, 487);
            dgvSP.TabIndex = 4;
            // 
            // mASPDataGridViewTextBoxColumn
            // 
            mASPDataGridViewTextBoxColumn.DataPropertyName = "MASP";
            mASPDataGridViewTextBoxColumn.HeaderText = "MASP";
            mASPDataGridViewTextBoxColumn.Name = "mASPDataGridViewTextBoxColumn";
            mASPDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // mALOAIDataGridViewTextBoxColumn
            // 
            mALOAIDataGridViewTextBoxColumn.DataPropertyName = "MALOAI";
            mALOAIDataGridViewTextBoxColumn.HeaderText = "MALOAI";
            mALOAIDataGridViewTextBoxColumn.Name = "mALOAIDataGridViewTextBoxColumn";
            mALOAIDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // tENSPDataGridViewTextBoxColumn
            // 
            tENSPDataGridViewTextBoxColumn.DataPropertyName = "TENSP";
            tENSPDataGridViewTextBoxColumn.HeaderText = "TENSP";
            tENSPDataGridViewTextBoxColumn.Name = "tENSPDataGridViewTextBoxColumn";
            tENSPDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // nSXDataGridViewTextBoxColumn
            // 
            nSXDataGridViewTextBoxColumn.DataPropertyName = "NSX";
            nSXDataGridViewTextBoxColumn.HeaderText = "NSX";
            nSXDataGridViewTextBoxColumn.Name = "nSXDataGridViewTextBoxColumn";
            nSXDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // hSDDataGridViewTextBoxColumn
            // 
            hSDDataGridViewTextBoxColumn.DataPropertyName = "HSD";
            hSDDataGridViewTextBoxColumn.HeaderText = "HSD";
            hSDDataGridViewTextBoxColumn.Name = "hSDDataGridViewTextBoxColumn";
            hSDDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // dVTDataGridViewTextBoxColumn
            // 
            dVTDataGridViewTextBoxColumn.DataPropertyName = "DVT";
            dVTDataGridViewTextBoxColumn.HeaderText = "DVT";
            dVTDataGridViewTextBoxColumn.Name = "dVTDataGridViewTextBoxColumn";
            dVTDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // gIABANDataGridViewTextBoxColumn
            // 
            gIABANDataGridViewTextBoxColumn.DataPropertyName = "GIABAN";
            gIABANDataGridViewTextBoxColumn.HeaderText = "GIABAN";
            gIABANDataGridViewTextBoxColumn.Name = "gIABANDataGridViewTextBoxColumn";
            gIABANDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // mANCCDataGridViewTextBoxColumn
            // 
            mANCCDataGridViewTextBoxColumn.DataPropertyName = "MANCC";
            mANCCDataGridViewTextBoxColumn.HeaderText = "MANCC";
            mANCCDataGridViewTextBoxColumn.Name = "mANCCDataGridViewTextBoxColumn";
            mANCCDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // sOLUONGNHAPDataGridViewTextBoxColumn
            // 
            sOLUONGNHAPDataGridViewTextBoxColumn.DataPropertyName = "SOLUONGNHAP";
            sOLUONGNHAPDataGridViewTextBoxColumn.HeaderText = "SOLUONGNHAP";
            sOLUONGNHAPDataGridViewTextBoxColumn.Name = "sOLUONGNHAPDataGridViewTextBoxColumn";
            sOLUONGNHAPDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // sOLUONGBANDataGridViewTextBoxColumn
            // 
            sOLUONGBANDataGridViewTextBoxColumn.DataPropertyName = "SOLUONGBAN";
            sOLUONGBANDataGridViewTextBoxColumn.HeaderText = "SOLUONGBAN";
            sOLUONGBANDataGridViewTextBoxColumn.Name = "sOLUONGBANDataGridViewTextBoxColumn";
            sOLUONGBANDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // sOLUONGTONDataGridViewTextBoxColumn
            // 
            sOLUONGTONDataGridViewTextBoxColumn.DataPropertyName = "SOLUONGTON";
            sOLUONGTONDataGridViewTextBoxColumn.HeaderText = "SOLUONGTON";
            sOLUONGTONDataGridViewTextBoxColumn.Name = "sOLUONGTONDataGridViewTextBoxColumn";
            sOLUONGTONDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // vTONKHOBindingSource
            // 
            vTONKHOBindingSource.DataSource = typeof(Models.V_TONKHO);
            // 
            // panel2
            // 
            panel2.BackColor = Color.Transparent;
            panel2.Controls.Add(btnTimKiem);
            panel2.Controls.Add(txtTimKiem);
            panel2.Controls.Add(cboLoaiSP);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(groupBox1);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1132, 165);
            panel2.TabIndex = 3;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(731, 122);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(75, 23);
            btnTimKiem.TabIndex = 17;
            btnTimKiem.Text = "Tìm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click_1;
            // 
            // txtTimKiem
            // 
            txtTimKiem.BackColor = Color.White;
            txtTimKiem.Location = new Point(812, 122);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(299, 23);
            txtTimKiem.TabIndex = 16;
            // 
            // cboLoaiSP
            // 
            cboLoaiSP.FormattingEnabled = true;
            cboLoaiSP.Location = new Point(836, 67);
            cboLoaiSP.Name = "cboLoaiSP";
            cboLoaiSP.Size = new Size(189, 23);
            cboLoaiSP.TabIndex = 15;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(745, 70);
            label6.Name = "label6";
            label6.Size = new Size(85, 15);
            label6.TabIndex = 14;
            label6.Text = "Loại Sản Phẩm";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnViewListHSD);
            groupBox1.Controls.Add(txtHetHang);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtHetHan);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtCountSP);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(6, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(491, 156);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            // 
            // btnViewListHSD
            // 
            btnViewListHSD.Location = new Point(377, 82);
            btnViewListHSD.Name = "btnViewListHSD";
            btnViewListHSD.Size = new Size(84, 44);
            btnViewListHSD.TabIndex = 18;
            btnViewListHSD.Text = "Xem Danh Sách";
            btnViewListHSD.UseVisualStyleBackColor = true;
            btnViewListHSD.Click += btnViewListHSD_Click;
            // 
            // txtHetHang
            // 
            txtHetHang.BackColor = Color.White;
            txtHetHang.Location = new Point(246, 115);
            txtHetHang.Name = "txtHetHang";
            txtHetHang.ReadOnly = true;
            txtHetHang.Size = new Size(100, 23);
            txtHetHang.TabIndex = 17;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Red;
            label4.Location = new Point(160, 117);
            label4.Name = "label4";
            label4.Size = new Size(80, 21);
            label4.TabIndex = 16;
            label4.Text = "Hết hàng";
            // 
            // txtHetHan
            // 
            txtHetHan.BackColor = Color.White;
            txtHetHan.Location = new Point(246, 72);
            txtHetHan.Name = "txtHetHan";
            txtHetHan.ReadOnly = true;
            txtHetHan.Size = new Size(100, 23);
            txtHetHan.TabIndex = 15;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Red;
            label3.Location = new Point(22, 72);
            label3.Name = "label3";
            label3.Size = new Size(218, 21);
            label3.TabIndex = 14;
            label3.Text = "Sản Phẩm Hết Hạn sử dụng";
            // 
            // txtCountSP
            // 
            txtCountSP.BackColor = Color.White;
            txtCountSP.Location = new Point(246, 25);
            txtCountSP.Name = "txtCountSP";
            txtCountSP.ReadOnly = true;
            txtCountSP.Size = new Size(100, 23);
            txtCountSP.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(111, 27);
            label2.Name = "label2";
            label2.Size = new Size(129, 21);
            label2.TabIndex = 12;
            label2.Text = "Tổng Sản Phẩm";
            // 
            // ListSP
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvSP);
            Controls.Add(panel2);
            Name = "ListSP";
            Size = new Size(1132, 652);
            ((System.ComponentModel.ISupportInitialize)dgvSP).EndInit();
            ((System.ComponentModel.ISupportInitialize)vTONKHOBindingSource).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvSP;
        private Panel panel2;
        private GroupBox groupBox1;
        private TextBox txtHetHang;
        private Label label4;
        private TextBox txtHetHan;
        private Label label3;
        private TextBox txtCountSP;
        private Label label2;
        private ComboBox cboLoaiSP;
        private Label label6;
        private DataGridViewTextBoxColumn mASPDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn mALOAIDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn tENSPDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nSXDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn hSDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn dVTDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn gIABANDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn mANCCDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn sOLUONGNHAPDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn sOLUONGBANDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn sOLUONGTONDataGridViewTextBoxColumn;
        private BindingSource vTONKHOBindingSource;
        private Button btnViewListHSD;
        private Button btnTimKiem;
        private TextBox txtTimKiem;
    }
}
