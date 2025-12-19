using System.Data;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
namespace CNXML_CK
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnVao_Click(object sender, EventArgs e)
        {
            string connStr = @"Data Source=DESKTOP-IBPKQDL\SQLEXPRESS;
                       Initial Catalog=QLSinhVien;
                       Integrated Security=True; TrustServerCertificate=True";
            string user = txtUser.Text.Trim();
            string pass = txtPassword.Text.Trim();
            if (user == "" || pass == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ User và Password");
                return;
            }
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = "SELECT COUNT(*) FROM taikhoan WHERE username=@u AND matkhau=@p";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@u", user);
                cmd.Parameters.AddWithValue("@p", pass);

                conn.Open();
                int kq = (int)cmd.ExecuteScalar();

                if (kq == 1)
                {
                    MessageBox.Show("Đăng nhập thành công!");
                    this.Hide();
                    Form2 f = new Form2();
                    f.Show();
                }
                else
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
                }
            }
        }

        private void btnHoanTac_Click(object sender, EventArgs e)
        {
            txtUser.Clear();
            txtPassword.Clear();
            txtUser.Focus();
        }
    }
}
