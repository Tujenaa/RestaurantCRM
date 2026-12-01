namespace RestaurantCRM.AdminApp.Forms.MonAn {
    partial class MonAnDialog {
        private System.ComponentModel.IContainer components = null;

        // Dải Header phía trên
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblFormSub;

        // Cột trái: Thông tin cơ bản
        private System.Windows.Forms.TextBox txtTenMon;
        private System.Windows.Forms.ComboBox cboLoaiMon;
        private System.Windows.Forms.Button btnThemLoaiMon;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.NumericUpDown numGia;
        private System.Windows.Forms.CheckBox chkTrangThai;
        private System.Windows.Forms.TextBox txtMoTa;
        private System.Windows.Forms.TextBox txtHinhAnhUrl;
        private System.Windows.Forms.PictureBox picHinhAnh;

        // Cột phải: Định lượng công thức (BOM)
        private System.Windows.Forms.ComboBox cboNguyenLieu;
        private System.Windows.Forms.NumericUpDown numSoLuongCan;
        private System.Windows.Forms.Label lblDvtInfo;
        private System.Windows.Forms.Button btnThemNL;
        private System.Windows.Forms.DataGridView dgvDinhLuong;

        // Nút bấm chính
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;

        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.lblFormSub = new System.Windows.Forms.Label();

            this.txtTenMon = new System.Windows.Forms.TextBox();
            this.cboLoaiMon = new System.Windows.Forms.ComboBox();
            this.btnThemLoaiMon = new System.Windows.Forms.Button();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.numGia = new System.Windows.Forms.NumericUpDown();
            this.chkTrangThai = new System.Windows.Forms.CheckBox();
            this.txtMoTa = new System.Windows.Forms.TextBox();
            this.txtHinhAnhUrl = new System.Windows.Forms.TextBox();
            this.picHinhAnh = new System.Windows.Forms.PictureBox();

            this.cboNguyenLieu = new System.Windows.Forms.ComboBox();
            this.numSoLuongCan = new System.Windows.Forms.NumericUpDown();
            this.lblDvtInfo = new System.Windows.Forms.Label();
            this.btnThemNL = new System.Windows.Forms.Button();
            this.dgvDinhLuong = new System.Windows.Forms.DataGridView();

            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.numGia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picHinhAnh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuongCan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDinhLuong)).BeginInit();
            this.SuspendLayout();

            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Text = "Thiết lập món ăn mới & công thức định lượng";

            // 
            // lblFormSub
            // 
            this.lblFormSub.AutoSize = true;
            this.lblFormSub.Name = "lblFormSub";
            this.lblFormSub.Text = "Khai báo thông tin món ăn, giá bán và định mức nguyên vật liệu trừ kho mỗi khi bán.";

            // 
            // txtTenMon
            // 
            this.txtTenMon.Name = "txtTenMon";
            this.txtTenMon.TabIndex = 1;

            // 
            // cboLoaiMon
            // 
            this.cboLoaiMon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiMon.FormattingEnabled = true;
            this.cboLoaiMon.Name = "cboLoaiMon";
            this.cboLoaiMon.TabIndex = 2;

            // 
            // btnThemLoaiMon
            // 
            this.btnThemLoaiMon.Name = "btnThemLoaiMon";
            this.btnThemLoaiMon.TabIndex = 3;
            this.btnThemLoaiMon.Text = "Thêm loại";
            this.toolTip.SetToolTip(this.btnThemLoaiMon, "Thêm loại món mới hoặc quản lý danh mục loại món");
            this.btnThemLoaiMon.Click += new System.EventHandler(this.btnThemLoaiMon_Click);

            // 
            // numGia
            // 
            this.numGia.DecimalPlaces = 0;
            this.numGia.Increment = new decimal(new int[] { 5000, 0, 0, 0 });
            this.numGia.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            this.numGia.Name = "numGia";
            this.numGia.TabIndex = 4;
            this.numGia.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numGia.ThousandsSeparator = true;

            // 
            // chkTrangThai
            // 
            this.chkTrangThai.Checked = true;
            this.chkTrangThai.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkTrangThai.Name = "chkTrangThai";
            this.chkTrangThai.TabIndex = 5;
            this.chkTrangThai.Text = "Đang kinh doanh trên menu";

            // 
            // txtMoTa
            // 
            this.txtMoTa.Multiline = true;
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtMoTa.TabIndex = 6;

            // 
            // txtHinhAnhUrl
            // 
            this.txtHinhAnhUrl.Name = "txtHinhAnhUrl";
            this.txtHinhAnhUrl.TabIndex = 7;
            this.txtHinhAnhUrl.TextChanged += new System.EventHandler(this.txtHinhAnhUrl_TextChanged);

            // 
            // picHinhAnh
            // 
            this.picHinhAnh.Name = "picHinhAnh";
            this.picHinhAnh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picHinhAnh.TabStop = false;

            // 
            // cboNguyenLieu
            // 
            this.cboNguyenLieu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNguyenLieu.FormattingEnabled = true;
            this.cboNguyenLieu.Name = "cboNguyenLieu";
            this.cboNguyenLieu.TabIndex = 8;

            // 
            // numSoLuongCan
            // 
            this.numSoLuongCan.DecimalPlaces = 2;
            this.numSoLuongCan.Increment = new decimal(new int[] { 5, 0, 0, 131072 }); // 0.05
            this.numSoLuongCan.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            this.numSoLuongCan.Name = "numSoLuongCan";
            this.numSoLuongCan.TabIndex = 9;
            this.numSoLuongCan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numSoLuongCan.Value = new decimal(new int[] { 30, 0, 0, 131072 }); // 0.30

            // 
            // lblDvtInfo
            // 
            this.lblDvtInfo.Name = "lblDvtInfo";
            this.lblDvtInfo.Text = "kg";

            // 
            // btnThemNL
            // 
            this.btnThemNL.Name = "btnThemNL";
            this.btnThemNL.TabIndex = 10;
            this.btnThemNL.Text = "Thêm vào công thức";
            this.btnThemNL.Click += new System.EventHandler(this.btnThemNL_Click);

            // 
            // dgvDinhLuong
            // 
            this.dgvDinhLuong.AllowUserToAddRows = false;
            this.dgvDinhLuong.AllowUserToDeleteRows = false;
            this.dgvDinhLuong.Name = "dgvDinhLuong";
            this.dgvDinhLuong.RowHeadersVisible = false;
            this.dgvDinhLuong.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDinhLuong.TabIndex = 11;

            // 
            // btnHuy
            // 
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.TabIndex = 12;
            this.btnHuy.Text = "Đóng";
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);

            // 
            // btnLuu
            // 
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.TabIndex = 13;
            this.btnLuu.Text = "Lưu món ăn";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);

            // 
            // MonAnDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1080, 704);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Name = "MonAnDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm món ăn mới & thiết lập công thức định lượng (BOM)";
            this.Load += new System.EventHandler(this.MonAnDialog_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numGia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picHinhAnh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuongCan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDinhLuong)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
