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
    public partial class QuanLyDichVu : Form
    {
        string connetString = @"Data Source=DESKTOP-8LJR7DI\SQLEXPRESS;Initial Catalog=QuanLyChungCuMini2;Integrated Security=True;";
        public static string IDHopDong;

        public delegate void ReloadDanhSachDichVuHandler();
        public ReloadDanhSachDichVuHandler ReloadDanhSachDichVu;

        public QuanLyDichVu()
        {
            InitializeComponent();
        }

        private void QuanLyDichVu_Load(object sender, EventArgs e)
        {
            TaiDsDichVu();
            TaiDsDichVu2();
        }
        #region XuatDanhSachDich Vu
        private void TaiDsDichVu()
        {
            lvDSDV.Items.Clear();

            using (SqlConnection conn = new SqlConnection(connetString))
            {
                conn.Open();
                string selectQuery = "SELECT ID_DichVu, TenDV, DonGia FROM DichVu";

                using (SqlCommand cmd = new SqlCommand(selectQuery, conn))
                {
                    try
                    {
                        SqlDataReader reader = cmd.ExecuteReader();

                        while (reader.Read())
                        {
                            // Create a new ListViewItem for each row
                            ListViewItem item = new ListViewItem(reader["ID_DichVu"].ToString());
                            item.SubItems.Add(reader["TenDV"].ToString());
                            item.SubItems.Add(reader["DonGia"].ToString());



                            // Add the item to the ListView
                            lvDSDV.Items.Add(item);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi tải danh sách khách hàng: " + ex.Message);
                    }
                }
            }
        }
        private void TaiDsDichVu2()
        {
            listView1.Items.Clear();

            using (SqlConnection conn = new SqlConnection(connetString))
            {
                // Lấy giá trị ID_HopDong từ txtIDHD
                string ID1 = IDHopDong;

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

        private void lvDSDV_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (lvDSDV.SelectedItems.Count > 0)
                {
                    // Lấy phần tử đang được chọn trong ListView1
                    ListViewItem selectedItem = lvDSDV.SelectedItems[0];

                    // Lấy thông tin từ ListView1
                    string idDichVu = selectedItem.SubItems[0].Text;
                    string tenDichVu = selectedItem.SubItems[1].Text;
                    string Gia = selectedItem.SubItems[2].Text;
              
                    // Kiểm tra trùng lặp trước khi thêm
                    foreach (ListViewItem item in listView1.Items)
                    {
                        if (item.SubItems[0].Text == idDichVu)
                        {
                            MessageBox.Show("Dịch vụ này đã được thêm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Tạo một ListViewItem mới để thêm vào listView4
                    ListViewItem newItem = new ListViewItem(idDichVu);
                    newItem.SubItems.Add(tenDichVu);
                    newItem.SubItems.Add(Gia);
                    // Thêm phần tử vào ListView4
                    listView1.Items.Add(newItem);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem có phần tử nào được chọn trong listView1 không
                if (listView1.SelectedItems.Count > 0)
                {
                    // Lấy phần tử được chọn trong listView1
                    ListViewItem selectedItem = listView1.SelectedItems[0];

                    // Xóa phần tử đã chọn khỏi listView1
                    listView1.Items.Remove(selectedItem);
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một dịch vụ để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            UpdateDanhSachDichVu(IDHopDong);
            TaiDsDichVu2();
            MessageBox.Show("Đã cập nhật");
            
        }
        private void UpdateDanhSachDichVu(string idHopDong)
        {
            // Kết nối đến cơ sở dữ liệu
            using (SqlConnection conn = new SqlConnection(connetString))
            {
                try
                {
                    conn.Open();

                    // Bước 1: Xóa tất cả dịch vụ cũ của hợp đồng
                    string deleteQuery = @"DELETE FROM DichVuDK WHERE ID_HopDong = @ID_HopDong";

                    using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn))
                    {
                        deleteCmd.Parameters.AddWithValue("@ID_HopDong", idHopDong);
                        deleteCmd.ExecuteNonQuery();
                    }

                    // Bước 2: Thêm các dịch vụ mới vào hợp đồng từ ListView
                    foreach (ListViewItem item in listView1.Items)
                    {
                        string idDichVu = item.SubItems[0].Text;
                        string tenDichVu = item.SubItems[1].Text;

                        // Lấy đơn giá của dịch vụ từ cơ sở dữ liệu
                        string selectQuery = "SELECT DonGia FROM DichVu WHERE ID_DichVu = @ID_DichVu";
                        decimal donGia = 0;

                        using (SqlCommand selectCmd = new SqlCommand(selectQuery, conn))
                        {
                            selectCmd.Parameters.AddWithValue("@ID_DichVu", idDichVu);

                            // Lấy giá dịch vụ từ cơ sở dữ liệu
                            using (SqlDataReader reader = selectCmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    donGia = Convert.ToDecimal(reader["DonGia"]);
                                }
                            }
                        }

                        // Tính tổng tiền (SoLuong mặc định là 1)
                        decimal tongTien = donGia * 1;  // Giả sử số lượng mặc định là 1

                        // Bước 3: Thêm dịch vụ vào bảng DichVuDK với tổng tiền
                        string insertQuery = @"
                    INSERT INTO DichVuDK (ID_HopDong, ID_DichVu, KhaDung, SoLuong, TongTien)
                    VALUES (@ID_HopDong, @ID_DichVu, 1, 1, @TongTien)";

                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                        {
                            insertCmd.Parameters.AddWithValue("@ID_HopDong", idHopDong);
                            insertCmd.Parameters.AddWithValue("@ID_DichVu", idDichVu);
                            insertCmd.Parameters.AddWithValue("@TongTien", tongTien);  // Thêm Tổng Tiền vào

                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi cập nhật danh sách dịch vụ: " + ex.Message);
                }
            }
        }

        private void QuanLyDichVu_FormClosed(object sender, FormClosedEventArgs e)
        {
            ReloadDanhSachDichVu?.Invoke();
        }

        private void button28_Click(object sender, EventArgs e)
        {
            //QuanLyDichVu ql = new QuanLyDichVu();
            this.Close();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
