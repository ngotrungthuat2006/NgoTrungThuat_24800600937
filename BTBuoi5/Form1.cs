using System.Globalization;

namespace BTBuoi5
{
    public partial class Form1 : Form
    {
        private int selectedId = -1;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated(); // Đảm bảo CSDL đã sẵn sàng
            LoadData();
        }

        // READ - Tải toàn bộ danh sách sinh viên lên DataGridView
        private void LoadData()
        {
            using var db = new AppDbContext();
            dgvSinhVien.DataSource = db.Students.ToList();
            selectedId = -1;
            txtHoTen.Clear();
            txtDiem.Clear();
        }

        // Khi click vào 1 dòng trên DataGridView -> đổ dữ liệu lên ô nhập để tiện Sửa / Xóa
        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvSinhVien.Rows[e.RowIndex].DataBoundItem is Student sv)
            {
                selectedId = sv.Id;
                txtHoTen.Text = sv.FullName;
                txtDiem.Text = sv.Score.ToString();
            }
        }

        private bool TryReadInputs(out string hoTen, out double diem)
        {
            hoTen = txtHoTen.Text.Trim();
            diem = 0;

            if (string.IsNullOrEmpty(hoTen))
            {
                MessageBox.Show("Vui lòng nhập họ tên sinh viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return false;
            }

            string diemText = txtDiem.Text.Trim().Replace(',', '.');
            if (!double.TryParse(diemText, NumberStyles.Any, CultureInfo.InvariantCulture, out diem) || diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm phải là số hợp lệ từ 0 đến 10!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiem.Focus();
                return false;
            }

            return true;
        }

        // CREATE - Thêm sinh viên mới
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!TryReadInputs(out string hoTen, out double diem)) return;

            using var db = new AppDbContext();
            var sv = new Student
            {
                FullName = hoTen,
                Score = diem
            };
            db.Students.Add(sv);
            db.SaveChanges();

            LoadData();
            MessageBox.Show("Đã thêm sinh viên thành công!", "Thông báo");
        }

        // UPDATE - Sửa thông tin sinh viên đang chọn
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (selectedId == -1 && dgvSinhVien.CurrentRow?.DataBoundItem is Student current)
            {
                selectedId = current.Id;
            }

            if (selectedId == -1)
            {
                MessageBox.Show("Vui lòng chọn một sinh viên trên bảng để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryReadInputs(out string hoTen, out double diem)) return;

            using var db = new AppDbContext();
            var sv = db.Students.Find(selectedId);
            if (sv != null)
            {
                sv.FullName = hoTen;
                sv.Score = diem;
                db.SaveChanges();
                LoadData();
                MessageBox.Show("Đã cập nhật sinh viên thành công!", "Thông báo");
            }
        }

        // DELETE - Xóa sinh viên đang chọn
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (selectedId == -1 && dgvSinhVien.CurrentRow?.DataBoundItem is Student current)
            {
                selectedId = current.Id;
            }

            if (selectedId == -1)
            {
                MessageBox.Show("Vui lòng chọn một sinh viên trên bảng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc muốn xóa sinh viên này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            using var db = new AppDbContext();
            var sv = db.Students.Find(selectedId);
            if (sv != null)
            {
                db.Students.Remove(sv);
                db.SaveChanges();
                LoadData();
            }
        }

        // READ - Tải lại toàn bộ danh sách
        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        // LINQ FILTER - Lọc danh sách sinh viên đạt (Điểm >= 5.0)
        private void btnLocSVDat_Click(object sender, EventArgs e)
        {
            using var db = new AppDbContext();
            var svDat = db.Students
                          .Where(s => s.Score >= 5.0)
                          .OrderByDescending(s => s.Score)
                          .ToList();
            dgvSinhVien.DataSource = svDat;
        }
    }
}
