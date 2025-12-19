using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace CNXML_CK
{
    public partial class Form5 : Form
    {
        string connStr = @"Data Source=DESKTOP-IBPKQDL\SQLEXPRESS;
                           Initial Catalog=QLSinhVien;
                           Integrated Security=True; TrustServerCertificate=True";
        SqlConnection conn;
        public Form5()
        {
            InitializeComponent();
            conn = new SqlConnection(connStr);
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            LoadMaSV();
        }
        void LoadMaSV()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT masv FROM sinhvien", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cboMaSV.DataSource = dt;
            cboMaSV.DisplayMember = "masv";
            cboMaSV.ValueMember = "masv";
            cboMaSV.SelectedIndex = -1;
        }

        private void cboMaSV_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMaSV.SelectedIndex == -1) return;

            LoadThongTinSV();
            LoadBangDiem();
            TinhTongKet();
        }
        void LoadThongTinSV()
        {
            string sql = @"SELECT sv.hoten, n.tennganh
                           FROM sinhvien sv
                           JOIN nganh n ON sv.manganh = n.manganh
                           WHERE sv.masv = @masv";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@masv", cboMaSV.SelectedValue.ToString());

            conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                txtHoTen.Text = dr["hoten"].ToString();
                txtNganh.Text = dr["tennganh"].ToString();
            }
            conn.Close();
        }
        void LoadBangDiem()
        {
            string sql = @"SELECT 
                            hp.tenhp AS N'Học phần',
                            dhp.diem_trungbinh AS N'Điểm TB',
                            hp.sotinchi AS N'Số tín chỉ'
                           FROM diemhocphan dhp
                           JOIN hocphan hp ON dhp.mahp = hp.mahp
                           WHERE dhp.masv = @masv";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            da.SelectCommand.Parameters.AddWithValue("@masv", cboMaSV.SelectedValue.ToString());

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvBangDiem.DataSource = dt;
        }
        void TinhTongKet()
        {
            string sql = @"SELECT 
                            SUM(dhp.diem_trungbinh * hp.sotinchi) / 
                            SUM(hp.sotinchi) AS DiemTBC,
                            SUM(hp.sotinchi) AS TongTinChi
                           FROM diemhocphan dhp
                           JOIN hocphan hp ON dhp.mahp = hp.mahp
                           WHERE dhp.masv = @masv";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@masv", cboMaSV.SelectedValue.ToString());

            conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                lblDiemTBC.Text = Math.Round(
                    dr["DiemTBC"] == DBNull.Value ? 0 : Convert.ToDouble(dr["DiemTBC"]), 2
                ).ToString();

                lblSoTinChi.Text = dr["TongTinChi"].ToString();
            }
            conn.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            Form2 f = new Form2();
            f.Show();
        }
    }
}
