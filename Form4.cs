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
    public partial class Form4 : Form
    {
        string connStr = @"Data Source=DESKTOP-IBPKQDL\SQLEXPRESS;
                           Initial Catalog=QLSinhVien;
                           Integrated Security=True; TrustServerCertificate=True";
        SqlConnection conn;
        public Form4()
        {
            InitializeComponent();
            conn = new SqlConnection(connStr);
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            LoadMaSV();
            LoadHocPhan();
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
        void LoadHocPhan()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT mahp, tenhp FROM hocphan", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cboHocPhan.DataSource = dt;
            cboHocPhan.DisplayMember = "tenhp";
            cboHocPhan.ValueMember = "mahp";
            cboHocPhan.SelectedIndex = -1;
        }

        private void cboMaSV_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMaSV.SelectedIndex == -1) return;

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

            dgvDiemHP.DataSource = null;
        }

        private void cboHocPhan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMaSV.SelectedIndex == -1 || cboHocPhan.SelectedIndex == -1)
                return;

            LoadDiemHocPhan();
        }
        void LoadDiemHocPhan()
        {
            string sql = @"SELECT 
                            diem_diemdanh AS N'Điểm danh',
                            diem_thuongxuyen AS N'Thường xuyên',
                            diem_giuaky AS N'Giữa kỳ',
                            diem_cuoiky AS N'Cuối kỳ',
                            diem_trungbinh AS N'Điểm TB'
                           FROM diemhocphan
                           WHERE masv = @masv AND mahp = @mahp";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            da.SelectCommand.Parameters.AddWithValue("@masv", cboMaSV.SelectedValue);
            da.SelectCommand.Parameters.AddWithValue("@mahp", cboHocPhan.SelectedValue);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvDiemHP.DataSource = dt;
        }

        private void dgvDiemHP_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            Form2 f = new Form2();
            f.Show();
        }
    }
}
