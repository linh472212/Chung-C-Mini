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
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace QuanLyChungCu
{
    public partial class Form1 : Form
    {
        string connetString = @"Data Source=DESKTOP-8LJR7DI\SQLEXPRESS;Initial Catalog=QuanLyChungCuMini2;Integrated Security=True;";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadRoomList();
            InitializeRoomTypeComboBox();


        }
        #region SoDoPhong

        public void LoadRoomList()
        {
            using (SqlConnection conn = new SqlConnection(connetString))
            {
                conn.Open();

                // Lấy danh sách tầng
                string getFloorsQuery = "SELECT ID_Tang, TenTang FROM Tang WHERE KhaDung = 1";
                SqlCommand getFloorsCmd = new SqlCommand(getFloorsQuery, conn);
                SqlDataAdapter floorAdapter = new SqlDataAdapter(getFloorsCmd);
                DataTable floorTable = new DataTable();
                floorAdapter.Fill(floorTable);

                // Duyệt qua từng tầng và tạo GroupBox
                foreach (DataRow floorRow in floorTable.Rows)
                {
                    int floorId = Convert.ToInt32(floorRow["ID_Tang"]);
                    string floorName = floorRow["TenTang"].ToString();

                    // Tạo GroupBox cho mỗi tầng
                    GroupBox groupBox = new GroupBox();
                    groupBox.Text = floorName;
                    groupBox.Padding = new Padding(5);
                    groupBox.Margin = new Padding(5);

                    // Tạo FlowLayoutPanel để chứa các phòng
                    FlowLayoutPanel roomPanel = new FlowLayoutPanel();
                    roomPanel.Dock = DockStyle.Fill;
                    roomPanel.AutoScroll = true;

                    // Lấy danh sách các phòng cho tầng hiện tại
                    string getRoomsQuery = @"
                SELECT p.ID_PhongTro, p.SoPhong, lp.TenLoaiPhong, lp.GiaThue, p.TrangThai
                FROM PhongTro p
                JOIN LoaiPhong lp ON p.ID_LoaiPhong = lp.ID_LoaiPhong
                WHERE p.ID_Tang = @floorId AND p.KhaDung = 1";

                    SqlCommand getRoomsCmd = new SqlCommand(getRoomsQuery, conn);
                    getRoomsCmd.Parameters.AddWithValue("@floorId", floorId);

                    SqlDataAdapter roomAdapter = new SqlDataAdapter(getRoomsCmd);
                    DataTable roomTable = new DataTable();
                    roomAdapter.Fill(roomTable);

                    int maxRoomsPerRow = 6;
                    int totalRooms = roomTable.Rows.Count;
                    int totalRows = (int)Math.Ceiling((double)totalRooms / maxRoomsPerRow);

                    foreach (DataRow roomRow in roomTable.Rows)
                    {
                        string roomNumber = roomRow["SoPhong"].ToString();
                        string roomCategory = roomRow["TenLoaiPhong"].ToString();
                        int roomStatus = Convert.ToInt32(roomRow["TrangThai"]);
                        int roomId = Convert.ToInt32(roomRow["ID_PhongTro"]);
                        float roomPrice = Convert.ToSingle(roomRow["GiaThue"]);

                        // Tạo đối tượng lưu trữ thông tin phòng
                        var roomInfo = new
                        {
                            RoomId = roomId,
                            RoomStatus = roomStatus
                        };

                        Button roomButton = new Button
                        {
                            Text = $"Phòng {roomNumber}\n\n{roomCategory}",
                            Size = new Size(110, 70),
                            Tag = roomInfo,
                            ContextMenuStrip = contextMenuStrip1 // Gán ContextMenuStrip cho mỗi Button
                        };

                        switch (roomStatus)
                        {
                            case 1:
                                roomButton.BackColor = Color.Orange; // Phòng khả dụng
                                break;
                            case 0:
                                roomButton.BackColor = Color.LightGreen; // Phòng đang thuê
                                break;
                            case 2:
                                roomButton.BackColor = Color.Gray; // Phòng bảo trì
                                break;
                            case 3:
                                roomButton.BackColor = Color.Red; // Sắp hết hợp đồng
                                break;
                                case 4:
                                roomButton.BackColor = Color.Aqua; // 
                                break;
                            default:
                                roomButton.BackColor = Color.LightGray; // Trạng thái không xác định
                                break;
                        }

                        roomButton.Margin = new Padding(3);
                        roomButton.TextAlign = ContentAlignment.MiddleLeft;

                        // Thêm sự kiện Click cho mỗi nút phòng
                        roomButton.Click += RoomButton_Click;

                        // Thêm hình ảnh vào nút
                        try
                        {
                            roomButton.Image = Image.FromFile("C:\\Users\\LUAN\\Pictures\\BT\\twopeople.png");
                            roomButton.ImageAlign = ContentAlignment.MiddleRight;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Không thể tải hình ảnh: {ex.Message}");
                        }

                        roomPanel.Controls.Add(roomButton);
                    }

                    // Thiết lập kích thước cho groupBox dựa trên tổng số dòng
                    groupBox.Height = totalRows * 90 + 40;
                    groupBox.Width = 850;

                    // Thêm roomPanel vào groupBox và groupBox vào flowLayoutPanel1
                    groupBox.Controls.Add(roomPanel);
                    flowLayoutPanel1.Controls.Add(groupBox);
                }

                conn.Close();
            }
        }
        public int ID;
        public void RoomButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;
            if (clickedButton != null)
            {
                var roomInfo = clickedButton.Tag as dynamic;
                if (roomInfo != null)
                {
                    int roomId = roomInfo.RoomId;
                    DateTime currentDate = DateTime.Now.Date;

                    string query = @"
                SELECT 
                    HD.ID_HopDong, 
                    KH.HoTen AS TenKH, 
                    P.SoPhong, 
                    HD.NgayBatDau AS NgayToi, 
                    HD.NgayKetThuc AS NgayDi, 
                    KH.SDT, 
                    KH.SoCCCD AS SoGiayTo
                FROM 
                    HopDong HD
                INNER JOIN 
                    PhongTro P ON HD.ID_PhongTro = P.ID_PhongTro
                INNER JOIN 
                    KhachThue KH ON HD.ID_KhachThue = KH.ID_KhachThue
                WHERE 
                    P.ID_PhongTro = @ID_Phong
                    AND @CurrentDate BETWEEN CONVERT(date, HD.NgayBatDau) AND CONVERT(date, HD.NgayKetThuc)
                    AND P.TrangThai IN (1, 4, 3)
                ORDER BY 
                    P.SoPhong;";

                    using (SqlConnection conn = new SqlConnection(connetString))
                    {
                        conn.Open();

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@ID_Phong", roomId);
                            cmd.Parameters.AddWithValue("@CurrentDate", currentDate);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    int contractId = Convert.ToInt32(reader["ID_HopDong"]);
                                    string customerName = reader["TenKH"].ToString();
                                    string startDate = reader["NgayToi"].ToString();
                                    string endDate = reader["NgayDi"].ToString();
                                    string phone = reader["SDT"].ToString();
                                    string idCard = reader["SoGiayTo"].ToString();

                                    // Hiển thị thông tin vào các TextBox
                                    textBox11.Text = idCard;
                                    txtSoDienThoai.Text = phone;
                                    txtTenKhach.Text = customerName;
                                    dateTimePicker6.Text = startDate;
                                    dateTimePicker5.Text = endDate;

                                    // Lưu ID_HopDong để sau này sử dụng khi cần
                                   ID = contractId;
                                    LoadRoomsByID_HD(ID);
                                    TaiDsDichVu();
                                }
                                else
                                {
                                    // Nếu không có hợp đồng nào thỏa mãn, thông báo cho người dùng
                                    MessageBox.Show("Không có hợp đồng cho phòng này.");
                                }
                            }
                        }
                    }
                }
            }
        }
        private void LoadRoomsByID_HD(int idHD)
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
                        cmd.Parameters.AddWithValue("@ID_HopDong", idHD);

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

        private void TaiDsDichVu()
        {
            listView1.Items.Clear();

            using (SqlConnection conn = new SqlConnection(connetString))
            {
                // Lấy giá trị ID_HopDong từ txtIDHD
                int ID1 = ID;

                try
                {
                    // Mở kết nối đến cơ sở dữ liệu
                    conn.Open();

                    // Sử dụng ID1 để lọc các dịch vụ theo ID_HopDong
                    string selectQuery = @"SELECT
                                    DV.ID_DichVu,
                                    DV.TenDV,
                                    DV.DonGia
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
                                // Tạo một item mới cho mỗi dịch vụ
                                ListViewItem item = new ListViewItem(reader["ID_DichVu"].ToString());
                                item.SubItems.Add(reader["TenDV"].ToString());
                                item.SubItems.Add(reader["DonGia"].ToString());
                                // Thêm item vào ListView
                                listView1.Items.Add(item);
                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải danh sách dịch vụ: " + ex.Message);
                }

            }
        }
        #endregion

        #region Tim Kiem
        private void InitializeRoomTypeComboBox()
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Tất cả"); // Thêm mục "Tất cả"

            using (SqlConnection conn = new SqlConnection(connetString))
            {
                conn.Open();
                string query = "SELECT TenLoaiPhong FROM LoaiPhong WHERE KhaDung = 1";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string roomType = reader.GetString(0);
                        comboBox1.Items.Add(roomType); // Thêm các loại phòng vào ComboBox
                    }
                }
            }

            comboBox1.SelectedIndex = 0; // Mặc định chọn "Tất cả"
        }
        private void LoadFilteredRoomList(string roomType)
        {
            using (SqlConnection conn = new SqlConnection(connetString))
            {
                conn.Open();
                string query = @"
            SELECT 
                Tang.ID_Tang, Tang.TenTang, 
                PhongTro.ID_PhongTro, PhongTro.SoPhong, 
                LoaiPhong.GiaThue, LoaiPhong.TenLoaiPhong, 
                PhongTro.TrangThai 
            FROM 
                PhongTro
            INNER JOIN 
                LoaiPhong ON PhongTro.ID_LoaiPhong = LoaiPhong.ID_LoaiPhong
            INNER JOIN 
                Tang ON PhongTro.ID_Tang = Tang.ID_Tang
            WHERE 
                LoaiPhong.TenLoaiPhong = @roomType AND PhongTro.KhaDung = 1";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@roomType", roomType);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable roomTable = new DataTable();
                adapter.Fill(roomTable);

                // Xóa các nút hiện có trước khi thêm nút mới
                flowLayoutPanel1.Controls.Clear();

                // Duyệt qua từng phòng và hiển thị lên flowLayoutPanel1
                foreach (DataRow roomRow in roomTable.Rows)
                {
                    string roomNumber = roomRow["SoPhong"].ToString();
                    string roomCategory = roomRow["TenLoaiPhong"].ToString();
                    int roomStatus = Convert.ToInt32(roomRow["TrangThai"]);
                    int roomId = Convert.ToInt32(roomRow["ID_PhongTro"]);
                    float roomPrice = Convert.ToSingle(roomRow["GiaThue"]);

                    Button roomButton = new Button
                    {
                        Text = $"Phòng {roomNumber}\n\n{roomCategory}",
                        Size = new Size(110, 70),
                        Margin = new Padding(3),
                        TextAlign = ContentAlignment.MiddleLeft
                    };

                    // Đặt màu sắc theo trạng thái phòng
                    switch (roomStatus)
                    {
                        case 1:
                            roomButton.BackColor = Color.Orange; // Phòng khả dụng
                            break;
                        case 0:
                            roomButton.BackColor = Color.LightGreen; // Phòng đã thuê
                            break;
                        case 2:
                            roomButton.BackColor = Color.Gray; // Đang bảo trì
                            break;
                        case 3:
                            roomButton.BackColor = Color.Red; // Phòng hỏng
                            break;
                        default:
                            roomButton.BackColor = Color.LightGray; // Trạng thái khác
                            break;
                    }

                    // Thêm hình ảnh vào nút
                    try
                    {
                        roomButton.Image = Image.FromFile("C:\\Users\\LUAN\\Pictures\\BT\\twopeople.png");
                        roomButton.ImageAlign = ContentAlignment.MiddleRight;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Không thể tải hình ảnh: {ex.Message}");
                    }

                    // Gắn sự kiện click vào nút nếu cần
                    roomButton.Click += (sender, e) =>
                    {
                        MessageBox.Show($"Phòng {roomNumber}\nGiá thuê: {roomPrice}");
                    };

                    flowLayoutPanel1.Controls.Add(roomButton);
                }
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
          {
            string selectedRoomType = comboBox1.SelectedItem.ToString();

            flowLayoutPanel1.Controls.Clear(); // Xóa các phòng hiện tại

            if (selectedRoomType == "Tất cả")
            {
                LoadRoomList(); // Tải toàn bộ danh sách phòng
            }
            else
            {
                LoadFilteredRoomList(selectedRoomType); // Tải phòng theo loại đã chọn
            }
        }

        #endregion

        #region TimKiemTheo trang thai phong 
        private void LoadRoomListByStatus(int roomStatus)
        {
            using (SqlConnection conn = new SqlConnection(connetString))
            {
                conn.Open();

                string query = @"
                 SELECT 
                Tang.ID_Tang, Tang.TenTang, 
                PhongTro.ID_PhongTro, PhongTro.SoPhong, 
                LoaiPhong.GiaThue, LoaiPhong.TenLoaiPhong, 
                PhongTro.TrangThai 
                 FROM 
                PhongTro
                  INNER JOIN 
                LoaiPhong ON PhongTro.ID_LoaiPhong = LoaiPhong.ID_LoaiPhong
                  INNER JOIN 
                Tang ON PhongTro.ID_Tang = Tang.ID_Tang
                 WHERE 
                PhongTro.TrangThai = @roomStatus AND PhongTro.KhaDung = 1";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@roomStatus", roomStatus);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable roomTable = new DataTable();
                adapter.Fill(roomTable);

                // Xóa danh sách phòng cũ trước khi thêm mới
                flowLayoutPanel1.Controls.Clear();

                // Duyệt qua danh sách phòng
                foreach (DataRow roomRow in roomTable.Rows)
                {
                    string roomNumber = roomRow["SoPhong"].ToString();
                    string roomCategory = roomRow["TenLoaiPhong"].ToString();
                    int roomStatusDb = Convert.ToInt32(roomRow["TrangThai"]);
                    int roomId = Convert.ToInt32(roomRow["ID_PhongTro"]);
                    float roomPrice = Convert.ToSingle(roomRow["GiaThue"]);

                    Button roomButton = new Button
                    {
                        Text = $"Phòng {roomNumber}\n\n{roomCategory}",
                        Size = new Size(110, 70),
                        Tag = roomId, // Lưu ID phòng để truy cập khi cần
                        Margin = new Padding(3),
                        TextAlign = ContentAlignment.MiddleLeft
                    };

                    // Cài đặt màu sắc theo trạng thái phòng
                    switch (roomStatusDb)
                    {
                        case 1:
                            roomButton.BackColor = Color.Orange; // Phòng khả dụng
                            break;
                        case 0:
                            roomButton.BackColor = Color.LightGreen; // Phòng đã thuê
                            break;
                        case 2:
                            roomButton.BackColor = Color.Gray; // Đang bảo trì
                            break;
                        case 3:
                            roomButton.BackColor = Color.Red; // Phòng hỏng
                            break;
                        default:
                            roomButton.BackColor = Color.LightGray; // Trạng thái khác
                            break;
                    }

                    // Thêm hình ảnh vào nút
                    try
                    {
                        roomButton.Image = Image.FromFile("C:\\Users\\LUAN\\Pictures\\BT\\twopeople.png");
                        roomButton.ImageAlign = ContentAlignment.MiddleRight;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Không thể tải hình ảnh: {ex.Message}");
                    }

                    // Gắn sự kiện click vào button nếu cần
                    roomButton.Click += (sender, e) =>
                    {
                        MessageBox.Show($"Thông tin phòng:\nPhòng {roomNumber}\nGiá thuê: {roomPrice}\nLoại: {roomCategory}");
                    };

                    // Thêm button vào FlowLayoutPanel
                    flowLayoutPanel1.Controls.Add(roomButton);
                }

                conn.Close();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();
            LoadRoomList();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            LoadRoomListByStatus(3);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LoadRoomListByStatus(4);
        }

        private void btnPhongTrong_Click(object sender, EventArgs e)
        {
            LoadRoomListByStatus(0);
        }

        private void btnPhongDo_Click(object sender, EventArgs e)
        {
            LoadRoomListByStatus(2);
        }

        private void btnPhongO_Click(object sender, EventArgs e)
        {
            LoadRoomListByStatus(1);
        }
        #endregion

        #region From dat Phong
        private void đặtPhòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FromHopDong hd = new FromHopDong();
            hd.ShowDialog();
        }
        #endregion
        #region Kiem tra va cap nhat trang thai theo hop dong 

        public void KiemTraVaCapNhatTrangThaiPhong()
        {
            List<string> danhSachPhongTrangThai1 = new List<string>();

            using (SqlConnection conn = new SqlConnection(connetString))
            {
                conn.Open();

                // Bắt đầu giao dịch
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Kiểm tra và cập nhật phòng có Ngày Kết Thúc bằng ngày hiện tại (chuyển trạng thái phòng sang 4)
                        string queryNgayKetThuc = @"
                            SELECT p.ID_PhongTro, p.SoPhong, p.TrangThai
                            FROM HopDong hd
                            JOIN PhongTro p ON hd.ID_PhongTro = p.ID_PhongTro
                            WHERE CONVERT(date, hd.NgayKetThuc) = CONVERT(date, GETDATE())";

                        SqlCommand cmdNgayKetThuc = new SqlCommand(queryNgayKetThuc, conn, transaction);
                        SqlDataReader readerNgayKetThuc = cmdNgayKetThuc.ExecuteReader();

                        List<int> phongCanCapNhatTrangThai4 = new List<int>();

                        while (readerNgayKetThuc.Read())
                        {
                            int idPhong = readerNgayKetThuc.GetInt32(0);
                            string soPhong = readerNgayKetThuc.GetString(1);
                            int trangThai = readerNgayKetThuc.GetByte(2);

                            // Thêm phòng vào danh sách cần cập nhật trạng thái 4
                            if (trangThai == 1)
                                phongCanCapNhatTrangThai4.Add(idPhong);
                        }

                        readerNgayKetThuc.Close();

                        if (phongCanCapNhatTrangThai4.Count > 0)
                        {
                            string updateQueryNgayKetThuc = @"
                    UPDATE PhongTro
                    SET TrangThai = 4
                    WHERE ID_PhongTro IN (" + string.Join(",", phongCanCapNhatTrangThai4) + ")";

                            SqlCommand updateCmdNgayKetThuc = new SqlCommand(updateQueryNgayKetThuc, conn, transaction);
                            updateCmdNgayKetThuc.ExecuteNonQuery();
                        }

                        // 2. Kiểm tra và cập nhật phòng có Ngày Bắt Đầu bằng ngày hiện tại (chuyển trạng thái phòng từ 0 sang 3)
                        string queryNgayBatDau = @"
                SELECT p.ID_PhongTro, p.SoPhong, p.TrangThai
                FROM HopDong hd
                JOIN PhongTro p ON hd.ID_PhongTro = p.ID_PhongTro
                WHERE CONVERT(date, hd.NgayBatDau) = CONVERT(date, GETDATE())";

                        SqlCommand cmdNgayBatDau = new SqlCommand(queryNgayBatDau, conn, transaction);
                        SqlDataReader readerNgayBatDau = cmdNgayBatDau.ExecuteReader();

                        List<int> phongCanCapNhatTrangThai3 = new List<int>();

                        while (readerNgayBatDau.Read())
                        {
                            int idPhong = readerNgayBatDau.GetInt32(0);
                            string soPhong = readerNgayBatDau.GetString(1);
                            int trangThai = readerNgayBatDau.GetByte(2);

                            if (trangThai == 0)
                            {
                                // Thêm phòng vào danh sách cần cập nhật trạng thái 3
                                phongCanCapNhatTrangThai3.Add(idPhong);
                            }
                            else if (trangThai == 1)
                            {
                                // Thêm phòng vào danh sách để thông báo (phòng đang bận)
                                danhSachPhongTrangThai1.Add(soPhong);
                            }
                        }

                        readerNgayBatDau.Close();

                        if (phongCanCapNhatTrangThai3.Count > 0)
                        {
                            string updateQueryNgayBatDau = @"
                    UPDATE PhongTro
                    SET TrangThai = 3
                    WHERE ID_PhongTro IN (" + string.Join(",", phongCanCapNhatTrangThai3) + ")";

                            SqlCommand updateCmdNgayBatDau = new SqlCommand(updateQueryNgayBatDau, conn, transaction);
                            updateCmdNgayBatDau.ExecuteNonQuery();
                        }

                        // Xác nhận giao dịch
                        transaction.Commit();

                        // Thông báo về các phòng có trạng thái 1 (nếu có)
                        if (danhSachPhongTrangThai1.Count > 0)
                        {
                            string thongBao = "Các phòng sau đang bận và không thể cập nhật trạng thái: " +
                                              string.Join(", ", danhSachPhongTrangThai1);
                            MessageBox.Show(thongBao);
                        }
                        else
                        {
                            MessageBox.Show("kHONG CO PHONG");
                        }
                    }
                    catch (Exception ex)
                    {
                        // Rollback giao dịch nếu có lỗi
                        transaction.Rollback();
                        MessageBox.Show("Có lỗi xảy ra: " + ex.Message);
                    }
                }
            }
        }


        #endregion

        private void button5_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();
            KiemTraVaCapNhatTrangThaiPhong();
            LoadRoomList();
        }
       
        private void quảnLýHợpĐồngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dgvHopDong qlhp = new dgvHopDong();
            qlhp.ShowDialog(this);
        }

        private void quảnLýPhòngToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void button21_Click(object sender, EventArgs e)
        {
            TinhTienDicVu tt = new TinhTienDicVu();
            TinhTienDicVu.IDHopDong = ID;
            tt.ShowDialog(this);
            HoaDon.ID = ID;
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            HoaDon.ID = ID;
            HoaDon hoaDon = new HoaDon();
            hoaDon.ShowDialog(this);
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            QuanLyLoaiPhong quanLyLoaiPhong = new QuanLyLoaiPhong();
            quanLyLoaiPhong.ShowDialog(this);
        }
    }
}
