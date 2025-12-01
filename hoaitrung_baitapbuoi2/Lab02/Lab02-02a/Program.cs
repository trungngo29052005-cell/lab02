using System;
using System.Windows.Forms;

namespace lab02_02 // Đặt tên Namespace phù hợp với Project của bạn
{
    public partial class Form1 : Form // Thay Form1 bằng tên Form của bạn nếu khác
    {
        public Form1()
        {
            InitializeComponent();
        }

        // ====================================================================
        // PHƯƠNG THỨC HỖ TRỢ
        // ====================================================================

        // Phương thức tìm kiếm sinh viên theo MSSV, trả về chỉ số dòng
        private int TimDongSinhVien(string mssv)
        {
            // Bỏ qua hàng cuối cùng (hàng trống để nhập liệu)
            for (int i = 0; i < dgvSinhVien.Rows.Count - 1; i++)
            {
                // Kiểm tra Cells[0] (cột MSSV)
                if (dgvSinhVien.Rows[i].Cells[0].Value != null &&
                    dgvSinhVien.Rows[i].Cells[0].Value.ToString() == mssv)
                {
                    return i; // Trả về chỉ số dòng nếu tìm thấy
                }
            }
            return -1; // Trả về -1 nếu không tìm thấy
        }

        // Phương thức xóa dữ liệu nhập liệu và reset focus
        private void XoaDuLieuNhap()
        {
            txtMSSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            optNu.Checked = true; // Chọn mặc định Nữ
            cmbChuyenNganh.SelectedIndex = 0; // Chọn mặc định QTKD
            txtMSSV.Focus();
        }

        // Phương thức tính toán lại tổng số sinh viên Nam và Nữ (Yêu cầu 2.5)
        private void TinhThongKe()
        {
            int tongNam = 0;
            int tongNu = 0;

            foreach (DataGridViewRow row in dgvSinhVien.Rows)
            {
                if (row.IsNewRow) continue;

                // Giới tính ở cột thứ 3 (Index 2)
                if (row.Cells[2].Value != null)
                {
                    string gioiTinh = row.Cells[2].Value.ToString();

                    if (gioiTinh == "Nam")
                    {
                        tongNam++;
                    }
                    else if (gioiTinh == "Nữ")
                    {
                        tongNu++;
                    }
                }
            }

            // Hiển thị kết quả thống kê
            txtTongSVNam.Text = tongNam.ToString();
            txtTongSVNu.Text = tongNu.ToString();
        }

        // ====================================================================
        // SỰ KIỆN FORM LOAD (Yêu cầu 2.1)
        // ====================================================================

        private void Form1_Load(object sender, EventArgs e)
        {
            // Đảm bảo ComboBox đã được thiết lập items (QTKD, CNTT, NNA)
            cmbChuyenNganh.SelectedIndex = 0; // Chọn mặc định QTKD (Index 0)
            optNu.Checked = true; // Giới tính Nữ mặc định

            // Tổng SV Nam/Nữ là 0
            TinhThongKe();

            // Cấu hình DataGridView (Đảm bảo chỉ cho phép chọn hàng nguyên vẹn)
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.AllowUserToAddRows = true; // Cho phép thêm hàng mới
        }

        // ====================================================================
        // SỰ KIỆN THÊM / SỬA (Yêu cầu 2.2)
        // ====================================================================

        private void btnThemSua_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Kiểm tra các thông tin bắt buộc
                if (string.IsNullOrEmpty(txtMSSV.Text) ||
                    string.IsNullOrEmpty(txtHoTen.Text) ||
                    string.IsNullOrEmpty(txtDiemTB.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi Nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Kiểm tra Điểm TB có phải là số
                if (!float.TryParse(txtDiemTB.Text, out float diemTB))
                {
                    MessageBox.Show("Điểm Trung Bình phải là số hợp lệ!", "Lỗi Định dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Lấy thông tin
                string mssv = txtMSSV.Text;
                string hoTen = txtHoTen.Text;
                string gioiTinh = optNam.Checked ? "Nam" : "Nữ";
                string chuyenNganh = cmbChuyenNganh.Text;

                int chiSoDong = TimDongSinhVien(mssv);

                if (chiSoDong == -1)
                {
                    // THÊM MỚI: MSSV chưa có
                    dgvSinhVien.Rows.Add(mssv, hoTen, gioiTinh, diemTB, chuyenNganh);
                    MessageBox.Show("Thêm mới dữ liệu sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // CẬP NHẬT: MSSV đã có
                    dgvSinhVien.Rows[chiSoDong].Cells[1].Value = hoTen;
                    dgvSinhVien.Rows[chiSoDong].Cells[2].Value = gioiTinh;
                    dgvSinhVien.Rows[chiSoDong].Cells[3].Value = diemTB;
                    dgvSinhVien.Rows[chiSoDong].Cells[4].Value = chuyenNganh;

                    MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                TinhThongKe(); // Cập nhật thống kê (Yêu cầu 2.5)
                XoaDuLieuNhap();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====================================================================
        // SỰ KIỆN XÓA (Yêu cầu 2.3)
        // ====================================================================

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                string mssvCanXoa = txtMSSV.Text;
                int chiSoDong = TimDongSinhVien(mssvCanXoa);

                if (chiSoDong == -1)
                {
                    // Kiểm tra nếu không tìm thấy MSSV
                    throw new Exception("Không tìm thấy MSSV sinh viên cần xóa!");
                }
                else
                {
                    // Hỏi xác nhận trước khi xóa
                    DialogResult dr = MessageBox.Show("Bạn có muốn xóa sinh viên này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (dr == DialogResult.Yes)
                    {
                        dgvSinhVien.Rows.RemoveAt(chiSoDong);
                        MessageBox.Show("Xóa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                TinhThongKe(); // Cập nhật thống kê (Yêu cầu 2.5)
                XoaDuLieuNhap();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi Xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====================================================================
        // SỰ KIỆN CLICK DATA GRID VIEW (Yêu cầu 2.4)
        // ====================================================================

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra hàng được chọn có hợp lệ không
            if (e.RowIndex >= 0 && e.RowIndex < dgvSinhVien.Rows.Count - 1)
            {
                DataGridViewRow dongDuocChon = dgvSinhVien.Rows[e.RowIndex];

                // Hiển thị ngược thông tin lên các Controls
                txtMSSV.Text = dongDuocChon.Cells[0].Value.ToString();
                txtHoTen.Text = dongDuocChon.Cells[1].Value.ToString();
                // Giới tính ở Cells[2]
                txtDiemTB.Text = dongDuocChon.Cells[3].Value.ToString();
                // Chuyên ngành ở Cells[4]
                cmbChuyenNganh.Text = dongDuocChon.Cells[4].Value.ToString();

                string gioiTinh = dongDuocChon.Cells[2].Value.ToString();

                if (gioiTinh == "Nam")
                {
                    optNam.Checked = true;
                }
                else
                {
                    optNu.Checked = true;
                }
            }
        }
    }
}