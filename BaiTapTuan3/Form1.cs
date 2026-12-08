namespace BaiTapTuan3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            ListViewItem item = new ListViewItem(txtFirstName.Text);

            item.SubItems.Add(txtLastName.Text);
            item.SubItems.Add(txtPhone.Text);

            lvSinhVien.Items.Add(item);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (lvSinhVien.SelectedItems.Count > 0)
            {
                ListViewItem item = lvSinhVien.SelectedItems[0];
                item.SubItems[0].Text = txtFirstName.Text;
                item.SubItems[1].Text = txtLastName.Text;
                item.SubItems[2].Text = txtPhone.Text;
            }
            else
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa!");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lvSinhVien.SelectedItems.Count > 0)
            {
                lvSinhVien.Items.Remove(lvSinhVien.SelectedItems[0]);
                txtFirstName.Clear();
                txtLastName.Clear();
                txtPhone.Clear();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa!");
            }
        }

        private void lvSinhVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvSinhVien.SelectedItems.Count > 0)
            {
                ListViewItem item = lvSinhVien.SelectedItems[0];
                txtFirstName.Text = item.SubItems[0].Text;
                txtLastName.Text = item.SubItems[1].Text;
                txtPhone.Text = item.SubItems[2].Text;
            }
        }

        private void txtLastName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
