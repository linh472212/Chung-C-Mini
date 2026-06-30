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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace QuanLyChungCu
{
    public partial class TinhTienDicVu : Form
    {
        public static int IDHopDong;
        string connetString = @"Data Source=DESKTOP-8LJR7DI\SQLEXPRESS;Initial Catalog=QuanLyChungCuMini2;Integrated Security=True;";
        public TinhTienDicVu()
        {
            InitializeComponent();
        }

        private void TinhTienDicVu_Load(object sender, EventArgs e)
        {
            TaiDsDichVu2();
            UpdateTotalAmount();
        }
        private void TaiDsDichVu2()
        {
            // Xóa dữ liệu cũ trong DataGridView nếu có
            dataGridView1.Rows.Clear();

            // Tạo một DataTable mới để lưu trữ dữ liệu
            DataTable dataTable = new DataTable();

            // Thêm các cột vào DataTable
            dataTable.Columns.Add("ID Dịch Vụ");
            dataTable.Columns.Add("Tên Dịch Vụ");
            dataTable.Columns.Add("Đơn Giá");
            dataTable.Columns.Add("Số Lượng");
            dataTable.Columns.Add("Tổng Tiền");

            using (SqlConnection conn = new SqlConnection(connetString))
            {
                // Lấy giá trị ID_HopDong từ IDHopDong
                int ID1 = IDHopDong;

                try
                {
                    // Mở kết nối đến cơ sở dữ liệu
                    conn.Open();

                    // Sử dụng ID1 để lọc các dịch vụ theo ID_HopDong và tính tổng tiền
                    string selectQuery = @"
        SELECT
            DV.ID_DichVu,
            DV.TenDV,
            DV.DonGia,
            ISNULL(DVDK.SoLuong, 0) AS SoLuong,
            ISNULL(DVDK.SoLuong, 0) * DV.DonGia AS TongTien -- Tính tổng tiền
        FROM
            DichVu AS DV
        INNER JOIN
            DichVuDK AS DVDK ON DV.ID_DichVu = DVDK.ID_DichVu
        INNER JOIN
            HopDong AS HD ON DVDK.ID_HopDong = HD.ID_HopDong
        WHERE
            HD.ID_HopDong = @ID1;";

                    // Tạo câu lệnh SQL với tham số
                    using (SqlCommand cmd = new SqlCommand(selectQuery, conn))
                    {
                        // Thêm tham số vào câu truy vấn
                        cmd.Parameters.AddWithValue("@ID1", ID1);

                        // Thực thi truy vấn và lấy dữ liệu
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            // Duyệt qua từng dòng kết quả
                            while (reader.Read())
                            {
                                // Thêm dữ liệu vào DataTable
                                DataRow row = dataTable.NewRow();
                                row["ID Dịch Vụ"] = reader["ID_DichVu"].ToString();
                                row["Tên Dịch Vụ"] = reader["TenDV"].ToString();

                                // Định dạng "Đơn Giá" với dấu chấm phân cách hàng nghìn
                                decimal donGia = Convert.ToDecimal(reader["DonGia"]);
                                row["Đơn Giá"] = donGia.ToString("N0");  // Định dạng với dấu chấm

                                // Định dạng "Số Lượng"
                                row["Số Lượng"] = reader["SoLuong"].ToString();

                                // Định dạng "Tổng Tiền" với dấu chấm phân cách hàng nghìn
                                decimal tongTien = Convert.ToDecimal(reader["TongTien"]);
                                row["Tổng Tiền"] = tongTien.ToString("N0");  // Định dạng với dấu chấm

                                dataTable.Rows.Add(row);
                            }
                        }
                    }

                    // Gán DataTable vào DataGridView
                    dataGridView1.DataSource = dataTable;

                    // Để người dùng có thể chỉnh sửa cột "Số Lượng" nếu cần
                    dataGridView1.Columns["Số Lượng"].ReadOnly = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải danh sách dịch vụ: " + ex.Message);
                }
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            // Kết nối tới cơ sở dữ liệu
            using (SqlConnection conn = new SqlConnection(connetString))
            {
                try
                {
                    conn.Open();

                    // Lặp qua từng dòng trong DataGridView để cập nhật số lượng và tính tổng tiền
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.Cells["Số Lượng"].Value != null && row.Cells["Tổng Tiền"].Value != null)
                        {
                            int idDichVu = Convert.ToInt32(row.Cells["ID Dịch Vụ"].Value);
                            int soLuong = Convert.ToInt32(row.Cells["Số Lượng"].Value);
                            decimal donGia = Convert.ToDecimal(row.Cells["Đơn Giá"].Value);
                            decimal tongTien = donGia * soLuong;

                            // Cập nhật tổng tiền vào DataGridView (Nếu cần)
                            row.Cells["Tổng Tiền"].Value = tongTien;

                            // Cập nhật vào cơ sở dữ liệu
                            string updateQuery = @"
                        UPDATE DichVuDK
                        SET SoLuong = @SoLuong, TongTien = @TongTien
                        WHERE ID_HopDong = @ID_HopDong AND ID_DichVu = @ID_DichVu";

                            using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@SoLuong", soLuong);
                                cmd.Parameters.AddWithValue("@TongTien", tongTien);
                                cmd.Parameters.AddWithValue("@ID_HopDong", IDHopDong); // Lấy từ biến hoặc TextBox
                                cmd.Parameters.AddWithValue("@ID_DichVu", idDichVu);

                                cmd.ExecuteNonQuery(); // Thực thi câu lệnh UPDATE
                            }
                        }
                    }

                    MessageBox.Show("Cập nhật số lượng và tổng tiền thành công.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi cập nhật dịch vụ: " + ex.Message);
                }
            } this.Close();
        }
        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra nếu thay đổi trong cột "Số Lượng" (cột này có thể có chỉ số là 3)
            if (e.ColumnIndex == dataGridView1.Columns["Số Lượng"].Index)
            {
                // Lấy giá trị "Đơn Giá" từ DataGridView (cột Đơn Giá có thể có chỉ số là 2)
                decimal donGia;
                bool isDonGiaValid = decimal.TryParse(dataGridView1.Rows[e.RowIndex].Cells["Đơn Giá"].Value.ToString(), out donGia);

                // Kiểm tra xem "Đơn Giá" có hợp lệ không
                if (isDonGiaValid)
                {
                    // Lấy giá trị "Số Lượng" từ DataGridView
                    int soLuong;
                    bool isSoLuongValid = int.TryParse(dataGridView1.Rows[e.RowIndex].Cells["Số Lượng"].Value.ToString(), out soLuong);

                    // Kiểm tra xem "Số Lượng" có hợp lệ không
                    if (isSoLuongValid)
                    {
                        // Tính lại tổng tiền
                        decimal tongTien = donGia * soLuong;

                        // Cập nhật lại cột "Tổng Tiền" trong DataGridView
                        dataGridView1.Rows[e.RowIndex].Cells["Tổng Tiền"].Value = tongTien.ToString("N0");  // Định dạng với dấu chấm
                    }
                    else
                    {
                        MessageBox.Show("Số lượng không hợp lệ!");
                    }
                }
                else
                {
                    MessageBox.Show("Đơn giá không hợp lệ!");
                }
            }
            UpdateTotalAmount();
        }
        private void UpdateTotalAmount()
        {
            decimal totalAmount = 0; // Biến lưu tổng tiền

            // Lặp qua tất cả các dòng trong DataGridView
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["Tổng Tiền"].Value != null) // Kiểm tra cột "Tổng Tiền" có giá trị
                {
                    decimal rowTotal;
                    bool isValid = decimal.TryParse(row.Cells["Tổng Tiền"].Value.ToString(), out rowTotal);

                    if (isValid) // Nếu giá trị hợp lệ, cộng vào tổng tiền
                    {
                        totalAmount += rowTotal;
                    }
                }
            }

            // Cập nhật giá trị tổng tiền vào TextBox (Giả sử TextBox tên là txtTotalAmount)
            textBox1.Text = totalAmount.ToString("N0"); // Định dạng với dấu chấm phân cách hàng nghìn
        }
    }
}

