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
    public partial class HoaDon : Form
    {
        public static int IDNV = 1;
        public static int ID;

        string connetString = @"Data Source=DESKTOP-8LJR7DI\SQLEXPRESS;Initial Catalog=QuanLyChungCuMini2;Integrated Security=True;";

        public HoaDon()
        {
            InitializeComponent();
        }

        private void HoaDon_Load(object sender, EventArgs e)
        {
            TaiDsDichVu2();
            LoadRoomsByID_HD();
            UpdateTotalAmount();
            TinhTienPhong();
            XuatThongTinHoaDon(ID);
        }
        #region TaiDATAGRIDVIEW
        private void TaiDsDichVu2()
        {
            // Xóa dữ liệu cũ trong DataGridView nếu có
            dataGridView3.Rows.Clear();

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
                int ID1 = ID ;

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
                                ISNULL(DVDK.SoLuong, 0) * DV.DonGia AS TongTien 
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
                    dataGridView3.DataSource = dataTable;

                    // Để người dùng có thể chỉnh sửa cột "Số Lượng" nếu cần
                   // dataGridView3.Columns["Số Lượng"].ReadOnly = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải danh sách dịch vụ: " + ex.Message);
                }
            }
        }

        private void LoadRoomsByID_HD()
        {
            // Ensure connetString is properly set up.
            // string connectionString = "Data Source=YOUR_SERVER;Initial Catalog=QuanLyPhongKhachSan;Integrated Security=True";

            try
            {
                using (SqlConnection conn = new SqlConnection(connetString))
                {
                    conn.Open();

                    // Query adjusted to match your database schema
                    string query = @"
                SELECT 
                    P.SoPhong AS 'Số Phòng',
                    LP.TenLoaiPhong AS 'Hạng Phòng',
                    LP.GiaThue AS 'Giá Tiền'
                FROM HopDong CT_HD
                INNER JOIN PhongTro P ON CT_HD.ID_PhongTro = P.ID_PhongTro
                INNER JOIN LoaiPhong LP ON P.ID_LoaiPhong = LP.ID_LoaiPhong
                WHERE CT_HD.ID_HopDong = @ID_HopDong
                ORDER BY P.SoPhong;";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Add parameter for contract ID (ID_HopDong)
                        cmd.Parameters.AddWithValue("@ID_HopDong", ID);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            // Fill the data into DataTable
                            DataTable roomTable = new DataTable();
                            adapter.Fill(roomTable);

                            // Assign data to DataGridView
                            dataGridView1.DataSource = roomTable;
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                // Handle SQL exceptions (e.g., issues with the query or database connection)
                MessageBox.Show($"An error occurred while retrieving room data: {sqlEx.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Handle any other unexpected errors
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion
        #region TinhTien
        private void UpdateTotalAmount()
        {
            decimal totalAmount = 0; // Biến lưu tổng tiền

            // Lặp qua tất cả các dòng trong DataGridView
            foreach (DataGridViewRow row in dataGridView3.Rows)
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
            label18.Text = totalAmount.ToString("N0"); // Định dạng với dấu chấm phân cách hàng nghìn
        }
        private void TinhTienPhong()
        {
            decimal totalAmount = 0; // Biến lưu tổng tiền

            // Lặp qua tất cả các dòng trong DataGridView
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["Giá Tiền"].Value != null) // Kiểm tra cột "Tổng Tiền" có giá trị
                {
                    decimal rowTotal;
                    bool isValid = decimal.TryParse(row.Cells["Giá Tiền"].Value.ToString(), out rowTotal);

                    if (isValid) // Nếu giá trị hợp lệ, cộng vào tổng tiền
                    {
                        totalAmount += rowTotal;
                    }
                }
            }

            // Cập nhật giá trị tổng tiền vào TextBox (Giả sử TextBox tên là txtTotalAmount)
            label20.Text = totalAmount.ToString("N0"); // Định dạng với dấu chấm phân cách hàng nghìn
        }
        #endregion

        #region ThongTinKH
        private void XuatThongTinHoaDon(int idHopDong)
        {
            // Chuỗi kết nối tới cơ sở dữ liệu
            lbSoHD.Text = ID.ToString();
            lbNV.Text = IDNV.ToString();
            using (SqlConnection conn = new SqlConnection(connetString))
            {
                try
                {
                    // Mở kết nối
                    conn.Open();

                    // Câu truy vấn SQL
                    string query = @"
                                    SELECT 
                                    KH.HoTen AS TenKhachHang,
                                    GETDATE() AS NgayLap,
					                HD.NgayBatDau,
					                HD.NgayKetThuc  
                                FROM HopDong HD
                                INNER JOIN KhachThue KH ON HD.ID_KhachThue = KH.ID_KhachThue
                                WHERE HD.ID_HopDong = @ID_HopDong";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Thêm tham số
                        cmd.Parameters.AddWithValue("@ID_HopDong", idHopDong);

                        // Thực thi truy vấn
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Lấy dữ liệu từ truy vấn
                                string tenKhachHang = reader["TenKhachHang"].ToString();
                                string ngayLap = Convert.ToDateTime(reader["NgayLap"]).ToString("dd/MM/yyyy");
                               // string thoiGianO = reader["ThoiGianO"].ToString();
                                string ngayDen = Convert.ToDateTime(reader["NgayBatDau"]).ToString("dd/MM/yyyy");
                                string ngayDi = Convert.ToDateTime(reader["NgayKetThuc"]).ToString("dd/MM/yyyy");


                                // Xuất thông tin ra giao diện hoặc MessageBox
                                txtKH.Text = tenKhachHang.ToString();
                                txtNgayHoaDon.Text = ngayLap.ToString();
                           //     lbSoDem.Text = thoiGianO.ToString();
                                txtThoiDiemRa.Text = ngayDen.ToString();
                                txtThoiDiemVao.Text = ngayDi.ToString();
                                decimal tongTien1 = decimal.Parse(label18.Text); // Giá trị trong label18
                                decimal tongTien2 = decimal.Parse(label20.Text); // Giá trị trong label20
                                decimal soThang = decimal.Parse(numericUpDown1.Text);

                                // Tính tổng tiền
                                decimal tongTienThanhToan = tongTien1 + tongTien2 * soThang;

                                // Gán kết quả vào TextBox
                                txtTongTienTT.Text = tongTienThanhToan.ToString("N0"); // Định dạng số với dấu phân cách
                            }
                            else
                            {
                                MessageBox.Show("Không tìm thấy thông tin hợp đồng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        #endregion

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            XuatThongTinHoaDon(ID);
        }
        private void TaoHoaDon(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connetString))
                {
                    conn.Open();

                    // Lấy giá trị hình thức thanh toán từ ComboBox
                    int hinhThucTT = comboBox1.SelectedItem.ToString() == "Tiền mặt" ? 1 : 2;

                    // Câu lệnh INSERT vào bảng HoaDon
                    string insertQuery = @"
                INSERT INTO HoaDon (
                    ID_HopDong, NgayLap, NgayThanhToan, SoThang, ID_TaiKhoan, 
                    HinhThucThanhToan, Thue, TienThuePhong, PhiKhac, 
                    GhiChu, TongTien, TrangThai, KhaDung
                ) 
                VALUES (
                    @ID_HopDong, @NgayLap, @NgayThanhToan, @SoThang, @ID_TaiKhoan, 
                    @HinhThucThanhToan, @Thue, @TienThuePhong, @PhiKhac, 
                    @GhiChu, @TongTien, @TrangThai, @KhaDung
                )";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        // Thêm các tham số
                        cmd.Parameters.AddWithValue("@ID_HopDong", ID);
                        cmd.Parameters.AddWithValue("@NgayLap", DateTime.Now); // Ngày lập hóa đơn
                        cmd.Parameters.AddWithValue("@NgayThanhToan", DateTime.Now.AddDays(7)); // Ví dụ: hạn thanh toán sau 7 ngày
                        cmd.Parameters.AddWithValue("@SoThang", numericUpDown1.Value); // Lấy số tháng từ NumericUpDown
                        cmd.Parameters.AddWithValue("@ID_TaiKhoan", IDNV); // ID tài khoản (nhân viên)
                        cmd.Parameters.AddWithValue("@HinhThucThanhToan", hinhThucTT); // Giá trị từ ComboBox
                        cmd.Parameters.AddWithValue("@TienThuePhong", decimal.Parse(label20.Text.Replace(",", ""))); // Tiền thuê phòng
                        cmd.Parameters.AddWithValue("@PhiKhac", decimal.Parse(label18.Text.Replace(",", ""))); // Phí dịch vụ
                        cmd.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text); // Ghi chú
                        cmd.Parameters.AddWithValue("@TongTien", decimal.Parse(txtTongTienTT.Text.Replace(",", ""))); // Tổng tiền
                        cmd.Parameters.AddWithValue("@TrangThai", 0); // Trạng thái: 1 - Chưa thanh toán
                        cmd.Parameters.AddWithValue("@KhaDung", 0); // Khả dụng: 1 - Có hiệu lực

                        // Thực thi câu lệnh
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Tạo hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Tạo hóa đơn thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connetString))
                {
                    conn.Open();

                    // Lấy giá trị hình thức thanh toán từ ComboBox
                    int hinhThucTT = comboBox1.SelectedItem.ToString() == "Tiền mặt" ? 1 : 2;

                    // Câu lệnh INSERT vào bảng HoaDon
                    string insertQuery = @"
                INSERT INTO HoaDon (
                    ID_HopDong, NgayLap, NgayThanhToan, SoThang, ID_TaiKhoan, 
                    HinhThucThanhToan, TienThuePhong, PhiKhac, 
                    GhiChu, TongTien, TrangThai, KhaDung
                ) 
                VALUES (
                    @ID_HopDong, @NgayLap, @NgayThanhToan, @SoThang, @ID_TaiKhoan, 
                    @HinhThucThanhToan, @TienThuePhong, @PhiKhac, 
                    @GhiChu, @TongTien, @TrangThai, @KhaDung
                )";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        // Thêm các tham số
                        cmd.Parameters.AddWithValue("@ID_HopDong", ID);
                        cmd.Parameters.AddWithValue("@NgayLap", DateTime.Now); // Ngày lập hóa đơn
                        cmd.Parameters.AddWithValue("@NgayThanhToan", DateTime.Now.AddDays(7)); // Ví dụ: hạn thanh toán sau 7 ngày
                        cmd.Parameters.AddWithValue("@SoThang", numericUpDown1.Value); // Lấy số tháng từ NumericUpDown
                        cmd.Parameters.AddWithValue("@ID_TaiKhoan", IDNV); // ID tài khoản (nhân viên)
                        cmd.Parameters.AddWithValue("@HinhThucThanhToan", hinhThucTT); // Giá trị từ ComboBox
                       
                        cmd.Parameters.AddWithValue("@TienThuePhong", decimal.Parse(label20.Text.Replace(",", ""))); // Tiền thuê phòng
                        cmd.Parameters.AddWithValue("@PhiKhac", decimal.Parse(label18.Text.Replace(",", ""))); // Phí dịch vụ
                        cmd.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text); // Ghi chú
                        cmd.Parameters.AddWithValue("@TongTien", decimal.Parse(txtTongTienTT.Text.Replace(",", ""))); // Tổng tiền
                        cmd.Parameters.AddWithValue("@TrangThai", 1); // Trạng thái: 1 - Chưa thanh toán
                        cmd.Parameters.AddWithValue("@KhaDung", 1); // Khả dụng: 1 - Có hiệu lực

                        // Thực thi câu lệnh
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Tạo hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Tạo hóa đơn thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
