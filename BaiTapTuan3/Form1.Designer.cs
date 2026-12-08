namespace BaiTapTuan3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lvSinhVien = new ListView();
            FirstName = new ColumnHeader();
            LastName = new ColumnHeader();
            Phone = new ColumnHeader();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtPhone = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            SuspendLayout();
            // 
            // lvSinhVien
            // 
            lvSinhVien.Columns.AddRange(new ColumnHeader[] { FirstName, LastName, Phone });
            lvSinhVien.FullRowSelect = true;
            lvSinhVien.GridLines = true;
            lvSinhVien.Location = new Point(38, 47);
            lvSinhVien.Margin = new Padding(3, 3, 3, 0);
            lvSinhVien.Name = "lvSinhVien";
            lvSinhVien.Size = new Size(357, 301);
            lvSinhVien.TabIndex = 0;
            lvSinhVien.UseCompatibleStateImageBehavior = false;
            lvSinhVien.View = View.Details;
            lvSinhVien.SelectedIndexChanged += lvSinhVien_SelectedIndexChanged;
            // 
            // FirstName
            // 
            FirstName.Text = "FirstName";
            FirstName.Width = 100;
            // 
            // LastName
            // 
            LastName.Text = "LastName";
            LastName.Width = 100;
            // 
            // Phone
            // 
            Phone.Text = "Phone";
            Phone.Width = 100;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(443, 47);
            txtFirstName.Margin = new Padding(3, 3, 3, 0);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(208, 27);
            txtFirstName.TabIndex = 1;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(443, 115);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(208, 27);
            txtLastName.TabIndex = 2;
            txtLastName.TextChanged += txtLastName_TextChanged;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(443, 178);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(208, 27);
            txtPhone.TabIndex = 3;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(443, 265);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 4;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(557, 265);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 5;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(678, 265);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 6;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(txtPhone);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(lvSinhVien);
            Name = "Form1";
            Text = "Đây là bài tập Tuần 3";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView lvSinhVien;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtPhone;
        private ColumnHeader FirstName;
        private ColumnHeader LastName;
        private ColumnHeader Phone;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
    }
}
