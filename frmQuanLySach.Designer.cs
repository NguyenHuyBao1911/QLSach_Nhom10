namespace QLSach
{
    partial class frmQuanLySach
    {
        private void InitializeComponent()
        {
            menuStrip1 = new System.Windows.Forms.MenuStrip();
            mnuThongKe = new System.Windows.Forms.ToolStripMenuItem();
            mnuThongKeNam = new System.Windows.Forms.ToolStripMenuItem();
            lblTitle = new System.Windows.Forms.Label();
            txtTimKiem = new System.Windows.Forms.TextBox();
            grpSach = new System.Windows.Forms.GroupBox();
            lblMa = new System.Windows.Forms.Label();
            txtMaSach = new System.Windows.Forms.TextBox();
            lblTen = new System.Windows.Forms.Label();
            txtTenSach = new System.Windows.Forms.TextBox();
            lblNam = new System.Windows.Forms.Label();
            txtNamXB = new System.Windows.Forms.TextBox();
            lblLoai = new System.Windows.Forms.Label();
            cboLoai = new System.Windows.Forms.ComboBox();
            btnThem = new System.Windows.Forms.Button();
            btnSua = new System.Windows.Forms.Button();
            btnXoa = new System.Windows.Forms.Button();
            dgvSach = new System.Windows.Forms.DataGridView();
            colMa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colNam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            menuStrip1.SuspendLayout();
            grpSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSach).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { mnuThongKe });
            menuStrip1.Location = new System.Drawing.Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new System.Drawing.Size(724, 28);
            menuStrip1.TabIndex = 7;
            // 
            // mnuThongKe
            // 
            mnuThongKe.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { mnuThongKeNam });
            mnuThongKe.Name = "mnuThongKe";
            mnuThongKe.Size = new System.Drawing.Size(84, 24);
            mnuThongKe.Text = "Thống kê";
            // 
            // mnuThongKeNam
            // 
            mnuThongKeNam.Name = "mnuThongKeNam";
            mnuThongKeNam.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.P;
            mnuThongKeNam.Size = new System.Drawing.Size(32, 19);
            mnuThongKeNam.Text = "Thống kê sách theo năm";
            mnuThongKeNam.Click += mnuThongKeNam_Click;
            // 
            // lblTitle
            // 
            lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F);
            lblTitle.ForeColor = System.Drawing.Color.Blue;
            lblTitle.Location = new System.Drawing.Point(0, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(724, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Quản Lý Thông Tin Sách";
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new System.Drawing.Point(558, 63);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new System.Drawing.Size(154, 27);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // grpSach
            // 
            grpSach.Controls.Add(lblMa);
            grpSach.Controls.Add(txtMaSach);
            grpSach.Controls.Add(lblTen);
            grpSach.Controls.Add(txtTenSach);
            grpSach.Controls.Add(lblNam);
            grpSach.Controls.Add(txtNamXB);
            grpSach.Controls.Add(lblLoai);
            grpSach.Controls.Add(cboLoai);
            grpSach.Location = new System.Drawing.Point(10, 63);
            grpSach.Name = "grpSach";
            grpSach.Size = new System.Drawing.Size(230, 247);
            grpSach.TabIndex = 2;
            grpSach.TabStop = false;
            grpSach.Text = "Thông tin sách";
            grpSach.Enter += grpSach_Enter;
            // 
            // lblMa
            // 
            lblMa.Location = new System.Drawing.Point(15, 40);
            lblMa.Name = "lblMa";
            lblMa.Size = new System.Drawing.Size(70, 20);
            lblMa.TabIndex = 0;
            lblMa.Text = "Mã sách:";
            // 
            // txtMaSach
            // 
            txtMaSach.Location = new System.Drawing.Point(88, 37);
            txtMaSach.Name = "txtMaSach";
            txtMaSach.Size = new System.Drawing.Size(134, 27);
            txtMaSach.TabIndex = 1;
            // 
            // lblTen
            // 
            lblTen.Location = new System.Drawing.Point(15, 75);
            lblTen.Name = "lblTen";
            lblTen.Size = new System.Drawing.Size(70, 20);
            lblTen.TabIndex = 2;
            lblTen.Text = "Tên Sách:";
            // 
            // txtTenSach
            // 
            txtTenSach.Location = new System.Drawing.Point(88, 72);
            txtTenSach.Name = "txtTenSach";
            txtTenSach.Size = new System.Drawing.Size(134, 27);
            txtTenSach.TabIndex = 3;
            // 
            // lblNam
            // 
            lblNam.Location = new System.Drawing.Point(15, 112);
            lblNam.Name = "lblNam";
            lblNam.Size = new System.Drawing.Size(70, 20);
            lblNam.TabIndex = 4;
            lblNam.Text = "Năm XB:";
            // 
            // txtNamXB
            // 
            txtNamXB.Location = new System.Drawing.Point(88, 109);
            txtNamXB.Name = "txtNamXB";
            txtNamXB.Size = new System.Drawing.Size(132, 27);
            txtNamXB.TabIndex = 5;
            // 
            // lblLoai
            // 
            lblLoai.Location = new System.Drawing.Point(15, 153);
            lblLoai.Name = "lblLoai";
            lblLoai.Size = new System.Drawing.Size(70, 20);
            lblLoai.TabIndex = 6;
            lblLoai.Text = "Thể loại:";
            // 
            // cboLoai
            // 
            cboLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboLoai.Location = new System.Drawing.Point(88, 150);
            cboLoai.Name = "cboLoai";
            cboLoai.Size = new System.Drawing.Size(134, 28);
            cboLoai.TabIndex = 7;
            // 
            // btnThem
            // 
            btnThem.BackColor = System.Drawing.Color.FromArgb(128, 255, 128);
            btnThem.Location = new System.Drawing.Point(12, 318);
            btnThem.Name = "btnThem";
            btnThem.Size = new System.Drawing.Size(68, 50);
            btnThem.TabIndex = 3;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = System.Drawing.Color.Silver;
            btnSua.Location = new System.Drawing.Point(87, 318);
            btnSua.Name = "btnSua";
            btnSua.Size = new System.Drawing.Size(68, 50);
            btnSua.TabIndex = 4;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = System.Drawing.Color.Red;
            btnXoa.Location = new System.Drawing.Point(162, 318);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new System.Drawing.Size(68, 50);
            btnXoa.TabIndex = 5;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // dgvSach
            // 
            dgvSach.AllowUserToAddRows = false;
            dgvSach.AllowUserToDeleteRows = false;
            dgvSach.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvSach.ColumnHeadersHeight = 29;
            dgvSach.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colMa, colTen, colNam, colLoai });
            dgvSach.Location = new System.Drawing.Point(246, 106);
            dgvSach.MultiSelect = false;
            dgvSach.Name = "dgvSach";
            dgvSach.ReadOnly = true;
            dgvSach.RowHeadersWidth = 51;
            dgvSach.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvSach.Size = new System.Drawing.Size(466, 262);
            dgvSach.TabIndex = 6;
            dgvSach.CellClick += dgvSach_CellClick;
            // 
            // colMa
            // 
            colMa.DataPropertyName = "MaSach";
            colMa.FillWeight = 70F;
            colMa.HeaderText = "Mã Sách";
            colMa.MinimumWidth = 6;
            colMa.Name = "colMa";
            colMa.ReadOnly = true;
            // 
            // colTen
            // 
            colTen.DataPropertyName = "TenSach";
            colTen.FillWeight = 160F;
            colTen.HeaderText = "Tên Sách";
            colTen.MinimumWidth = 6;
            colTen.Name = "colTen";
            colTen.ReadOnly = true;
            // 
            // colNam
            // 
            colNam.DataPropertyName = "NamXB";
            colNam.FillWeight = 55F;
            colNam.HeaderText = "Năm XB";
            colNam.MinimumWidth = 6;
            colNam.Name = "colNam";
            colNam.ReadOnly = true;
            // 
            // colLoai
            // 
            colLoai.DataPropertyName = "TenLoai";
            colLoai.FillWeight = 90F;
            colLoai.HeaderText = "Thể loại";
            colLoai.MinimumWidth = 6;
            colLoai.Name = "colLoai";
            colLoai.ReadOnly = true;
            // 
            // frmQuanLySach
            // 
            ClientSize = new System.Drawing.Size(724, 414);
            Controls.Add(lblTitle);
            Controls.Add(txtTimKiem);
            Controls.Add(grpSach);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(dgvSach);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frmQuanLySach";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Quản Lý Sách";
            Load += frmQuanLySach_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            grpSach.ResumeLayout(false);
            grpSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSach).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.GroupBox grpSach;
        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.TextBox txtMaSach;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTenSach;
        private System.Windows.Forms.Label lblNam;
        private System.Windows.Forms.TextBox txtNamXB;
        private System.Windows.Forms.Label lblLoai;
        private System.Windows.Forms.ComboBox cboLoai;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.DataGridView dgvSach;
        private System.Windows.Forms.ToolStripMenuItem mnuThongKe;
        private System.Windows.Forms.ToolStripMenuItem mnuThongKeNam;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNam;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoai;
    }
}
