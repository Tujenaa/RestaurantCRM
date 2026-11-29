namespace RestaurantCRM.AdminApp.Forms.HoaDon {
    partial class HoaDonDialog {
        private System.ComponentModel.IContainer components = null;

        // Các control nghiệp vụ (bố cục và cách vẽ được dựng trong BuildLayout() ở HoaDonDialog.cs)
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.DataGridView dgvLichSu;
        private System.Windows.Forms.ComboBox cboCapNhatTrangThai;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.Button btnDong;

        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent() {
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();
            this.dgvLichSu = new System.Windows.Forms.DataGridView();
            this.cboCapNhatTrangThai = new System.Windows.Forms.ComboBox();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvChiTiet
            // 
            this.dgvChiTiet.Name = "dgvChiTiet";
            this.dgvChiTiet.TabIndex = 0;
            // 
            // dgvLichSu
            // 
            this.dgvLichSu.Name = "dgvLichSu";
            this.dgvLichSu.TabIndex = 1;
            // 
            // cboCapNhatTrangThai
            // 
            this.cboCapNhatTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCapNhatTrangThai.Name = "cboCapNhatTrangThai";
            this.cboCapNhatTrangThai.TabIndex = 2;
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.TabIndex = 3;
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.TabIndex = 5;
            this.btnCapNhat.Text = "Lưu cập nhật";
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // btnDong
            // 
            this.btnDong.Name = "btnDong";
            this.btnDong.TabIndex = 4;
            this.btnDong.Text = "Đóng";
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // HoaDonDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 660);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Name = "HoaDonDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Chi tiết đơn hàng và lịch sử trạng thái";
            this.Load += new System.EventHandler(this.HoaDonDialog_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
