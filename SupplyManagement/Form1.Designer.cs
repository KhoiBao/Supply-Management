namespace SupplyManagement
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            lblWelcome = new Label();
            btnExit = new Button();
            btnLogNhap = new Button();
            btnSP = new Button();
            button2 = new Button();
            btnTaoHoaDon = new Button();
            ContentPanel = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(lblWelcome);
            panel1.Controls.Add(btnExit);
            panel1.Controls.Add(btnLogNhap);
            panel1.Controls.Add(btnSP);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(btnTaoHoaDon);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(169, 613);
            panel1.TabIndex = 0;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(18, 15);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(38, 15);
            lblWelcome.TabIndex = 5;
            lblWelcome.Text = "label1";
            // 
            // btnExit
            // 
            btnExit.Location = new Point(12, 541);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(140, 60);
            btnExit.TabIndex = 4;
            btnExit.Text = "Thoát";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnLogNhap
            // 
            btnLogNhap.Location = new Point(18, 378);
            btnLogNhap.Name = "btnLogNhap";
            btnLogNhap.Size = new Size(134, 60);
            btnLogNhap.TabIndex = 3;
            btnLogNhap.Text = "Lịch sử nhập/ xuất hàng";
            btnLogNhap.UseVisualStyleBackColor = true;
            btnLogNhap.Click += btnLogNhap_Click;
            // 
            // btnSP
            // 
            btnSP.Location = new Point(18, 51);
            btnSP.Name = "btnSP";
            btnSP.Size = new Size(134, 60);
            btnSP.TabIndex = 0;
            btnSP.Text = "Danh Sách Sản Phẩm";
            btnSP.UseVisualStyleBackColor = true;
            btnSP.Click += btnSP_Click_1;
            // 
            // button2
            // 
            button2.Location = new Point(18, 265);
            button2.Name = "button2";
            button2.Size = new Size(134, 60);
            button2.TabIndex = 2;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // btnTaoHoaDon
            // 
            btnTaoHoaDon.Location = new Point(18, 156);
            btnTaoHoaDon.Name = "btnTaoHoaDon";
            btnTaoHoaDon.Size = new Size(134, 60);
            btnTaoHoaDon.TabIndex = 1;
            btnTaoHoaDon.Text = "Hóa đơn Nhập";
            btnTaoHoaDon.UseVisualStyleBackColor = true;
            btnTaoHoaDon.Click += btnTaoHoaDon_Click;
            // 
            // ContentPanel
            // 
            ContentPanel.BackColor = SystemColors.ActiveCaption;
            ContentPanel.Dock = DockStyle.Fill;
            ContentPanel.Location = new Point(169, 0);
            ContentPanel.Name = "ContentPanel";
            ContentPanel.Size = new Size(1169, 613);
            ContentPanel.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1338, 613);
            Controls.Add(ContentPanel);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel ContentPanel;
        private Button btnSP;
        private Button btnLogNhap;
        private Button button2;
        private Button btnTaoHoaDon;
        private Button btnExit;
        private Label lblWelcome;
    }
}
