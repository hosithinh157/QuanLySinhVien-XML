using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
namespace CNXML_CK
{
    public partial class Form3 : Form
    {
        string connStr = @"Data Source=DESKTOP-IBPKQDL\SQLEXPRESS;
                           Initial Catalog=QLSinhVien;
                           Integrated Security=True; TrustServerCertificate=True";
        SqlConnection conn;
        public Form3()
        {
            InitializeComponent();
            conn = new SqlConnection(connStr);
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            LoadNganh();
            LoadSinhVien();
        }
        void LoadNganh()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT manganh, tennganh FROM nganh", conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            cboNganh.DataSource = dt;
            cboNganh.DisplayMember = "tennganh";
            cboNganh.ValueMember = "manganh";
        }
        void LoadSinhVien()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT masv, hoten, lop, diachi, manganh 
                  FROM sinhvien", conn);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvSinhVien.DataSource = dt;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = @"INSERT INTO sinhvien
                               VALUES (@masv, @hoten, @lop, @diachi, @manganh)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@masv", txtMaSV.Text);
                cmd.Parameters.AddWithValue("@hoten", txtHoTen.Text);
                cmd.Parameters.AddWithValue("@lop", txtLop.Text);
                cmd.Parameters.AddWithValue("@diachi", txtDiaChi.Text);
                cmd.Parameters.AddWithValue("@manganh", cboNganh.SelectedValue);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                LoadSinhVien();
                MessageBox.Show("Thêm sinh viên thành công!");
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = @"UPDATE sinhvien 
                               SET hoten=@hoten, 
                                   lop=@lop,
                                   diachi=@diachi,
                                   manganh=@manganh
                               WHERE masv=@masv";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@masv", txtMaSV.Text);
                cmd.Parameters.AddWithValue("@hoten", txtHoTen.Text);
                cmd.Parameters.AddWithValue("@lop", txtLop.Text);
                cmd.Parameters.AddWithValue("@diachi", txtDiaChi.Text);
                cmd.Parameters.AddWithValue("@manganh", cboNganh.SelectedValue);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                LoadSinhVien();
                MessageBox.Show("Sửa thành công!");
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show("Lỗi sửa: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn xóa?",
                "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            try
            {
                string sql = "DELETE FROM sinhvien WHERE masv=@masv";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@masv", txtMaSV.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                LoadSinhVien();
                MessageBox.Show("Xóa thành công!");
            }
            catch (Exception ex)
            {
                conn.Close();
                MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
            Form2 f = new Form2();
            f.Show();
        }

        private void dgvSinhVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSinhVien.Rows[e.RowIndex];

                txtMaSV.Text = row.Cells["masv"].Value.ToString();
                txtHoTen.Text = row.Cells["hoten"].Value.ToString();
                txtLop.Text = row.Cells["lop"].Value.ToString();
                txtDiaChi.Text = row.Cells["diachi"].Value.ToString();
                cboNganh.SelectedValue = row.Cells["manganh"].Value.ToString();
            }
        }

        private void btnXuatXML_Click(object sender, EventArgs e)
        {
            try
            {
                // Đường dẫn lưu file XML
                string filePath = Application.StartupPath + @"\SinhVien.xml";

                XmlDocument doc = new XmlDocument();

                // Khai báo XML
                XmlDeclaration dec = doc.CreateXmlDeclaration("1.0", "UTF-8", null);
                doc.AppendChild(dec);

                // Root
                XmlElement root = doc.CreateElement("DanhSachSinhVien");
                doc.AppendChild(root);

                // Duyệt từng dòng trong DataGridView
                foreach (DataGridViewRow row in dgvSinhVien.Rows)
                {
                    if (row.IsNewRow) continue;

                    XmlElement sv = doc.CreateElement("SinhVien");

                    XmlElement masv = doc.CreateElement("MaSV");
                    masv.InnerText = row.Cells["masv"].Value.ToString();

                    XmlElement hoten = doc.CreateElement("HoTen");
                    hoten.InnerText = row.Cells["hoten"].Value.ToString();

                    XmlElement lop = doc.CreateElement("Lop");
                    lop.InnerText = row.Cells["lop"].Value.ToString();

                    XmlElement diachi = doc.CreateElement("DiaChi");
                    diachi.InnerText = row.Cells["diachi"].Value.ToString();

                    XmlElement manganh = doc.CreateElement("MaNganh");
                    manganh.InnerText = row.Cells["manganh"].Value.ToString();

                    sv.AppendChild(masv);
                    sv.AppendChild(hoten);
                    sv.AppendChild(lop);
                    sv.AppendChild(diachi);
                    sv.AppendChild(manganh);

                    root.AppendChild(sv);
                }

                // Lưu file
                doc.Save(filePath);

                MessageBox.Show("Xuất XML thành công!");

                // Mở XML bằng trình duyệt
                var fullpath = Path.GetFullPath(filePath);
                Process.Start(@"C:\Program Files\Google\Chrome\Application\chrome.exe", fullpath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất XML: " + ex.Message);
            }
        }
    }
}
