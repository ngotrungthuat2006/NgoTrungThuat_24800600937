namespace Buoi4
{
    partial class FormNhanVien
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblMSNV = new Label();
            lblTenNV = new Label();
            lblLuongCB = new Label();
            txtMSNV = new TextBox();
            txtTenNV = new TextBox();
            txtLuongCB = new TextBox();
            btnDongY = new Button();
            btnBoQua = new Button();
            SuspendLayout();
            // 
            // lblMSNV
            // 
            lblMSNV.AutoSize = true;
            lblMSNV.Location = new Point(15, 20);
            lblMSNV.Name = "lblMSNV";
            lblMSNV.Size = new Size(50, 20);
            lblMSNV.TabIndex = 0;
            lblMSNV.Text = "MSNV:";
            // 
            // lblTenNV
            // 
            lblTenNV.AutoSize = true;
            lblTenNV.Location = new Point(15, 55);
            lblTenNV.Name = "lblTenNV";
            lblTenNV.Size = new Size(110, 20);
            lblTenNV.TabIndex = 2;
            lblTenNV.Text = "Tên nhân viên:";
            // 
            // lblLuongCB
            // 
            lblLuongCB.AutoSize = true;
            lblLuongCB.Location = new Point(15, 90);
            lblLuongCB.Name = "lblLuongCB";
            lblLuongCB.Size = new Size(115, 20);
            lblLuongCB.TabIndex = 4;
            lblLuongCB.Text = "Lương căn bản:";
            // 
            // txtMSNV
            // 
            txtMSNV.Location = new Point(140, 17);
            txtMSNV.Name = "txtMSNV";
            txtMSNV.Size = new Size(130, 27);
            txtMSNV.TabIndex = 1;
            // 
            // txtTenNV
            // 
            txtTenNV.Location = new Point(140, 52);
            txtTenNV.Name = "txtTenNV";
            txtTenNV.Size = new Size(230, 27);
            txtTenNV.TabIndex = 3;
            // 
            // txtLuongCB
            // 
            txtLuongCB.Location = new Point(140, 87);
            txtLuongCB.Name = "txtLuongCB";
            txtLuongCB.Size = new Size(130, 27);
            txtLuongCB.TabIndex = 5;
            // 
            // btnDongY
            // 
            btnDongY.Location = new Point(60, 130);
            btnDongY.Name = "btnDongY";
            btnDongY.Size = new Size(100, 32);
            btnDongY.TabIndex = 6;
            btnDongY.Text = "Đồng ý";
            btnDongY.UseVisualStyleBackColor = true;
            btnDongY.Click += btnDongY_Click;
            // 
            // btnBoQua
            // 
            btnBoQua.Location = new Point(200, 130);
            btnBoQua.Name = "btnBoQua";
            btnBoQua.Size = new Size(100, 32);
            btnBoQua.TabIndex = 7;
            btnBoQua.Text = "Bỏ qua";
            btnBoQua.UseVisualStyleBackColor = true;
            btnBoQua.Click += btnBoQua_Click;
            // 
            // FormNhanVien
            // 
            AcceptButton = btnDongY;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnBoQua;
            ClientSize = new Size(390, 180);
            Controls.Add(btnBoQua);
            Controls.Add(btnDongY);
            Controls.Add(txtLuongCB);
            Controls.Add(txtTenNV);
            Controls.Add(txtMSNV);
            Controls.Add(lblLuongCB);
            Controls.Add(lblTenNV);
            Controls.Add(lblMSNV);
            Name = "FormNhanVien";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Nhân viên";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMSNV;
        private Label lblTenNV;
        private Label lblLuongCB;
        private TextBox txtMSNV;
        private TextBox txtTenNV;
        private TextBox txtLuongCB;
        private Button btnDongY;
        private Button btnBoQua;
    }
}
