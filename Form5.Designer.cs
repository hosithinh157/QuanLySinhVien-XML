namespace CNXML_CK
{
    partial class Form5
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            cboMaSV = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            txtHoTen = new TextBox();
            txtNganh = new TextBox();
            dgvBangDiem = new DataGridView();
            label5 = new Label();
            lblDiemTBC = new Label();
            label7 = new Label();
            lblSoTinChi = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvBangDiem).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(326, 38);
            label1.TabIndex = 0;
            label1.Text = "BẢNG ĐIỂM SINH VIÊN";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(96, 80);
            label2.Name = "label2";
            label2.Size = new Size(106, 23);
            label2.TabIndex = 1;
            label2.Text = "Mã sinh viên";
            // 
            // cboMaSV
            // 
            cboMaSV.FormattingEnabled = true;
            cboMaSV.Location = new Point(220, 75);
            cboMaSV.Name = "cboMaSV";
            cboMaSV.Size = new Size(151, 28);
            cboMaSV.TabIndex = 2;
            cboMaSV.SelectedIndexChanged += cboMaSV_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(96, 141);
            label3.Name = "label3";
            label3.Size = new Size(84, 23);
            label3.TabIndex = 3;
            label3.Text = "Họ và tên";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(430, 141);
            label4.Name = "label4";
            label4.Size = new Size(62, 23);
            label4.TabIndex = 4;
            label4.Text = "Ngành";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(198, 137);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(173, 27);
            txtHoTen.TabIndex = 5;
            // 
            // txtNganh
            // 
            txtNganh.Location = new Point(507, 137);
            txtNganh.Name = "txtNganh";
            txtNganh.Size = new Size(151, 27);
            txtNganh.TabIndex = 6;
            // 
            // dgvBangDiem
            // 
            dgvBangDiem.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBangDiem.Location = new Point(48, 196);
            dgvBangDiem.Name = "dgvBangDiem";
            dgvBangDiem.RowHeadersWidth = 51;
            dgvBangDiem.Size = new Size(702, 228);
            dgvBangDiem.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(48, 445);
            label5.Name = "label5";
            label5.Size = new Size(193, 23);
            label5.TabIndex = 8;
            label5.Text = "Điểm trung bình chung:";
            // 
            // lblDiemTBC
            // 
            lblDiemTBC.AutoSize = true;
            lblDiemTBC.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDiemTBC.Location = new Point(247, 445);
            lblDiemTBC.Name = "lblDiemTBC";
            lblDiemTBC.Size = new Size(55, 23);
            lblDiemTBC.TabIndex = 9;
            lblDiemTBC.Text = "label6";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(347, 445);
            label7.Name = "label7";
            label7.Size = new Size(145, 23);
            label7.TabIndex = 10;
            label7.Text = "Số tín chỉ tích lũy:";
            // 
            // lblSoTinChi
            // 
            lblSoTinChi.AutoSize = true;
            lblSoTinChi.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSoTinChi.Location = new Point(498, 445);
            lblSoTinChi.Name = "lblSoTinChi";
            lblSoTinChi.Size = new Size(55, 23);
            lblSoTinChi.TabIndex = 11;
            lblSoTinChi.Text = "label8";
            // 
            // button1
            // 
            button1.Location = new Point(656, 18);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 12;
            button1.Text = "Quay lại";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 480);
            Controls.Add(button1);
            Controls.Add(lblSoTinChi);
            Controls.Add(label7);
            Controls.Add(lblDiemTBC);
            Controls.Add(label5);
            Controls.Add(dgvBangDiem);
            Controls.Add(txtNganh);
            Controls.Add(txtHoTen);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(cboMaSV);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form5";
            Text = "Form5";
            Load += Form5_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBangDiem).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private ComboBox cboMaSV;
        private Label label3;
        private Label label4;
        private TextBox txtHoTen;
        private TextBox txtNganh;
        private DataGridView dgvBangDiem;
        private Label label5;
        private Label lblDiemTBC;
        private Label label7;
        private Label lblSoTinChi;
        private Button button1;
    }
}