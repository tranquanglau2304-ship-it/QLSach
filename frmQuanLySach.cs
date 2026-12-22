using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace QLSach
{
    public partial class frmQuanLySach : Form
    {
        public frmQuanLySach()
        {
            InitializeComponent();
            dgvSach.AutoGenerateColumns = false;
        }

        // 2.3 Load form
        private void frmQuanLySach_Load(object sender, EventArgs e)
        {
            try
            {
                cboLoai.DataSource = Db.Query("SELECT MaLoai, TenLoai FROM LoaiSach");
                cboLoai.DisplayMember = "TenLoai";
                cboLoai.ValueMember = "MaLoai";
                LoadSach();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message);
            }
        }

        // Hiển thị sách, có lọc theo ô tìm kiếm (2.7)
        private void LoadSach()
        {
            const string sql = @"
                SELECT s.MaSach, s.TenSach, s.NamXB, s.MaLoai, l.TenLoai
                FROM Sach s JOIN LoaiSach l ON s.MaLoai = l.MaLoai
                WHERE @k = N''
                   OR CHARINDEX(@k, s.MaSach) > 0
                   OR CHARINDEX(@k, s.TenSach) > 0
                   OR CHARINDEX(@k, CAST(s.NamXB AS NVARCHAR(10))) > 0";
            dgvSach.DataSource = Db.Query(sql, new SqlParameter("@k", txtTimKiem.Text.Trim()));
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e) => LoadSach();

        // 2.4 Chọn dòng
        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = (DataRowView)dgvSach.Rows[e.RowIndex].DataBoundItem;
            txtMaSach.Text = row["MaSach"].ToString().Trim();
            txtTenSach.Text = row["TenSach"].ToString();
            txtNamXB.Text = row["NamXB"].ToString();
            cboLoai.SelectedValue = row["MaLoai"];
        }

        private bool TonTai(string ma)
        {
            var t = Db.Query("SELECT 1 FROM Sach WHERE MaSach = @ma", new SqlParameter("@ma", ma));
            return t.Rows.Count > 0;
        }

        // 2.5 Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaSach.Text.Trim();
            if (ma.Length != 6 || !TonTai(ma))
            {
                MessageBox.Show("Sách cần xóa không tồn tại!");
                return;
            }
            if (MessageBox.Show("Bạn có muốn xóa không?", "Cảnh báo",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            Db.Execute("DELETE FROM Sach WHERE MaSach = @ma", new SqlParameter("@ma", ma));
            LoadSach();
            ResetInput();
        }

        // 2.6 Thêm / Sửa
        private void btnThem_Click(object sender, EventArgs e) => Luu(true);
        private void btnSua_Click(object sender, EventArgs e) => Luu(false);

        private void Luu(bool themMoi)
        {
            string ma = txtMaSach.Text.Trim();
            string ten = txtTenSach.Text.Trim();

            if (ma == "" || ten == "" || txtNamXB.Text.Trim() == "" || cboLoai.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin sách!");
                return;
            }
            if (ma.Length != 6)
            {
                MessageBox.Show("Mã sách phải có 6 kí tự!");
                return;
            }
            if (!int.TryParse(txtNamXB.Text.Trim(), out int nam) || nam <= 0)
            {
                MessageBox.Show("Năm xuất bản phải là số nguyên dương!");
                return;
            }

            bool tonTai = TonTai(ma);
            if (themMoi && tonTai)
            {
                MessageBox.Show("Mã sách đã tồn tại!");
                return;
            }
            if (!themMoi && !tonTai)
            {
                MessageBox.Show("Sách cần sửa không tồn tại!");
                return;
            }

            string sql = themMoi
                ? "INSERT INTO Sach(MaSach, TenSach, NamXB, MaLoai) VALUES(@ma, @ten, @nam, @loai)"
                : "UPDATE Sach SET TenSach = @ten, NamXB = @nam, MaLoai = @loai WHERE MaSach = @ma";

            try
            {
                Db.Execute(sql,
                    new SqlParameter("@ma", ma),
                    new SqlParameter("@ten", ten),
                    new SqlParameter("@nam", nam),
                    new SqlParameter("@loai", cboLoai.SelectedValue));
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
                return;
            }

            MessageBox.Show(themMoi ? "Thêm mới thành công!" : "Cập nhật thành công!");
            LoadSach();
            ResetInput();
        }

        private void ResetInput()
        {
            txtMaSach.Clear();
            txtTenSach.Clear();
            txtNamXB.Clear();
            if (cboLoai.Items.Count > 0) cboLoai.SelectedIndex = 0;
        }

        // 2.8 Thống kê (menu hoặc Ctrl+P)
        private void mnuThongKeNam_Click(object sender, EventArgs e)
        {
            using (var f = new frmThongKe()) f.ShowDialog(this);
        }
    }
}
