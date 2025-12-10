namespace SupplyManagement
{
    partial class LogNhapXuat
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            label2 = new Label();
            label1 = new Label();
            btnFilter = new Button();
            dtpToDate = new DateTimePicker();
            dtpFromDate = new DateTimePicker();
            dgvNhap = new DataGridView();
            tabPage2 = new TabPage();
            dgvXuat = new DataGridView();
            label3 = new Label();
            label4 = new Label();
            button1 = new Button();
            dtpToDate2 = new DateTimePicker();
            dtpFromDate2 = new DateTimePicker();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhap).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvXuat).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1072, 513);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(btnFilter);
            tabPage1.Controls.Add(dtpToDate);
            tabPage1.Controls.Add(dtpFromDate);
            tabPage1.Controls.Add(dgvNhap);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1064, 485);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Danh sách hóa đơn nhập";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(741, 110);
            label2.Name = "label2";
            label2.Size = new Size(28, 15);
            label2.TabIndex = 5;
            label2.Text = "Đến";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(741, 24);
            label1.Name = "label1";
            label1.Size = new Size(21, 15);
            label1.TabIndex = 4;
            label1.Text = "Từ";
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(741, 180);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(75, 23);
            btnFilter.TabIndex = 3;
            btnFilter.Text = "Lọc";
            btnFilter.UseVisualStyleBackColor = true;
            // 
            // dtpToDate
            // 
            dtpToDate.Location = new Point(775, 110);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(200, 23);
            dtpToDate.TabIndex = 2;
            // 
            // dtpFromDate
            // 
            dtpFromDate.Location = new Point(775, 18);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(200, 23);
            dtpFromDate.TabIndex = 1;
            // 
            // dgvNhap
            // 
            dgvNhap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhap.Location = new Point(17, 24);
            dgvNhap.Name = "dgvNhap";
            dgvNhap.Size = new Size(703, 397);
            dgvNhap.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(label3);
            tabPage2.Controls.Add(label4);
            tabPage2.Controls.Add(button1);
            tabPage2.Controls.Add(dtpToDate2);
            tabPage2.Controls.Add(dtpFromDate2);
            tabPage2.Controls.Add(dgvXuat);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1064, 485);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Danh sách hóa đơn xuất";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvXuat
            // 
            dgvXuat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvXuat.Location = new Point(16, 24);
            dgvXuat.Name = "dgvXuat";
            dgvXuat.Size = new Size(703, 397);
            dgvXuat.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(733, 144);
            label3.Name = "label3";
            label3.Size = new Size(28, 15);
            label3.TabIndex = 10;
            label3.Text = "Đến";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(733, 58);
            label4.Name = "label4";
            label4.Size = new Size(21, 15);
            label4.TabIndex = 9;
            label4.Text = "Từ";
            // 
            // button1
            // 
            button1.Location = new Point(733, 214);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 8;
            button1.Text = "Lọc";
            button1.UseVisualStyleBackColor = true;
            // 
            // dtpToDate2
            // 
            dtpToDate2.Location = new Point(767, 138);
            dtpToDate2.Name = "dtpToDate2";
            dtpToDate2.Size = new Size(200, 23);
            dtpToDate2.TabIndex = 7;
            // 
            // dtpFromDate2
            // 
            dtpFromDate2.Location = new Point(767, 52);
            dtpFromDate2.Name = "dtpFromDate2";
            dtpFromDate2.Size = new Size(200, 23);
            dtpFromDate2.TabIndex = 6;
            // 
            // LogNhapXuat
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tabControl1);
            Name = "LogNhapXuat";
            Size = new Size(1072, 513);
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhap).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvXuat).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private DataGridView dgvNhap;
        private TabPage tabPage2;
        private DataGridView dgvXuat;
        private Button btnFilter;
        private DateTimePicker dtpToDate;
        private DateTimePicker dtpFromDate;
        private Label label2;
        private Label label1;
        private Label label3;
        private Label label4;
        private Button button1;
        private DateTimePicker dtpToDate2;
        private DateTimePicker dtpFromDate2;
    }
}
