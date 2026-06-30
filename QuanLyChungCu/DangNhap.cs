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

namespace QuanLyChungCu
{
    public partial class DangNhap : Form
    {
        public static string ID_NV;
        public DangNhap()
        {
            InitializeComponent();
        }
        string connetString = @"Data Source=DESKTOP-8LJR7DI\SQLEXPRESS;Initial Catalog=QuanLyChungCuMini2;Integrated Security=True;";
        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;  // TextBox cho tên đăng nhập
            string password = textBox2.Text;  // TextBox cho mật khẩu

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra tên đăng nhập và mật khẩu trong cơ sở dữ liệu
            using (SqlConnection conn = new SqlConnection(connetString))
            {
                try
                {
                    conn.Open();

                    // Truy vấn SQL để kiểm tra tài khoản có tồn tại hay không
                    string query = "SELECT ID_NhanVien FROM TaiKhoan WHERE TenDangNhap = @Username AND MatKhau = @Password";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Thêm tham số vào câu truy vấn
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Password", password);

                        // Thực thi truy vấn và lấy kết quả
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            // Lưu giá trị ID_NhanVien vào biến static
                            ID_NV = reader["ID_NhanVien"].ToString();

                            // Nếu có tài khoản hợp lệ, mở form chính
                            MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Hide();  // Ẩn form đăng nhập

                            // Tạo form chính và hiển thị
                            Form1 formChinh = new Form1();
                            formChinh.Show();
                        }
                        else
                        {
                            // Nếu không có tài khoản hợp lệ
                            MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng. Vui lòng thử lại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }
    } 
}
