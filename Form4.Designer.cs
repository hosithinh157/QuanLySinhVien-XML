namespace CNXML_CK
{
    partial class Form4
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
            label3 = new Label();
            cboMaSV = new ComboBox();
            cboHocPhan = new ComboBox();
            label4 = new Label();
            txtHoTen = new TextBox();
            label5 = new Label();
            txtNganh = new TextBox();
            dgvDiemHP = new DataGridView();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDiemHP).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(332, 38);
            label1.TabIndex = 0;
            label1.Text = "BẢNG ĐIỂM HỌC PHẦN";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(78, 79);
            label2.Name = "label2";
            label2.Size = new Size(106, 23);
            label2.TabIndex = 1;
            label2.Text = "Mã sinh viên";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(384, 79);
            label3.Name = "label3";
            label3.Size = new Size(84, 23);
            label3.TabIndex = 2;
            label3.Text = "Học phần";
            // 
            // cboMaSV
            // 
            cboMaSV.FormattingEnabled = true;
            cboMaSV.Location = new Point(193, 74);
            cboMaSV.Name = "cboMaSV";
            cboMaSV.Size = new Size(151, 28);
            cboMaSV.TabIndex = 3;
            cboMaSV.SelectedIndexChanged += cboMaSV_SelectedIndexChanged;
            // 
            // cboHocPhan
            // 
            cboHocPhan.FormattingEnabled = true;
            cboHocPhan.Location = new Point(474, 74);
            cboHocPhan.Name = "cboHocPhan";
            cboHocPhan.Size = new Size(151, 28);
            cboHocPhan.TabIndex = 4;
            cboHocPhan.SelectedIndexChanged += cboHocPhan_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(78, 138);
            label4.Name = "label4";
            label4.Size = new Size(84, 23);
            label4.TabIndex = 5;
            label4.Text = "Họ và tên";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(168, 134);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(176, 27);
            txtHoTen.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(384, 138);
            label5.Name = "label5";
            label5.Size = new Size(62, 23);
            label5.TabIndex = 7;
            label5.Text = "Ngành";
            // 
            // txtNganh
            // 
            txtNganh.Location = new Point(452, 134);
            txtNganh.Name = "txtNganh";
            txtNganh.Size = new Size(173, 27);
            txtNganh.TabIndex = 8;
            // 
            // dgvDiemHP
            // 
            dgvDiemHP.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDiemHP.Location = new Point(49, 193);
            dgvDiemHP.Name = "dgvDiemHP";
            dgvDiemHP.RowHeadersWidth = 51;
            dgvDiemHP.Size = new Size(687, 231);
            dgvDiemHP.TabIndex = 9;
            dgvDiemHP.CellContentClick += dgvDiemHP_CellContentClick;
            // 
            // button1
            // 
            button1.Location = new Point(642, 18);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 10;
            button1.Text = "Quay lại";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(dgvDiemHP);
            Controls.Add(txtNganh);
            Controls.Add(label5);
            Controls.Add(txtHoTen);
            Controls.Add(label4);
            Controls.Add(cboHocPhan);
            Controls.Add(cboMaSV);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form4";
            Text = "Form4";
            Load += Form4_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDiemHP).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox cboMaSV;
        private ComboBox cboHocPhan;
        private Label label4;
        private TextBox txtHoTen;
        private Label label5;
        private TextBox txtNganh;
        private DataGridView dgvDiemHP;
        private Button button1;
    }
}