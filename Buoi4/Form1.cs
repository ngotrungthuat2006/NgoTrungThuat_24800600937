using System.ComponentModel;

namespace Buoi4
{
    public partial class Form1 : Form
    {
        // Danh sách nhân viên, gắn với dataGridView1
        private BindingList<NhanVien> dsNhanVien = new BindingList<NhanVien>();

        public Form1()
        {
            InitializeComponent();
            dataGridView1.AutoGenerateColumns = false;

            dataGridView1.Columns[0].DataPropertyName = "MSNV";
            dataGridView1.Columns[1].DataPropertyName = "TenNV";
            dataGridView1.Columns[2].DataPropertyName = "LuongCB";

            dataGridView1.DataSource = dsNhanVien;
        }

        // Lấy nhân viên đang chọn trên lưới
        private NhanVien? NhanVienDangChon()
        {
            return dataGridView1.CurrentRow?.DataBoundItem as NhanVien;
        }

        // Kiểm tra mã nhân viên đã tồn tại chưa (bỏ qua nhân viên đang sửa)
        private bool TrungMa(string msnv, NhanVien? boQua)
        {
            foreach (NhanVien nv in dsNhanVien)
            {
                if (nv != boQua && string.Equals(nv.MSNV, msnv, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            FormNhanVien frm = new FormNhanVien();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                NhanVien nv = frm.NhanVien;
                if (TrungMa(nv.MSNV, null))
                {
                    MessageBox.Show("MSNV đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                dsNhanVien.Add(nv);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            NhanVien? nvCu = NhanVienDangChon();
            if (nvCu == null)
            {
                MessageBox.Show("Hãy chọn nhân viên cần sửa!", "Thông báo");
                return;
            }
            FormNhanVien frm = new FormNhanVien(nvCu);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                NhanVien nvMoi = frm.NhanVien;
                if (TrungMa(nvMoi.MSNV, nvCu))
                {
                    MessageBox.Show("MSNV đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int viTri = dsNhanVien.IndexOf(nvCu);
                dsNhanVien[viTri] = nvMoi;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            NhanVien? nv = NhanVienDangChon();
            if (nv == null)
            {
                MessageBox.Show("Hãy chọn nhân viên cần xóa!", "Thông báo");
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa nhân viên " + nv.TenNV + "?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dsNhanVien.Remove(nv);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
