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
    public partial class dgvHopDong : Form
    {
        string connetString = @"Data Source=DESKTOP-8LJR7DI\SQLEXPRESS;Initial Catalog=QuanLyChungCuMini2;Integrated Security=True;";
        public dgvHopDong()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DateTime ngayDen = dtp1.Value;
            DateTime ngayDi = dtp2.Value;
            //LoadDanhSachHopDong(ngayDi, ngayDen);
        }
       
            public void LoadDanhSachHopDong(DateTime start, DateTime end)
            {
                // Chuỗi kết nối tới cơ sở dữ liệu
                string connectionString = connetString;

                // Truy vấn SQL để lấy danh sách hợp đồng cùng danh sách dịch vụ
                string query = @"
                        SELECT 
                            HD.ID_HopDong,
                            KT.HoTen AS TenKhachThue,
                            HD.NgayBatDau,
                            HD.NgayKetThuc,
                            HD.NgayLap,
                            STRING_AGG(DV.TenDV, ', ') AS DanhSachDichVu
                        FROM 
                            HopDong AS HD
                        INNER JOIN 
                            KhachThue AS KT ON HD.ID_KhachThue = KT.ID_KhachThue
                        LEFT JOIN 
                            DichVuDK AS DVDK ON HD.ID_HopDong = DVDK.ID_HopDong
                        LEFT JOIN 
                            DichVu AS DV ON DVDK.ID_DichVu = DV.ID_DichVu 
                        WHERE 
                            (HD.NgayBatDau <= @StartDate) AND (HD.NgayKetThuc >= @EndDate)
                        GROUP BY 
                            HD.ID_HopDong, KT.HoTen, HD.NgayBatDau, HD.NgayKetThuc, HD.KhaDung ,HD.NgayLap
                        ORDER BY 
                            HD.NgayBatDau;";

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
                            cmd.Parameters.AddWithValue("@StartDate", start);
                            cmd.Parameters.AddWithValue("@EndDate", end);

                            // Tạo một DataTable để chứa dữ liệu
                            DataTable dt = new DataTable();

                            // Sử dụng SqlDataAdapter để điền dữ liệu vào DataTable
                            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                            {
                                da.Fill(dt);
                            }

                            // Gán dữ liệu vào DataGridView
                            dataGridView1.DataSource = dt;

                            // Tùy chỉnh tiêu đề cột trong DataGridView
                            dataGridView1.Columns["ID_HopDong"].HeaderText = "Mã Hợp Đồng";
                            dataGridView1.Columns["TenKhachThue"].HeaderText = "Khách Thuê";
                            dataGridView1.Columns["NgayBatDau"].HeaderText = "Ngày Bắt Đầu";
                            dataGridView1.Columns["NgayKetThuc"].HeaderText = "Ngày Kết Thúc";
                          
                            dataGridView1.Columns["DanhSachDichVu"].HeaderText = "Dịch Vụ";
                            dataGridView1.Columns["NgayLap"].HeaderText = "Ngày Lập";
                    }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải danh sách hợp đồng: " + ex.Message);
                }
            }
        private void dtp1_ValueChanged(object sender, EventArgs e)
        {
            DateTime ngayDen = dtp1.Value;
            DateTime ngayDi = dtp2.Value;
            LoadDanhSachHopDong(ngayDi, ngayDen);
        }

        private void dtp2_ValueChanged(object sender, EventArgs e)
        {
            DateTime ngayDen = dtp1.Value;
            DateTime ngayDi = dtp2.Value;
            LoadDanhSachHopDong(ngayDi, ngayDen);
        }

        private void dgvHopDong_Load(object sender, EventArgs e)
        {
            DateTime ngayDen = dtp1.Value;
            DateTime ngayDi = dtp2.Value;
            LoadDanhSachHopDong(ngayDi, ngayDen);
            dataGridView1.CellClick += dataGridView1_CellClick;
           
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
          
        }
        string ID ;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra xem có ô nào được chọn hay không
            if (e.RowIndex >= 0) // Đảm bảo chỉ xử lý khi người dùng nhấn vào một dòng hợp lệ
            {
                // Lấy dòng được chọn
                DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];

                // Gán giá trị từ các ô trong dòng vào các control
                txtTenKh.Text = selectedRow.Cells["TenKhachThue"].Value?.ToString() ?? string.Empty;
                txtIDHD.Text = selectedRow.Cells["ID_HopDong"].Value?.ToString() ?? string.Empty;
                textBox1.Text = selectedRow.Cells["NgayLap"].Value?.ToString() ?? string.Empty;

                // Cập nhật ngày bắt đầu và ngày kết thúc
                dtpNgayDen.Value = DateTime.TryParse(selectedRow.Cells["NgayBatDau"].Value?.ToString(), out DateTime ngayBatDau) ? ngayBatDau : DateTime.Today;
                dtpNgayDen.Value = DateTime.TryParse(selectedRow.Cells["NgayKetThuc"].Value?.ToString(), out DateTime ngayKetThuc) ? ngayKetThuc : DateTime.Today;

                // Sau khi chọn một dòng hợp đồng, tải danh sách dịch vụ liên quan
                TaiDsDichVu();
            }
        }

        private void TaiDsDichVu()
        {
            listView2.Items.Clear();

            using (SqlConnection conn = new SqlConnection(connetString))
            {
                // Lấy giá trị ID_HopDong từ txtIDHD
                string ID1 = txtIDHD.Text;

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
                                listView2.Items.Add(item);
                            }
                        }
                    }  ID = txtIDHD.Text;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải danh sách dịch vụ: " + ex.Message);
                }
              
            }
        }

        private void txtGiayTo_TextChanged(object sender, EventArgs e)
        {

        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Lấy số ngày cần thêm từ TextBox
            int soNgay = 0;
            if (!int.TryParse(txtGiaHan.Text, out soNgay))
            {
                MessageBox.Show("Số ngày không hợp lệ.");
                return;
            }

            // Lấy ngày kết thúc hợp đồng hiện tại từ DataGridView
            DateTime ngayKetThuc = dtpNgayDen.Value;

            // Cộng thêm số ngày vào ngày kết thúc
            DateTime ngayKetThucMoi = ngayKetThuc.AddDays(soNgay);

            // Cập nhật lại ngày kết thúc trong cơ sở dữ liệu
            string idHopDong = txtIDHD.Text;
            using (SqlConnection conn = new SqlConnection(connetString))
            {
                try
                {
                    conn.Open();

                    // Cập nhật ngày kết thúc hợp đồng
                    string updateQuery = @"UPDATE HopDong
                                   SET NgayKetThuc = @NgayKetThucMoi
                                   WHERE ID_HopDong = @ID_HopDong";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@NgayKetThucMoi", ngayKetThucMoi);
                        cmd.Parameters.AddWithValue("@ID_HopDong", idHopDong);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Cập nhật ngày kết thúc hợp đồng thành công.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi cập nhật ngày kết thúc hợp đồng: " + ex.Message);
                }
            }

            // Cập nhật lại danh sách dịch vụ của hợp đồng
            UpdateDanhSachDichVu(idHopDong);

            // Tải lại danh sách hợp đồng
            DateTime ngayDen = dtp1.Value;
            DateTime ngayDi = dtp2.Value;
            LoadDanhSachHopDong(ngayDi, ngayDen);
        }

        private void UpdateDanhSachDichVu(string idHopDong)
        {
            // Lấy danh sách dịch vụ đã chọn
            foreach (ListViewItem item in listView2.Items)
            {
                string idDichVu = item.SubItems[0].Text;

                // Kiểm tra xem dịch vụ này đã tồn tại trong hợp đồng chưa
                using (SqlConnection conn = new SqlConnection(connetString))
                {
                    try
                    {
                        conn.Open();

                        // Kiểm tra nếu dịch vụ đã tồn tại trong hợp đồng, không làm gì
                        string checkQuery = @"SELECT COUNT(*) FROM DichVuDK 
                                      WHERE ID_HopDong = @ID_HopDong AND ID_DichVu = @ID_DichVu";

                        using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@ID_HopDong", idHopDong);
                            cmd.Parameters.AddWithValue("@ID_DichVu", idDichVu);

                            int count = (int)cmd.ExecuteScalar();

                            // Nếu dịch vụ chưa tồn tại, thì thêm mới
                            if (count == 0)
                            {
                                string insertQuery = @"INSERT INTO DichVuDK (ID_HopDong, ID_DichVu, KhaDung)
                                               VALUES (@ID_HopDong, @ID_DichVu, 1)";
                                using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                                {
                                    insertCmd.Parameters.AddWithValue("@ID_HopDong", idHopDong);
                                    insertCmd.Parameters.AddWithValue("@ID_DichVu", idDichVu);

                                    insertCmd.ExecuteNonQuery();
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi cập nhật danh sách dịch vụ: " + ex.Message);
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Lấy số ngày cần thêm từ TextBox
            int soNgay = 0;
            if (!int.TryParse(txtGiaHan.Text, out soNgay))
            {
                MessageBox.Show("Số ngày không hợp lệ.");
                return;
            }

            // Lấy ngày kết thúc hợp đồng hiện tại từ DataGridView
            DateTime ngayKetThuc = dtpNgayDen.Value;

            // Cộng thêm số ngày vào ngày kết thúc
            DateTime ngayKetThucMoi = ngayKetThuc.AddDays(soNgay);

            // Cập nhật lại ngày kết thúc trong cơ sở dữ liệu
            string idHopDong = txtIDHD.Text;
            using (SqlConnection conn = new SqlConnection(connetString))
            {
                try
                {
                    conn.Open();

                    // Cập nhật ngày kết thúc hợp đồng
                    string updateQuery = @"UPDATE HopDong
                                   SET NgayKetThuc = @NgayKetThucMoi
                                   WHERE ID_HopDong = @ID_HopDong";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@NgayKetThucMoi", ngayKetThucMoi);
                        cmd.Parameters.AddWithValue("@ID_HopDong", idHopDong);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Cập nhật ngày kết thúc hợp đồng thành công.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi cập nhật ngày kết thúc hợp đồng: " + ex.Message);
                }
            }

            // Cập nhật lại danh sách dịch vụ của hợp đồng
            UpdateDanhSachDichVu(idHopDong);

            // Tải lại danh sách hợp đồng
            DateTime ngayDen = dtp1.Value;
            DateTime ngayDi = dtp2.Value;
            LoadDanhSachHopDong(ngayDi, ngayDen);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtIDHD.Text))
            { 
                QuanLyDichVu.IDHopDong = ID;
                QuanLyDichVu qldv = new QuanLyDichVu();
                qldv.ReloadDanhSachDichVu += TaiDsDichVu;
                
                qldv.ReloadDanhSachDichVu += () =>
                {
                    DateTime ngayDen = dtp1.Value;
                    DateTime ngayDi = dtp2.Value;
                    LoadDanhSachHopDong(ngayDi, ngayDen);
                };
                qldv.ShowDialog(this);
               
            }
            else
            {
                MessageBox.Show("Không có hợp đồng nào để sửa dịch vụ");
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
