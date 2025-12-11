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
            dtpToDate = new DateTimePicker();
            btnFilter = new Button();
            label1 = new Label();
            label2 = new Label();
            dtpFromDate = new DateTimePicker();
            dgvNhap = new DataGridView();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvNhap).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dtpToDate
            // 
            dtpToDate.Location = new Point(723, 185);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(200, 23);
            dtpToDate.TabIndex = 2;
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(696, 242);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(75, 23);
            btnFilter.TabIndex = 3;
            btnFilter.Text = "Lọc";
            btnFilter.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(696, 134);
            label1.Name = "label1";
            label1.Size = new Size(21, 15);
            label1.TabIndex = 4;
            label1.Text = "Từ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(689, 191);
            label2.Name = "label2";
            label2.Size = new Size(28, 15);
            label2.TabIndex = 5;
            label2.Text = "Đến";
            // 
            // dtpFromDate
            // 
            dtpFromDate.Location = new Point(723, 128);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(200, 23);
            dtpFromDate.TabIndex = 1;
            // 
            // dgvNhap
            // 
            dgvNhap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhap.Location = new Point(22, 21);
            dgvNhap.Name = "dgvNhap";
            dgvNhap.Size = new Size(635, 255);
            dgvNhap.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.Controls.Add(dtpToDate);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(dtpFromDate);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnFilter);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1001, 331);
            panel1.TabIndex = 6;
            // 
            // LogNhapXuat
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvNhap);
            Controls.Add(panel1);
            Name = "LogNhapXuat";
            Size = new Size(1001, 331);
            ((System.ComponentModel.ISupportInitialize)dgvNhap).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Label label2;
        private Label label1;
        private Button btnFilter;
        private DateTimePicker dtpToDate;
        private DateTimePicker dtpFromDate;
        private DataGridView dgvNhap;
        private Panel panel1;
    }
}
