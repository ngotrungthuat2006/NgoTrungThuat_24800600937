namespace Buoi4
{
    public partial class FormNhanVien : Form
    {
        // Nhân viên kết quả trả về cho form List View
        public NhanVien NhanVien { get; private set; } = new NhanVien();

        // Dùng khi Thêm
        public FormNhanVien()
        {
            InitializeComponent();
        }

        // Dùng khi Sửa: nhận nhân viên từ form List View
        public FormNhanVien(NhanVien nv)
        {
            InitializeComponent();
            txtMSNV.Text = nv.MSNV;
            txtTenNV.Text = nv.TenNV;
            txtLuongCB.Text = nv.LuongCB.ToString();
        }

        private void btnDongY_Click(object sender, EventArgs e)
        {
            string msnv = txtMSNV.Text.Trim();
            string tenNV = txtTenNV.Text.Trim();
            string luongCB = txtLuongCB.Text.Trim();

            if (msnv == "" || tenNV == "" || luongCB == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(luongCB, out decimal luong) || luong < 0)
            {
                MessageBox.Show("Lương căn bản phải là số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLuongCB.Focus();
                return;
            }

            NhanVien = new NhanVien(msnv, tenNV, luong);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
