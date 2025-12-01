namespace Lab02_02
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblQuanLy = new System.Windows.Forms.Label();
            this.lblThongtin = new System.Windows.Forms.Label();
            this.lblMasv = new System.Windows.Forms.Label();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.lblGioiTinh = new System.Windows.Forms.Label();
            this.lblDiemTB = new System.Windows.Forms.Label();
            this.lblChuyenNganh = new System.Windows.Forms.Label();
            this.txtMaSV = new System.Windows.Forms.TextBox();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.optNam = new System.Windows.Forms.RadioButton();
            this.optNu = new System.Windows.Forms.RadioButton();
            this.txtDiemTB = new System.Windows.Forms.TextBox();
            this.cmbChuyenNganh = new System.Windows.Forms.ComboBox();
            this.btnXoa = new System.Windows.Forms.Button();
            this.dgvSinhVien = new System.Windows.Forms.DataGridView();
            this.ColMSSV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGioiTinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiemTB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKhoa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnThemSua = new System.Windows.Forms.Button();
            this.lblTongSVnam = new System.Windows.Forms.Label();
            this.txtTongSVNam = new System.Windows.Forms.TextBox();
            this.lblTongSVNu = new System.Windows.Forms.Label();
            this.txtTongSVNu = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVien)).BeginInit();
            this.SuspendLayout();
            // 
            // lblQuanLy
            // 
            this.lblQuanLy.AutoSize = true;
            this.lblQuanLy.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuanLy.Location = new System.Drawing.Point(230, 9);
            this.lblQuanLy.Name = "lblQuanLy";
            this.lblQuanLy.Size = new System.Drawing.Size(394, 31);
            this.lblQuanLy.TabIndex = 0;
            this.lblQuanLy.Text = "Quản Lý Thông Tin Sinh Viên";
            this.lblQuanLy.Click += new System.EventHandler(this.lblQuanLy_Click);
            // 
            // lblThongtin
            // 
            this.lblThongtin.AutoSize = true;
            this.lblThongtin.Location = new System.Drawing.Point(33, 92);
            this.lblThongtin.Name = "lblThongtin";
            this.lblThongtin.Size = new System.Drawing.Size(104, 13);
            this.lblThongtin.TabIndex = 1;
            this.lblThongtin.Text = "Thông Tin Sinh Viên";
            // 
            // lblMasv
            // 
            this.lblMasv.AutoSize = true;
            this.lblMasv.Location = new System.Drawing.Point(36, 137);
            this.lblMasv.Name = "lblMasv";
            this.lblMasv.Size = new System.Drawing.Size(70, 13);
            this.lblMasv.TabIndex = 2;
            this.lblMasv.Text = "Mã Sinh Viên";
            // 
            // lblHoTen
            // 
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Location = new System.Drawing.Point(36, 191);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(59, 13);
            this.lblHoTen.TabIndex = 3;
            this.lblHoTen.Text = "Họ Và Tên";
            // 
            // lblGioiTinh
            // 
            this.lblGioiTinh.AutoSize = true;
            this.lblGioiTinh.Location = new System.Drawing.Point(36, 232);
            this.lblGioiTinh.Name = "lblGioiTinh";
            this.lblGioiTinh.Size = new System.Drawing.Size(54, 13);
            this.lblGioiTinh.TabIndex = 4;
            this.lblGioiTinh.Text = "Giới Tính ";
            // 
            // lblDiemTB
            // 
            this.lblDiemTB.AutoSize = true;
            this.lblDiemTB.Location = new System.Drawing.Point(33, 297);
            this.lblDiemTB.Name = "lblDiemTB";
            this.lblDiemTB.Size = new System.Drawing.Size(51, 13);
            this.lblDiemTB.TabIndex = 5;
            this.lblDiemTB.Text = "Điểm TB ";
            this.lblDiemTB.Click += new System.EventHandler(this.label3_Click);
            // 
            // lblChuyenNganh
            // 
            this.lblChuyenNganh.AutoSize = true;
            this.lblChuyenNganh.Location = new System.Drawing.Point(28, 348);
            this.lblChuyenNganh.Name = "lblChuyenNganh";
            this.lblChuyenNganh.Size = new System.Drawing.Size(78, 13);
            this.lblChuyenNganh.TabIndex = 6;
            this.lblChuyenNganh.Text = "Chuyên Ngành";
            // 
            // txtMaSV
            // 
            this.txtMaSV.Location = new System.Drawing.Point(118, 130);
            this.txtMaSV.Name = "txtMaSV";
            this.txtMaSV.Size = new System.Drawing.Size(180, 20);
            this.txtMaSV.TabIndex = 7;
            this.txtMaSV.TextChanged += new System.EventHandler(this.txtMaSV_TextChanged);
            // 
            // txtHoTen
            // 
            this.txtHoTen.Location = new System.Drawing.Point(118, 188);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(231, 20);
            this.txtHoTen.TabIndex = 8;
            this.txtHoTen.TextChanged += new System.EventHandler(this.txtHoTen_TextChanged);
            // 
            // optNam
            // 
            this.optNam.AutoSize = true;
            this.optNam.Location = new System.Drawing.Point(180, 232);
            this.optNam.Name = "optNam";
            this.optNam.Size = new System.Drawing.Size(47, 17);
            this.optNam.TabIndex = 9;
            this.optNam.TabStop = true;
            this.optNam.Text = "Nam";
            this.optNam.UseVisualStyleBackColor = true;
            // 
            // optNu
            // 
            this.optNu.AutoSize = true;
            this.optNu.Location = new System.Drawing.Point(310, 232);
            this.optNu.Name = "optNu";
            this.optNu.Size = new System.Drawing.Size(39, 17);
            this.optNu.TabIndex = 10;
            this.optNu.TabStop = true;
            this.optNu.Text = "Nữ";
            this.optNu.UseVisualStyleBackColor = true;
            this.optNu.CheckedChanged += new System.EventHandler(this.optNu_CheckedChanged);
            // 
            // txtDiemTB
            // 
            this.txtDiemTB.Location = new System.Drawing.Point(118, 297);
            this.txtDiemTB.Name = "txtDiemTB";
            this.txtDiemTB.Size = new System.Drawing.Size(130, 20);
            this.txtDiemTB.TabIndex = 11;
            // 
            // cmbChuyenNganh
            // 
            this.cmbChuyenNganh.FormattingEnabled = true;
            this.cmbChuyenNganh.Items.AddRange(new object[] {
            "QTKD",
            "CNTT",
            "NNA"});
            this.cmbChuyenNganh.Location = new System.Drawing.Point(118, 348);
            this.cmbChuyenNganh.Name = "cmbChuyenNganh";
            this.cmbChuyenNganh.Size = new System.Drawing.Size(181, 21);
            this.cmbChuyenNganh.TabIndex = 12;
            this.cmbChuyenNganh.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(224, 403);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(75, 23);
            this.btnXoa.TabIndex = 13;
            this.btnXoa.Text = "Xoá";
            this.btnXoa.UseVisualStyleBackColor = true;
            // 
            // dgvSinhVien
            // 
            this.dgvSinhVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSinhVien.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColMSSV,
            this.colHoTen,
            this.colGioiTinh,
            this.colDiemTB,
            this.colKhoa});
            this.dgvSinhVien.Location = new System.Drawing.Point(393, 70);
            this.dgvSinhVien.Name = "dgvSinhVien";
            this.dgvSinhVien.Size = new System.Drawing.Size(555, 311);
            this.dgvSinhVien.TabIndex = 14;
            this.dgvSinhVien.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // ColMSSV
            // 
            this.ColMSSV.HeaderText = "MSSV";
            this.ColMSSV.Name = "ColMSSV";
            // 
            // colHoTen
            // 
            this.colHoTen.HeaderText = "Họ Tên";
            this.colHoTen.Name = "colHoTen";
            // 
            // colGioiTinh
            // 
            this.colGioiTinh.HeaderText = "Giới Tính ";
            this.colGioiTinh.Name = "colGioiTinh";
            // 
            // colDiemTB
            // 
            this.colDiemTB.HeaderText = "ĐTB";
            this.colDiemTB.Name = "colDiemTB";
            // 
            // colKhoa
            // 
            this.colKhoa.HeaderText = "Khoa";
            this.colKhoa.Name = "colKhoa";
            // 
            // btnThemSua
            // 
            this.btnThemSua.Location = new System.Drawing.Point(105, 403);
            this.btnThemSua.Name = "btnThemSua";
            this.btnThemSua.Size = new System.Drawing.Size(75, 23);
            this.btnThemSua.TabIndex = 15;
            this.btnThemSua.Text = "Thêm/Sửa";
            this.btnThemSua.UseVisualStyleBackColor = true;
            // 
            // lblTongSVnam
            // 
            this.lblTongSVnam.AutoSize = true;
            this.lblTongSVnam.Location = new System.Drawing.Point(550, 428);
            this.lblTongSVnam.Name = "lblTongSVnam";
            this.lblTongSVnam.Size = new System.Drawing.Size(74, 13);
            this.lblTongSVnam.TabIndex = 16;
            this.lblTongSVnam.Text = "Tổng SV Nam";
            // 
            // txtTongSVNam
            // 
            this.txtTongSVNam.Location = new System.Drawing.Point(640, 425);
            this.txtTongSVNam.Name = "txtTongSVNam";
            this.txtTongSVNam.Size = new System.Drawing.Size(95, 20);
            this.txtTongSVNam.TabIndex = 17;
            this.txtTongSVNam.TextChanged += new System.EventHandler(this.txtTongSVNam_TextChanged);
            // 
            // lblTongSVNu
            // 
            this.lblTongSVNu.AutoSize = true;
            this.lblTongSVNu.Location = new System.Drawing.Point(760, 428);
            this.lblTongSVNu.Name = "lblTongSVNu";
            this.lblTongSVNu.Size = new System.Drawing.Size(66, 13);
            this.lblTongSVNu.TabIndex = 18;
            this.lblTongSVNu.Text = "Tổng SV Nữ";
            // 
            // txtTongSVNu
            // 
            this.txtTongSVNu.Location = new System.Drawing.Point(841, 425);
            this.txtTongSVNu.Name = "txtTongSVNu";
            this.txtTongSVNu.Size = new System.Drawing.Size(95, 20);
            this.txtTongSVNu.TabIndex = 19;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(948, 450);
            this.Controls.Add(this.txtTongSVNu);
            this.Controls.Add(this.lblTongSVNu);
            this.Controls.Add(this.txtTongSVNam);
            this.Controls.Add(this.lblTongSVnam);
            this.Controls.Add(this.btnThemSua);
            this.Controls.Add(this.dgvSinhVien);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.cmbChuyenNganh);
            this.Controls.Add(this.txtDiemTB);
            this.Controls.Add(this.optNu);
            this.Controls.Add(this.optNam);
            this.Controls.Add(this.txtHoTen);
            this.Controls.Add(this.txtMaSV);
            this.Controls.Add(this.lblChuyenNganh);
            this.Controls.Add(this.lblDiemTB);
            this.Controls.Add(this.lblGioiTinh);
            this.Controls.Add(this.lblHoTen);
            this.Controls.Add(this.lblMasv);
            this.Controls.Add(this.lblThongtin);
            this.Controls.Add(this.lblQuanLy);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinhVien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblQuanLy;
        private System.Windows.Forms.Label lblThongtin;
        private System.Windows.Forms.Label lblMasv;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.Label lblDiemTB;
        private System.Windows.Forms.Label lblChuyenNganh;
        private System.Windows.Forms.TextBox txtMaSV;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.RadioButton optNam;
        private System.Windows.Forms.RadioButton optNu;
        private System.Windows.Forms.TextBox txtDiemTB;
        private System.Windows.Forms.ComboBox cmbChuyenNganh;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.DataGridView dgvSinhVien;
        private System.Windows.Forms.Button btnThemSua;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColMSSV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGioiTinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiemTB;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKhoa;
        private System.Windows.Forms.Label lblTongSVnam;
        private System.Windows.Forms.TextBox txtTongSVNam;
        private System.Windows.Forms.Label lblTongSVNu;
        private System.Windows.Forms.TextBox txtTongSVNu;
    }
}

