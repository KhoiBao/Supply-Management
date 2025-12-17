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
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvNhap).BeginInit();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dtpToDate
            // 
            dtpToDate.Location = new Point(64, 76);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(200, 23);
            dtpToDate.TabIndex = 2;
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(1041, 185);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(109, 54);
            btnFilter.TabIndex = 3;
            btnFilter.Text = "Lọc";
            btnFilter.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(26, 37);
            label1.Name = "label1";
            label1.Size = new Size(22, 15);
            label1.TabIndex = 4;
            label1.Text = "Từ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(18, 82);
            label2.Name = "label2";
            label2.Size = new Size(30, 15);
            label2.TabIndex = 5;
            label2.Text = "Đến";
            // 
            // dtpFromDate
            // 
            dtpFromDate.Location = new Point(64, 31);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(200, 23);
            dtpFromDate.TabIndex = 1;
            // 
            // dgvNhap
            // 
            dgvNhap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhap.Location = new Point(22, 21);
            dgvNhap.Name = "dgvNhap";
            dgvNhap.Size = new Size(822, 556);
            dgvNhap.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnFilter);
            panel1.Controls.Add(groupBox1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1169, 613);
            panel1.TabIndex = 6;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dtpToDate);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(dtpFromDate);
            groupBox1.Location = new Point(859, 48);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(291, 131);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            // 
            // LogNhapXuat
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvNhap);
            Controls.Add(panel1);
            Name = "LogNhapXuat";
            Size = new Size(1169, 613);
            ((System.ComponentModel.ISupportInitialize)dgvNhap).EndInit();
            panel1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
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
        private GroupBox groupBox1;
    }
}
