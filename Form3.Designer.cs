namespace CNXML_CK
{
    partial class Form3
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
            label4 = new Label();
            txtMaSV = new TextBox();
            txtHoTen = new TextBox();
            txtLop = new TextBox();
            cboNganh = new ComboBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            dgvSinhVien = new DataGridView();
            label6 = new Label();
            btnQuayLai = new Button();
            label5 = new Label();
            txtDiaChi = new TextBox();
            btnXuatXML = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(158, 38);
            label1.TabIndex = 0;
            label1.Text = "SINH VIÊN";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(64, 84);
            label2.Name = "label2";
            label2.Size = new Size(106, 23);
            label2.TabIndex = 1;
            label2.Text = "Mã sinh viên";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(64, 137);
            label3.Name = "label3";
            label3.Size = new Size(84, 23);
            label3.TabIndex = 2;
            label3.Text = "Họ và tên";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(64, 191);
            label4.Name = "label4";
            label4.Size = new Size(38, 23);
            label4.TabIndex = 3;
            label4.Text = "Lớp";
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(188, 80);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(235, 27);
            txtMaSV.TabIndex = 4;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(188, 133);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(235, 27);
            txtHoTen.TabIndex = 5;
            // 
            // txtLop
            // 
            txtLop.Location = new Point(188, 187);
            txtLop.Name = "txtLop";
            txtLop.Size = new Size(235, 27);
            txtLop.TabIndex = 6;
            // 
            // cboNganh
            // 
            cboNganh.FormattingEnabled = true;
            cboNganh.Location = new Point(553, 83);
            cboNganh.Name = "cboNganh";
            cboNganh.Size = new Size(151, 28);
            cboNganh.TabIndex = 8;
            // 
            // btnThem
            // 
            btnThem.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.Location = new Point(64, 256);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 9;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSua.Location = new Point(197, 256);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 10;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(329, 256);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 11;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Location = new Point(41, 309);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.RowHeadersWidth = 51;
            dgvSinhVien.Size = new Size(725, 241);
            dgvSinhVien.TabIndex = 12;
            dgvSinhVien.CellContentClick += dgvSinhVien_CellContentClick;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(475, 84);
            label6.Name = "label6";
            label6.Size = new Size(62, 23);
            label6.TabIndex = 13;
            label6.Text = "Ngành";
            // 
            // btnQuayLai
            // 
            btnQuayLai.Location = new Point(672, 18);
            btnQuayLai.Name = "btnQuayLai";
            btnQuayLai.Size = new Size(94, 29);
            btnQuayLai.TabIndex = 14;
            btnQuayLai.Text = "Quay lại";
            btnQuayLai.UseVisualStyleBackColor = true;
            btnQuayLai.Click += btnQuayLai_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(475, 137);
            label5.Name = "label5";
            label5.Size = new Size(62, 23);
            label5.TabIndex = 15;
            label5.Text = "Địa chỉ";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(553, 136);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(151, 27);
            txtDiaChi.TabIndex = 16;
            // 
            // btnXuatXML
            // 
            btnXuatXML.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXuatXML.Location = new Point(610, 256);
            btnXuatXML.Name = "btnXuatXML";
            btnXuatXML.Size = new Size(94, 29);
            btnXuatXML.TabIndex = 17;
            btnXuatXML.Text = "Xuất XML";
            btnXuatXML.UseVisualStyleBackColor = true;
            btnXuatXML.Click += btnXuatXML_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 573);
            Controls.Add(btnXuatXML);
            Controls.Add(txtDiaChi);
            Controls.Add(label5);
            Controls.Add(btnQuayLai);
            Controls.Add(label6);
            Controls.Add(dgvSinhVien);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(cboNganh);
            Controls.Add(txtLop);
            Controls.Add(txtHoTen);
            Controls.Add(txtMaSV);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form3";
            Text = "Form3";
            Load += Form3_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtMaSV;
        private TextBox txtHoTen;
        private TextBox txtLop;
        private ComboBox cboNganh;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private DataGridView dgvSinhVien;
        private Label label6;
        private Button btnQuayLai;
        private Label label5;
        private TextBox txtDiaChi;
        private Button btnXuatXML;
    }
}