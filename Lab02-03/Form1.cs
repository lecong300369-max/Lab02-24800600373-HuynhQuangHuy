using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Lab02_03
{
    public partial class Form1 : Form
    {
        private const int GIA_VE = 80000;
        private const int GIOI_HAN_GHE = 8;

        private readonly Color MAU_TRONG = Color.White;
        private readonly Color MAU_DANG_CHON = Color.Gold;
        private readonly Color MAU_DA_BAN = Color.IndianRed;

        private readonly List<string> danhSachGheChon = new List<string>();
        private int chiSoPhimHienTai = 0;
        private bool dangKhoiTao = true;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dangKhoiTao = true;
            KhoiTaoComboBoxPhim();
            TaoSoDoGhe();
            CapNhatThongTin();
            dangKhoiTao = false;
        }

        private void KhoiTaoComboBoxPhim()
        {
            cboPhim.Items.Clear();
            cboPhim.Items.Add("Avatar: Dòng Chảy Của Cát");
            cboPhim.Items.Add("Người Nhện: Đa Vũ Trụ");
            cboPhim.Items.Add("Elio");
            cboPhim.Items.Add("Lật Mặt 8");
            cboPhim.SelectedIndex = 0;
            chiSoPhimHienTai = 0;
        }

        private void TaoSoDoGhe()
        {
            panelSoDoGhe.Controls.Clear();
            int kichThuocGhe = 46;
            int khoangCach = 6;

            for (int hang = 0; hang < 5; hang++)
            {
                for (int cot = 0; cot < 8; cot++)
                {
                    Button btnGhe = new Button();
                    btnGhe.Text = $"{(char)('A' + hang)}{cot + 1}";
                    btnGhe.Size = new Size(kichThuocGhe, kichThuocGhe - 8);
                    btnGhe.Location = new Point(
                        cot * (kichThuocGhe + khoangCach),
                        hang * (kichThuocGhe - 8 + khoangCach));
                    btnGhe.FlatStyle = FlatStyle.Flat;
                    btnGhe.FlatAppearance.BorderColor = Color.Gray;
                    btnGhe.FlatAppearance.BorderSize = 1;
                    btnGhe.BackColor = MAU_TRONG;
                    btnGhe.ForeColor = Color.Black;
                    btnGhe.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
                    btnGhe.Cursor = Cursors.Hand;
                    btnGhe.Tag = "Trong";
                    btnGhe.Click += btnGhe_Click;
                    panelSoDoGhe.Controls.Add(btnGhe);
                }
            }
        }

        private void btnGhe_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btnGhe)
            {
                return;
            }

            string trangThai = btnGhe.Tag?.ToString() ?? "Trong";

            if (trangThai == "DaBan")
            {
                return;
            }

            if (trangThai == "Trong")
            {
                if (danhSachGheChon.Count >= GIOI_HAN_GHE)
                {
                    MessageBox.Show(
                        $"Mỗi lượt đặt tối đa {GIOI_HAN_GHE} ghế!",
                        "Vượt giới hạn",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                btnGhe.BackColor = MAU_DANG_CHON;
                btnGhe.ForeColor = Color.Black;
                btnGhe.Tag = "DangChon";
                danhSachGheChon.Add(btnGhe.Text);
            }
            else if (trangThai == "DangChon")
            {
                btnGhe.BackColor = MAU_TRONG;
                btnGhe.ForeColor = Color.Black;
                btnGhe.Tag = "Trong";
                danhSachGheChon.Remove(btnGhe.Text);
            }

            CapNhatThongTin();
        }

        private void CapNhatThongTin()
        {
            if (danhSachGheChon.Count == 0)
            {
                lblGheDaChon.Text = "(chưa chọn ghế nào)";
                lblTongTien.Text = "0đ";
                return;
            }

            lblGheDaChon.Text = string.Join(", ", danhSachGheChon);
            long tongTien = (long)danhSachGheChon.Count * GIA_VE;
            lblTongTien.Text = $"{tongTien:#,##0}đ";
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (danhSachGheChon.Count == 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn ít nhất 1 ghế!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            long tongTien = (long)danhSachGheChon.Count * GIA_VE;
            string danhSachChuoi = string.Join(", ", danhSachGheChon);

            DialogResult xacNhan = MessageBox.Show(
                $"Xác nhận đặt {danhSachGheChon.Count} ghế: {danhSachChuoi}\nTổng tiền: {tongTien:#,##0}đ?",
                "Xác nhận đặt vé",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes)
            {
                return;
            }

            foreach (Control ctrl in panelSoDoGhe.Controls)
            {
                if (ctrl is Button btnGhe && btnGhe.Tag?.ToString() == "DangChon")
                {
                    btnGhe.BackColor = MAU_DA_BAN;
                    btnGhe.ForeColor = Color.White;
                    btnGhe.Tag = "DaBan";
                }
            }

            danhSachGheChon.Clear();
            CapNhatThongTin();

            MessageBox.Show(
                "Đặt vé thành công! Chúc bạn xem phim vui vẻ.",
                "Thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnHuyChon_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in panelSoDoGhe.Controls)
            {
                if (ctrl is Button btnGhe && btnGhe.Tag?.ToString() == "DangChon")
                {
                    btnGhe.BackColor = MAU_TRONG;
                    btnGhe.ForeColor = Color.Black;
                    btnGhe.Tag = "Trong";
                }
            }

            danhSachGheChon.Clear();
            CapNhatThongTin();
        }

        private void cboPhim_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangKhoiTao || cboPhim.SelectedIndex == chiSoPhimHienTai)
            {
                return;
            }

            if (danhSachGheChon.Count > 0)
            {
                DialogResult xacNhan = MessageBox.Show(
                    "Bạn đang chọn ghế cho phim hiện tại. Đổi phim sẽ hủy các ghế đang chọn, bạn có muốn tiếp tục không?",
                    "Xác nhận đổi phim",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (xacNhan != DialogResult.Yes)
                {
                    dangKhoiTao = true;
                    cboPhim.SelectedIndex = chiSoPhimHienTai;
                    dangKhoiTao = false;
                    return;
                }
            }

            foreach (Control ctrl in panelSoDoGhe.Controls)
            {
                if (ctrl is Button btnGhe)
                {
                    btnGhe.BackColor = MAU_TRONG;
                    btnGhe.ForeColor = Color.Black;
                    btnGhe.Tag = "Trong";
                }
            }

            danhSachGheChon.Clear();
            CapNhatThongTin();
            chiSoPhimHienTai = cboPhim.SelectedIndex;
        }
    }
}
