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
    public partial class FromHopDong : Form
    {
        string connetString = @"Data Source=DESKTOP-8LJR7DI\SQLEXPRESS;Initial Catalog=QuanLyChungCuMini2;Integrated Security=True;";
        public FromHopDong()
        {
            InitializeComponent();
            LoadCustomerList();
           
          //  DsPhongTrong();
          
        }
        #region Danh sach khach hang
        private void lstDanhSachKhachHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstDanhSachKhachHang.SelectedItems.Count > 0)
            {
                // Get the selected ListViewItem
                ListViewItem item = lstDanhSachKhachHang.SelectedItems[0];

                // Populate the controls with the corresponding values
                txtTenKh.Text = item.SubItems[1].Text; // HoTen
                txtSDT.Text = item.SubItems[2].Text; // SDT
                txtGiayTo.Text = item.SubItems[4].Text; // SoCCCD

                // Handle GhiChu
                // Handle NgaySinh (convert only if valid date exists)
                if (DateTime.TryParseExact(item.SubItems[3].Text, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime ngaySinh))
                {
                    dateTimePicker3.Value = ngaySinh;
                }
                else
                {
                    dateTimePicker3.Value = DateTime.Today; // Default value if date is invalid
                }
            }
        }

        private void LoadCustomerList()
        {
            // Clear any previous items in the ListView
            lstDanhSachKhachHang.Items.Clear();

            using (SqlConnection conn = new SqlConnection(connetString))
            {
                conn.Open();
                string selectQuery = "SELECT ID_KhachThue, HoTen, SDT, NgaySinh, SoCCCD, GhiChu, KhaDung FROM KhachThue";

                using (SqlCommand cmd = new SqlCommand(selectQuery, conn))
                {
                    try
                    {
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            // Create a new ListViewItem for each row
                            ListViewItem item = new ListViewItem(reader["ID_KhachThue"].ToString());
                            item.SubItems.Add(reader["HoTen"].ToString());
                            item.SubItems.Add(reader["SDT"].ToString());

                            // Handle NgaySinh (nullable)
                            if (reader["NgaySinh"] != DBNull.Value)
                            {
                                item.SubItems.Add(Convert.ToDateTime(reader["NgaySinh"]).ToString("dd/MM/yyyy"));
                            }
                            else
                            {
                                item.SubItems.Add("Không rõ");
                            }

                            item.SubItems.Add(reader["SoCCCD"].ToString());
                            item.SubItems.Add(reader["GhiChu"]?.ToString() ?? ""); // Handle nullable GhiChu
                            item.SubItems.Add(reader["KhaDung"].ToString() == "1" ? "Đang hoạt động" : "Không hoạt động");

                            // Add the item to the ListView
                            lstDanhSachKhachHang.Items.Add(item);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi tải danh sách khách hàng: " + ex.Message);
                    }
                }
            }
        }
        #endregion
        #region Tao Hoa Don / Kiem tra khach hang cu , moi
        private int AddNewCustomer(SqlConnection conn)
        {
            string hoTen = txtTenKh.Text; // Tên khách hàng
            string sdt = txtSDT.Text; // Số điện thoại
            string soCCCD = txtGiayTo.Text; // Số CCCD
            DateTime ngaySinh = dateTimePicker3.Value; // Ngày sinh
            string ghiChu = null; // Ghi chú
            int khaDung = 1; // Trạng thái khả dụng

            // Câu lệnh SQL thêm khách hàng mới
            string insertCustomerQuery = @"
        INSERT INTO KhachThue (HoTen, SDT, NgaySinh, SoCCCD, GhiChu, KhaDung)
        VALUES (@HoTen, @SDT, @NgaySinh, @SoCCCD, @GhiChu, @KhaDung);
        SELECT SCOPE_IDENTITY();";

            using (SqlCommand cmd = new SqlCommand(insertCustomerQuery, conn))
            {
                // Thêm các tham số cho câu lệnh SQL
                cmd.Parameters.AddWithValue("@HoTen", hoTen);
                cmd.Parameters.AddWithValue("@SDT", sdt);
                cmd.Parameters.AddWithValue("@NgaySinh", ngaySinh);
                cmd.Parameters.AddWithValue("@SoCCCD", soCCCD ?? (object)DBNull.Value); // Xử lý giá trị null
                cmd.Parameters.AddWithValue("@GhiChu", string.IsNullOrWhiteSpace(ghiChu) ? (object)DBNull.Value : ghiChu);
                cmd.Parameters.AddWithValue("@KhaDung", khaDung);

                try
                {
                    // Thực thi câu lệnh và lấy ID của khách hàng mới
                    object newId = cmd.ExecuteScalar();
                    return Convert.ToInt32(newId); // Trả về ID_KhachThue của khách hàng mới
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi thêm khách hàng mới: " + ex.Message);
                    return -1; // Trả về -1 nếu có lỗi
                }
            }
        }
        private void CreateInvoice()
        {
            using (SqlConnection conn = new SqlConnection(connetString))
            {
                conn.Open();
                string soGiayTo = txtGiayTo.Text;

                // Kiểm tra xem số giấy tờ đã tồn tại trong CSDL chưa
                string checkIdQuery = "SELECT ID_KhachThue FROM KhachThue WHERE SoCCCD = @SoGiayTo";
                int idKhachHang;

                using (SqlCommand checkCmd = new SqlCommand(checkIdQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@SoGiayTo", soGiayTo);
                    object result = checkCmd.ExecuteScalar();

                    if (result != null)
                    {
                        // Nếu số giấy tờ tồn tại, lấy ID_KH của khách hàng đã có
                        idKhachHang = Convert.ToInt32(result);
                        MessageBox.Show("Khach hang da ton tai ");
                        LoadCustomerList();
                    }
                    else
                    {
                        // Nếu số giấy tờ không tồn tại, tạo khách hàng mới và lấy ID_KH của khách hàng vừa tạo
                        idKhachHang = AddNewCustomer(conn);
                        LoadCustomerList();
                    }
                }

                // Tạo hóa đơn mới với ID_KH
                if (idKhachHang > 0)
                {
                    CreateContracts(idKhachHang);
                }
                else
                {
                    MessageBox.Show("Lỗi khi tạo khách hàng mới.");
                }
            }
        }

        private void CreateContracts(int idKhachHang)
        {
            using (SqlConnection conn = new SqlConnection(connetString))
            {
                conn.Open();

                // Duyệt qua từng dòng trong ListView3
                foreach (ListViewItem item in listView3.Items)
                {
                    try
                    {
                        // Lấy ID_PhongTro từ cột đầu tiên của ListView3
                        int idPhongTro = int.Parse(item.SubItems[0].Text);

                        // Lấy thông tin hợp đồng từ các textbox hoặc các điều khiển UI
                         
                        DateTime ngayBatDau = dtpNgayDen.Value;
                        DateTime ngayKetThuc = dtpNgayDi.Value;
                        float tienDatCoc = float.Parse(txtDatCoc.Text);
                        string dvt = "Ngay"; // Đơn vị tiền tệ
                        string ghiChu = txtGhiChu.Text ?? string.Empty; // Ghi chú, có thể null
                        byte khaDung = 1; // Hợp đồng khả dụng
                        DateTime ngayLap = DateTime.Today;

                        // Chuỗi SQL để thêm hợp đồng
                        string insertContractQuery = @"INSERT INTO HopDong (ID_PhongTro, ID_KhachThue, NgayBatDau, NgayKetThuc, TienDatCoc, DVT, GhiChu, KhaDung,NgayLap) 
                                               VALUES (@ID_PhongTro, @ID_KhachThue, @NgayBatDau, @NgayKetThuc, @TienDatCoc, @DVT, @GhiChu, @KhaDung,@NgayLap)";

                        using (SqlCommand cmd = new SqlCommand(insertContractQuery, conn))
                        {
                            // Thêm các tham số vào câu lệnh SQL
                            cmd.Parameters.AddWithValue("@ID_PhongTro", idPhongTro);
                            cmd.Parameters.AddWithValue("@ID_KhachThue", idKhachHang);
                            cmd.Parameters.AddWithValue("@NgayBatDau", ngayBatDau);
                            cmd.Parameters.AddWithValue("@NgayKetThuc", ngayKetThuc);
                            cmd.Parameters.AddWithValue("@TienDatCoc", tienDatCoc);
                            cmd.Parameters.AddWithValue("@DVT", dvt);
                            cmd.Parameters.AddWithValue("@GhiChu", ghiChu);
                            cmd.Parameters.AddWithValue("@KhaDung", khaDung);
                            cmd.Parameters.AddWithValue("@NgayLap", ngayLap);
                            // Thực thi câu lệnh
                            cmd.ExecuteNonQuery();
                        }
                    }
                    catch (Exception ex)
                    {
                        // Báo lỗi nếu có
                        MessageBox.Show($"Lỗi khi tạo hợp đồng cho ID_PhongTro {item.SubItems[0].Text}: {ex.Message}");
                    }
                }

                MessageBox.Show("Hợp đồng đã được tạo thành công cho tất cả các phòng trong danh sách!");
            }
        }


        #endregion

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }
        public void DsPhongTrong()
        {
            listView2.Items.Clear();

            using (SqlConnection conn = new SqlConnection(connetString))
            {
                conn.Open();

                // Câu lệnh SQL JOIN với bảng LoaiPhong để lấy thêm thông tin về loại phòng và giá phòng
                string selectQuery = @"
            SELECT PhongTro.ID_PhongTro, PhongTro.SoPhong, LoaiPhong.TenLoaiPhong, LoaiPhong.GiaThue
            FROM PhongTro
            INNER JOIN LoaiPhong ON PhongTro.ID_LoaiPhong = LoaiPhong.ID_LoaiPhong
            WHERE PhongTro.TrangThai = 0";

                using (SqlCommand cmd = new SqlCommand(selectQuery, conn))
                {
                    try
                    {
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            // Tạo một ListViewItem cho mỗi dòng
                            ListViewItem item = new ListViewItem(reader["ID_PhongTro"].ToString());
                            item.SubItems.Add(reader["SoPhong"].ToString());
                            item.SubItems.Add(reader["TenLoaiPhong"].ToString());  
                            item.SubItems.Add(reader["GiaThue"].ToString());       

                            // Thêm phần tử vào ListView
                            listView2.Items.Add(item);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi tải danh sách phòng: " + ex.Message);
                    }
                }
            }
        }

        //private void TaiDsDichVu()
        //{
        //    listView1.Items.Clear();

        //    using (SqlConnection conn = new SqlConnection(connetString))
        //    {
        //        conn.Open();
        //        string selectQuery = "SELECT ID_DichVu, TenDV, DonGia FROM DichVu";

        //        using (SqlCommand cmd = new SqlCommand(selectQuery, conn))
        //        {
        //            try
        //            {
        //                SqlDataReader reader = cmd.ExecuteReader();

        //                while (reader.Read())
        //                {
        //                    // Create a new ListViewItem for each row
        //                    ListViewItem item = new ListViewItem(reader["ID_DichVu"].ToString());
        //                    item.SubItems.Add(reader["TenDV"].ToString());
        //                    item.SubItems.Add(reader["DonGia"].ToString());



        //                    // Add the item to the ListView
        //                    listView1.Items.Add(item);
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                MessageBox.Show("Lỗi khi tải danh sách khách hàng: " + ex.Message);
        //            }
        //        }
        //    }
        //}

       
        private void TinhTienDichVu()
        {
            // Khởi tạo biến tổng tiền dịch vụ
            float totalPrice = 0;

            // Lặp qua tất cả các mục trong ListView1
            foreach (ListViewItem item in listView3.Items)
            {
                // Lấy giá trị đơn giá từ cột thứ 2 (cột Đơn giá)
                if (float.TryParse(item.SubItems[3].Text, out float servicePrice))  // Đảm bảo giá trị hợp lệ
                {
                    totalPrice += servicePrice; // Cộng dồn giá trị
                }
            }

            // Cập nhật tổng tiền vào TextBox
            textBox4.Text = totalPrice.ToString("N0"); // Định dạng số với dấu phân cách ngàn
        }

        private void listView4_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void listView2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listView2_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (listView2.SelectedItems.Count > 0)
                {
                    // Lấy phần tử đang được chọn trong ListView1
                    ListViewItem selectedItem = listView2.SelectedItems[0];

                    // Lấy thông tin từ ListView1
                    string idPhong = selectedItem.SubItems[0].Text;
                    string tenPhong = selectedItem.SubItems[1].Text;
                    string loaiPhong = selectedItem.SubItems[2].Text;
                    string gia = selectedItem.SubItems[3].Text;
                    // Kiểm tra trùng lặp trước khi thêm
                    foreach (ListViewItem item in listView3.Items)
                    {
                        if (item.SubItems[0].Text == idPhong)
                        {
                            MessageBox.Show("Dịch vụ này đã được thêm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Tạo một ListViewItem mới để thêm vào listView4
                    ListViewItem newItem = new ListViewItem(idPhong);
                    newItem.SubItems.Add(tenPhong);
                    newItem.SubItems.Add(loaiPhong);
                    newItem.SubItems.Add(gia);

                    // Thêm phần tử vào ListView4
                    listView3.Items.Add(newItem);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            TinhTienDichVu();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CreateInvoice();
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        #region TinhSoNgayO
        private void TinhSoNgay()
        {
            // Lấy giá trị từ hai DateTimePicker
            DateTime date1 = dtpNgayDen.Value.Date;
            DateTime date2 = dtpNgayDi.Value.Date;

            // Tính số ngày giữa hai ngày
            int soNgay = (date2 - date1).Days;

            if (soNgay < 30)
            {
                MessageBox.Show("Ngày ở DateTimePicker2 phải lớn hơn ngày ở DateTimePicker1 ít nhất 30 ngày.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            textBox1.Text = soNgay.ToString();
            
        }

        private void dtpNgayDen_ValueChanged(object sender, EventArgs e)
        {
            dtpNgayDi.MinDate = dtpNgayDen.Value.AddDays(30);
            TinhSoNgay();
        }
        #endregion
        public void LoadDanhSachPhong(DateTime ngayDen, DateTime ngayDi)
        {
            // Chuỗi kết nối tới cơ sở dữ liệu
            string connectionString = connetString;

            // Truy vấn SQL để lấy danh sách phòng trống
            string query = @"
                WITH HoaDonTrongKhoang AS (
                    SELECT 
                        HD.ID_HopDong, 
                        HD.NgayBatDau, 
                        HD.NgayKetThuc
                    FROM 
                        HopDong AS HD
                    WHERE 
                        (HD.NgayBatDau <= @NgayKetThuc) AND (HD.NgayKetThuc >= @NgayBatDau)
                )
                SELECT 
                    P.ID_PhongTro AS ID_Phong,
                    P.SoPhong,
                    LP.TenLoaiPhong AS HangPhong,
                    LP.GiaThue AS GiaPhong
                FROM 
                    PhongTro AS P
                INNER JOIN 
                    LoaiPhong AS LP ON P.ID_LoaiPhong = LP.ID_LoaiPhong
                WHERE 
                    P.KhaDung = 1
                    AND NOT EXISTS (
                        SELECT 1
                        FROM HoaDonTrongKhoang AS HD
                        WHERE HD.ID_HopDong IN (
                            SELECT ID_HopDong
                            FROM HopDong
                            WHERE ID_PhongTro = P.ID_PhongTro
                        )
                    )
                ORDER BY 
                    P.SoPhong;";

            try
            {
                // Mở kết nối với cơ sở dữ liệu
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Tạo câu lệnh SQL với tham số
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Thêm các tham số vào câu truy vấn
                        cmd.Parameters.AddWithValue("@NgayBatDau", ngayDen);
                        cmd.Parameters.AddWithValue("@NgayKetThuc", ngayDi);

                        // Thực thi truy vấn và lấy dữ liệu
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            // Dọn sạch ListView trước khi thêm dữ liệu mới
                            listView2.Items.Clear();

                            // Đọc từng dòng dữ liệu và thêm vào ListView
                            while (reader.Read())
                            {
                                // Tạo một item mới cho mỗi phòng
                                ListViewItem item = new ListViewItem(reader["ID_Phong"].ToString());
                                item.SubItems.Add(reader["SoPhong"].ToString());
                                item.SubItems.Add(reader["HangPhong"].ToString());
                                item.SubItems.Add(reader["GiaPhong"].ToString());

                                // Thêm item vào ListView
                                listView2.Items.Add(item);
                            }
                        }
                    }
                }
                // Sắp xếp các item trong ListView (tùy chọn)
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy dữ liệu: " + ex.Message);
            }
        }

        private void dtpNgayDi_ValueChanged(object sender, EventArgs e)
        {
            DateTime ngayDen = dtpNgayDen.Value;
            DateTime ngayDi = dtpNgayDi.Value;
            LoadDanhSachPhong(ngayDen,ngayDi);
        }

        private void FromHopDong_Load(object sender, EventArgs e)
        {

        }
    }
}