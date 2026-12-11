using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Lab02_02
{
    public partial class Form1 : Form
    {
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private List<SinhVien> danhSachSV = new List<SinhVien>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            KhoiTaoDuLieuMau();
            KhoiTaoComboBoxKhoa();
            KhoiTaoCotDataGridView();
            rdoNam.Checked = true;
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            SendMessage(txtTimKiem.Handle, EM_SETCUEBANNER, IntPtr.Zero, "Nhập Mã SV hoặc Họ tên...");
            CapNhatDataGridView();
        }

        private void KhoiTaoComboBoxKhoa()
        {
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.Items.Clear();
            cboKhoa.Items.Add("Công nghệ thông tin");
            cboKhoa.Items.Add("Quản trị kinh doanh");
            cboKhoa.Items.Add("Kỹ thuật Công trình");
            cboKhoa.Items.Add("Ngôn ngữ Anh");
            cboKhoa.Items.Add("Dược");
            cboKhoa.SelectedIndex = 0;
        }

        private void KhoiTaoDuLieuMau()
        {
            danhSachSV.Clear();
            danhSachSV.Add(new SinhVien
            {
                MaSV = "SV001",
                HoTen = "Nguyễn Văn An",
                NgaySinh = new DateTime(2003, 5, 12),
                GioiTinh = "Nam",
                Khoa = "Công nghệ thông tin",
                DiemTB = 8.2
            });
            danhSachSV.Add(new SinhVien
            {
                MaSV = "SV002",
                HoTen = "Trần Thị Bích",
                NgaySinh = new DateTime(2003, 8, 20),
                GioiTinh = "Nữ",
                Khoa = "Quản trị kinh doanh",
                DiemTB = 7.5
            });
            danhSachSV.Add(new SinhVien
            {
                MaSV = "SV003",
                HoTen = "Lê Văn Cường",
                NgaySinh = new DateTime(2004, 1, 15),
                GioiTinh = "Nam",
                Khoa = "Kỹ thuật Công trình",
                DiemTB = null
            });
        }

        private void KhoiTaoCotDataGridView()
        {
            dgvSinhVien.AutoGenerateColumns = false;
            dgvSinhVien.Columns.Clear();
            dgvSinhVien.RowHeadersVisible = false;
            dgvSinhVien.EnableHeadersVisualStyles = false;
            dgvSinhVien.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(13, 110, 253);
            dgvSinhVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSinhVien.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvSinhVien.ColumnHeadersHeight = 32;
            dgvSinhVien.RowTemplate.Height = 26;

            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMaSV",
                HeaderText = "Mã SV",
                DataPropertyName = "MaSV",
                FillWeight = 80
            });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colHoTen",
                HeaderText = "Họ và Tên",
                DataPropertyName = "HoTen",
                FillWeight = 150
            });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colNgaySinh",
                HeaderText = "Ngày sinh",
                DataPropertyName = "NgaySinh",
                FillWeight = 95,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
            });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colGioiTinh",
                HeaderText = "Giới tính",
                DataPropertyName = "GioiTinh",
                FillWeight = 75
            });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colKhoa",
                HeaderText = "Khoa",
                DataPropertyName = "Khoa",
                FillWeight = 145
            });
            dgvSinhVien.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDiemTB",
                HeaderText = "Điểm TB",
                DataPropertyName = "DiemTB",
                FillWeight = 80
            });
        }

        private void CapNhatDataGridView(List<SinhVien>? nguonDuLieu = null)
        {
            List<SinhVien> danhSachHienThi = nguonDuLieu ?? danhSachSV;
            dgvSinhVien.DataSource = null;
            dgvSinhVien.DataSource = danhSachHienThi;
            dgvSinhVien.ClearSelection();
            CapNhatThongKe();
        }

        private void CapNhatThongKe()
        {
            lblTongSo.Text = $"Tổng số sinh viên: {danhSachSV.Count}";
            if (danhSachSV.Count == 0)
            {
                lblThongKeKhoa.Text = "Thống kê theo khoa: Chưa có sinh viên";
                return;
            }

            var thongKe = danhSachSV
                .GroupBy(sv => sv.Khoa)
                .Select(nhom => $"{nhom.Key} ({nhom.Count()})");
            lblThongKeKhoa.Text = "Thống kê theo khoa: " + string.Join(" | ", thongKe);
        }

        private bool KiemTraDauVao(bool kiemTraTrungMa, out double? diemTB)
        {
            diemTB = null;
            string maSV = txtMaSV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();

            if (string.IsNullOrEmpty(maSV))
            {
                MessageBox.Show("Mã SV không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(hoTen))
            {
                MessageBox.Show("Họ tên không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return false;
            }

            if (kiemTraTrungMa && danhSachSV.Any(sv => sv.MaSV.Equals(maSV, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Mã SV đã tồn tại trong danh sách!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return false;
            }

            if (cboKhoa.SelectedIndex == -1 || cboKhoa.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn Khoa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboKhoa.Focus();
                return false;
            }

            string chuoiDiem = txtDiemTB.Text.Trim();
            if (!string.IsNullOrEmpty(chuoiDiem))
            {
                string chuoiChuan = chuoiDiem.Replace(',', '.');
                if (!double.TryParse(chuoiChuan, NumberStyles.Any, CultureInfo.InvariantCulture, out double diem) || diem < 0 || diem > 10)
                {
                    MessageBox.Show("Điểm TB phải là số hợp lệ trong khoảng từ 0 đến 10!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiemTB.Focus();
                    return false;
                }
                diemTB = Math.Round(diem, 2);
            }

            return true;
        }

        private void LamMoiOInput()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            txtMaSV.Enabled = true;
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            rdoNam.Checked = true;
            if (cboKhoa.Items.Count > 0)
            {
                cboKhoa.SelectedIndex = 0;
            }
            dgvSinhVien.ClearSelection();
            txtMaSV.Focus();
        }

        private void LocDanhSachTheoTuKhoa()
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                CapNhatDataGridView();
                return;
            }

            List<SinhVien> ketQua = danhSachSV
                .Where(sv =>
                    sv.MaSV.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                    sv.HoTen.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                    sv.Khoa.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase))
                .ToList();

            CapNhatDataGridView(ketQua);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDauVao(true, out double? diemTB))
            {
                return;
            }

            SinhVien sinhVienMoi = new SinhVien
            {
                MaSV = txtMaSV.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Value.Date,
                GioiTinh = rdoNam.Checked ? "Nam" : "Nữ",
                Khoa = cboKhoa.SelectedItem?.ToString() ?? "",
                DiemTB = diemTB
            };

            danhSachSV.Add(sinhVienMoi);
            LocDanhSachTheoTuKhoa();
            MessageBox.Show("Thêm sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LamMoiOInput();
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvSinhVien.Rows.Count)
            {
                return;
            }

            if (dgvSinhVien.Rows[e.RowIndex].DataBoundItem is SinhVien sv)
            {
                txtMaSV.Text = sv.MaSV;
                txtMaSV.Enabled = false;
                txtHoTen.Text = sv.HoTen;
                dtpNgaySinh.Value = sv.NgaySinh;

                if (sv.GioiTinh.Equals("Nữ", StringComparison.OrdinalIgnoreCase))
                {
                    rdoNu.Checked = true;
                }
                else
                {
                    rdoNam.Checked = true;
                }

                int viTriKhoa = cboKhoa.Items.IndexOf(sv.Khoa);
                if (viTriKhoa >= 0)
                {
                    cboKhoa.SelectedIndex = viTriKhoa;
                }

                txtDiemTB.Text = sv.DiemTB.HasValue ? sv.DiemTB.Value.ToString(CultureInfo.InvariantCulture) : "";
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaSV.Enabled || string.IsNullOrWhiteSpace(txtMaSV.Text))
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!KiemTraDauVao(false, out double? diemTB))
            {
                return;
            }

            string maSV = txtMaSV.Text.Trim();
            SinhVien? svCanSua = danhSachSV.FirstOrDefault(sv => sv.MaSV.Equals(maSV, StringComparison.OrdinalIgnoreCase));
            if (svCanSua == null)
            {
                MessageBox.Show("Không tìm thấy sinh viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            svCanSua.HoTen = txtHoTen.Text.Trim();
            svCanSua.NgaySinh = dtpNgaySinh.Value.Date;
            svCanSua.GioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
            svCanSua.Khoa = cboKhoa.SelectedItem?.ToString() ?? "";
            svCanSua.DiemTB = diemTB;

            LocDanhSachTheoTuKhoa();
            MessageBox.Show("Cập nhật thông tin sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LamMoiOInput();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            SinhVien? svCanXoa = null;
            if (dgvSinhVien.CurrentRow != null && dgvSinhVien.CurrentRow.DataBoundItem is SinhVien svDangChon)
            {
                svCanXoa = svDangChon;
            }
            else if (!txtMaSV.Enabled && !string.IsNullOrWhiteSpace(txtMaSV.Text))
            {
                string maSV = txtMaSV.Text.Trim();
                svCanXoa = danhSachSV.FirstOrDefault(sv => sv.MaSV.Equals(maSV, StringComparison.OrdinalIgnoreCase));
            }

            if (svCanXoa == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa trên bảng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult xacNhan = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sinh viên \"{svCanXoa.HoTen}\" (Mã SV: {svCanXoa.MaSV}) không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan == DialogResult.Yes)
            {
                danhSachSV.Remove(svCanXoa);
                LocDanhSachTheoTuKhoa();
                LamMoiOInput();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            LamMoiOInput();
            CapNhatDataGridView();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            LocDanhSachTheoTuKhoa();
        }

        private void dgvSinhVien_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            if (dgvSinhVien.Columns[e.ColumnIndex].Name == "colDiemTB" && e.Value == null)
            {
                e.Value = "Chưa có";
                e.FormattingApplied = true;
            }
        }
    }
}
