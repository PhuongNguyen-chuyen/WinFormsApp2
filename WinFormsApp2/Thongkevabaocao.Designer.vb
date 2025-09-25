<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Thongkevabaocao
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    ' Controls
    Friend WithEvents grpDieuKien As System.Windows.Forms.GroupBox
    Friend WithEvents rdoNgay As System.Windows.Forms.RadioButton
    Friend WithEvents rdoThang As System.Windows.Forms.RadioButton
    Friend WithEvents rdoNam As System.Windows.Forms.RadioButton
    Friend WithEvents dtpNgay As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpThang As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpNam As System.Windows.Forms.DateTimePicker
    Friend WithEvents cboMucChiTieu As System.Windows.Forms.ComboBox
    Friend WithEvents lblMucChi As System.Windows.Forms.Label
    Friend WithEvents btnXemBaoCao As System.Windows.Forms.Button

    Friend WithEvents dgvBaocao As System.Windows.Forms.DataGridView
    Friend WithEvents colNgay As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colMuc As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colSoTien As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colGhiChu As System.Windows.Forms.DataGridViewTextBoxColumn

    Friend WithEvents grpTongHop As System.Windows.Forms.GroupBox
    Friend WithEvents lblTongChi As System.Windows.Forms.Label
    Friend WithEvents txtTongChi As System.Windows.Forms.TextBox
    Friend WithEvents lblTongKhoan As System.Windows.Forms.Label
    Friend WithEvents txtTongKhoan As System.Windows.Forms.TextBox
    Friend WithEvents lblNhieuNhat As System.Windows.Forms.Label
    Friend WithEvents txtNhieuNhat As System.Windows.Forms.TextBox
    Friend WithEvents lblItNhat As System.Windows.Forms.Label
    Friend WithEvents txtItNhat As System.Windows.Forms.TextBox

    Friend WithEvents btnXuatExcel As System.Windows.Forms.Button
    Friend WithEvents btnIn As System.Windows.Forms.Button
    Friend WithEvents btnDong As System.Windows.Forms.Button
    Friend WithEvents PrintDocument1 As System.Drawing.Printing.PrintDocument
    Friend WithEvents PrintDialog1 As System.Windows.Forms.PrintDialog

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        grpDieuKien = New GroupBox()
        rdoNgay = New RadioButton()
        rdoThang = New RadioButton()
        rdoNam = New RadioButton()
        dtpNgay = New DateTimePicker()
        dtpThang = New DateTimePicker()
        dtpNam = New DateTimePicker()
        cboMucChiTieu = New ComboBox()
        lblMucChi = New Label()
        btnXemBaoCao = New Button()
        dgvBaocao = New DataGridView()
        colNgay = New DataGridViewTextBoxColumn()
        colMuc = New DataGridViewTextBoxColumn()
        colSoTien = New DataGridViewTextBoxColumn()
        colGhiChu = New DataGridViewTextBoxColumn()
        grpTongHop = New GroupBox()
        lblTongChi = New Label()
        txtTongChi = New TextBox()
        lblTongKhoan = New Label()
        txtTongKhoan = New TextBox()
        lblNhieuNhat = New Label()
        txtNhieuNhat = New TextBox()
        lblItNhat = New Label()
        txtItNhat = New TextBox()
        btnXuatExcel = New Button()
        btnIn = New Button()
        btnDong = New Button()
        PrintDocument1 = New Printing.PrintDocument()
        PrintDialog1 = New PrintDialog()
        grpDieuKien.SuspendLayout()
        CType(dgvBaocao, ComponentModel.ISupportInitialize).BeginInit()
        grpTongHop.SuspendLayout()
        SuspendLayout()
        ' 
        ' grpDieuKien
        ' 
        grpDieuKien.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        grpDieuKien.Controls.Add(rdoNgay)
        grpDieuKien.Controls.Add(rdoThang)
        grpDieuKien.Controls.Add(rdoNam)
        grpDieuKien.Controls.Add(dtpNgay)
        grpDieuKien.Controls.Add(dtpThang)
        grpDieuKien.Controls.Add(dtpNam)
        grpDieuKien.Controls.Add(cboMucChiTieu)
        grpDieuKien.Controls.Add(lblMucChi)
        grpDieuKien.Controls.Add(btnXemBaoCao)
        grpDieuKien.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        grpDieuKien.Location = New Point(14, 16)
        grpDieuKien.Margin = New Padding(3, 4, 3, 4)
        grpDieuKien.Name = "grpDieuKien"
        grpDieuKien.Padding = New Padding(11, 13, 11, 13)
        grpDieuKien.Size = New Size(869, 123)
        grpDieuKien.TabIndex = 0
        grpDieuKien.TabStop = False
        grpDieuKien.Text = "Điều kiện báo cáo"
        ' 
        ' rdoNgay
        ' 
        rdoNgay.AutoSize = True
        rdoNgay.Font = New Font("Segoe UI", 9.0F)
        rdoNgay.Location = New Point(21, 44)
        rdoNgay.Margin = New Padding(3, 4, 3, 4)
        rdoNgay.Name = "rdoNgay"
        rdoNgay.Size = New Size(99, 24)
        rdoNgay.TabIndex = 0
        rdoNgay.TabStop = True
        rdoNgay.Text = "Theo ngày"
        rdoNgay.UseVisualStyleBackColor = True
        ' 
        ' rdoThang
        ' 
        rdoThang.AutoSize = True
        rdoThang.Font = New Font("Segoe UI", 9.0F)
        rdoThang.Location = New Point(126, 44)
        rdoThang.Margin = New Padding(3, 4, 3, 4)
        rdoThang.Name = "rdoThang"
        rdoThang.Size = New Size(105, 24)
        rdoThang.TabIndex = 1
        rdoThang.TabStop = True
        rdoThang.Text = "Theo tháng"
        rdoThang.UseVisualStyleBackColor = True
        ' 
        ' rdoNam
        ' 
        rdoNam.AutoSize = True
        rdoNam.Font = New Font("Segoe UI", 9.0F)
        rdoNam.Location = New Point(240, 44)
        rdoNam.Margin = New Padding(3, 4, 3, 4)
        rdoNam.Name = "rdoNam"
        rdoNam.Size = New Size(96, 24)
        rdoNam.TabIndex = 2
        rdoNam.TabStop = True
        rdoNam.Text = "Theo năm"
        rdoNam.UseVisualStyleBackColor = True
        ' 
        ' dtpNgay
        ' 
        dtpNgay.Font = New Font("Segoe UI", 9.0F)
        dtpNgay.Format = DateTimePickerFormat.Short
        dtpNgay.Location = New Point(21, 77)
        dtpNgay.Margin = New Padding(3, 4, 3, 4)
        dtpNgay.Name = "dtpNgay"
        dtpNgay.Size = New Size(125, 27)
        dtpNgay.TabIndex = 3
        ' 
        ' dtpThang
        ' 
        dtpThang.CustomFormat = "MM/yyyy"
        dtpThang.Font = New Font("Segoe UI", 9.0F)
        dtpThang.Format = DateTimePickerFormat.Custom
        dtpThang.Location = New Point(151, 77)
        dtpThang.Margin = New Padding(3, 4, 3, 4)
        dtpThang.Name = "dtpThang"
        dtpThang.ShowUpDown = True
        dtpThang.Size = New Size(114, 27)
        dtpThang.TabIndex = 4
        ' 
        ' dtpNam
        ' 
        dtpNam.CustomFormat = "yyyy"
        dtpNam.Font = New Font("Segoe UI", 9.0F)
        dtpNam.Format = DateTimePickerFormat.Custom
        dtpNam.Location = New Point(277, 77)
        dtpNam.Margin = New Padding(3, 4, 3, 4)
        dtpNam.Name = "dtpNam"
        dtpNam.ShowUpDown = True
        dtpNam.Size = New Size(79, 27)
        dtpNam.TabIndex = 5
        ' 
        ' cboMucChiTieu
        ' 
        cboMucChiTieu.DropDownStyle = ComboBoxStyle.DropDownList
        cboMucChiTieu.Font = New Font("Segoe UI", 9.0F)
        cboMucChiTieu.FormattingEnabled = True
        cboMucChiTieu.Location = New Point(498, 43)
        cboMucChiTieu.Margin = New Padding(3, 4, 3, 4)
        cboMucChiTieu.Name = "cboMucChiTieu"
        cboMucChiTieu.Size = New Size(205, 28)
        cboMucChiTieu.TabIndex = 6
        ' 
        ' lblMucChi
        ' 
        lblMucChi.AutoSize = True
        lblMucChi.Font = New Font("Segoe UI", 9.0F)
        lblMucChi.Location = New Point(400, 44)
        lblMucChi.Name = "lblMucChi"
        lblMucChi.Size = New Size(92, 20)
        lblMucChi.TabIndex = 7
        lblMucChi.Text = "Mục chi tiêu:"
        ' 
        ' btnXemBaoCao
        ' 
        btnXemBaoCao.Font = New Font("Segoe UI", 9.0F)
        btnXemBaoCao.Location = New Point(718, 36)
        btnXemBaoCao.Margin = New Padding(3, 4, 3, 4)
        btnXemBaoCao.Name = "btnXemBaoCao"
        btnXemBaoCao.Size = New Size(137, 40)
        btnXemBaoCao.TabIndex = 8
        btnXemBaoCao.Text = "Xem báo cáo"
        btnXemBaoCao.UseVisualStyleBackColor = True
        ' 
        ' dgvBaocao
        ' 
        dgvBaocao.AllowUserToAddRows = False
        dgvBaocao.AllowUserToDeleteRows = False
        dgvBaocao.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvBaocao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvBaocao.BackgroundColor = Color.White
        dgvBaocao.BorderStyle = BorderStyle.Fixed3D
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = SystemColors.Control
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9.0F)
        DataGridViewCellStyle1.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvBaocao.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvBaocao.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvBaocao.Columns.AddRange(New DataGridViewColumn() {colNgay, colMuc, colSoTien, colGhiChu})
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = SystemColors.Window
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9.0F)
        DataGridViewCellStyle2.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvBaocao.DefaultCellStyle = DataGridViewCellStyle2
        dgvBaocao.Location = New Point(14, 147)
        dgvBaocao.Margin = New Padding(3, 4, 3, 4)
        dgvBaocao.MultiSelect = False
        dgvBaocao.Name = "dgvBaocao"
        dgvBaocao.ReadOnly = True
        dgvBaocao.RowHeadersVisible = False
        dgvBaocao.RowHeadersWidth = 51
        dgvBaocao.RowTemplate.Height = 24
        dgvBaocao.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvBaocao.Size = New Size(869, 320)
        dgvBaocao.TabIndex = 1
        ' 
        ' colNgay
        ' 
        colNgay.HeaderText = "Ngày"
        colNgay.MinimumWidth = 6
        colNgay.Name = "colNgay"
        colNgay.ReadOnly = True
        ' 
        ' colMuc
        ' 
        colMuc.HeaderText = "Mục chi tiêu"
        colMuc.MinimumWidth = 6
        colMuc.Name = "colMuc"
        colMuc.ReadOnly = True
        ' 
        ' colSoTien
        ' 
        colSoTien.HeaderText = "Số tiền"
        colSoTien.MinimumWidth = 6
        colSoTien.Name = "colSoTien"
        colSoTien.ReadOnly = True
        ' 
        ' colGhiChu
        ' 
        colGhiChu.HeaderText = "Ghi chú"
        colGhiChu.MinimumWidth = 6
        colGhiChu.Name = "colGhiChu"
        colGhiChu.ReadOnly = True
        ' 
        ' grpTongHop
        ' 
        grpTongHop.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        grpTongHop.Controls.Add(lblTongChi)
        grpTongHop.Controls.Add(txtTongChi)
        grpTongHop.Controls.Add(lblTongKhoan)
        grpTongHop.Controls.Add(txtTongKhoan)
        grpTongHop.Controls.Add(lblNhieuNhat)
        grpTongHop.Controls.Add(txtNhieuNhat)
        grpTongHop.Controls.Add(lblItNhat)
        grpTongHop.Controls.Add(txtItNhat)
        grpTongHop.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        grpTongHop.Location = New Point(14, 483)
        grpTongHop.Margin = New Padding(3, 4, 3, 4)
        grpTongHop.Name = "grpTongHop"
        grpTongHop.Padding = New Padding(11, 13, 11, 13)
        grpTongHop.Size = New Size(869, 107)
        grpTongHop.TabIndex = 2
        grpTongHop.TabStop = False
        grpTongHop.Text = "Tổng hợp"
        ' 
        ' lblTongChi
        ' 
        lblTongChi.AutoSize = True
        lblTongChi.Font = New Font("Segoe UI", 9.0F)
        lblTongChi.Location = New Point(21, 48)
        lblTongChi.Name = "lblTongChi"
        lblTongChi.Size = New Size(69, 20)
        lblTongChi.TabIndex = 0
        lblTongChi.Text = "Tổng chi:"
        ' 
        ' txtTongChi
        ' 
        txtTongChi.Font = New Font("Segoe UI", 9.0F)
        txtTongChi.Location = New Point(98, 44)
        txtTongChi.Margin = New Padding(3, 4, 3, 4)
        txtTongChi.Name = "txtTongChi"
        txtTongChi.ReadOnly = True
        txtTongChi.Size = New Size(137, 27)
        txtTongChi.TabIndex = 1
        txtTongChi.TextAlign = HorizontalAlignment.Right
        ' 
        ' lblTongKhoan
        ' 
        lblTongKhoan.AutoSize = True
        lblTongKhoan.Font = New Font("Segoe UI", 9.0F)
        lblTongKhoan.Location = New Point(251, 48)
        lblTongKhoan.Name = "lblTongKhoan"
        lblTongKhoan.Size = New Size(90, 20)
        lblTongKhoan.TabIndex = 2
        lblTongKhoan.Text = "Tổng khoản:"
        ' 
        ' txtTongKhoan
        ' 
        txtTongKhoan.Font = New Font("Segoe UI", 9.0F)
        txtTongKhoan.Location = New Point(343, 44)
        txtTongKhoan.Margin = New Padding(3, 4, 3, 4)
        txtTongKhoan.Name = "txtTongKhoan"
        txtTongKhoan.ReadOnly = True
        txtTongKhoan.Size = New Size(68, 27)
        txtTongKhoan.TabIndex = 3
        txtTongKhoan.TextAlign = HorizontalAlignment.Right
        ' 
        ' lblNhieuNhat
        ' 
        lblNhieuNhat.AutoSize = True
        lblNhieuNhat.Font = New Font("Segoe UI", 9.0F)
        lblNhieuNhat.Location = New Point(434, 48)
        lblNhieuNhat.Name = "lblNhieuNhat"
        lblNhieuNhat.Size = New Size(84, 20)
        lblNhieuNhat.TabIndex = 4
        lblNhieuNhat.Text = "Nhiều nhất:"
        ' 
        ' txtNhieuNhat
        ' 
        txtNhieuNhat.Font = New Font("Segoe UI", 9.0F)
        txtNhieuNhat.Location = New Point(519, 44)
        txtNhieuNhat.Margin = New Padding(3, 4, 3, 4)
        txtNhieuNhat.Name = "txtNhieuNhat"
        txtNhieuNhat.ReadOnly = True
        txtNhieuNhat.Size = New Size(159, 27)
        txtNhieuNhat.TabIndex = 5
        ' 
        ' lblItNhat
        ' 
        lblItNhat.AutoSize = True
        lblItNhat.Font = New Font("Segoe UI", 9.0F)
        lblItNhat.Location = New Point(693, 48)
        lblItNhat.Name = "lblItNhat"
        lblItNhat.Size = New Size(54, 20)
        lblItNhat.TabIndex = 6
        lblItNhat.Text = "Ít nhất:"
        ' 
        ' txtItNhat
        ' 
        txtItNhat.Font = New Font("Segoe UI", 9.0F)
        txtItNhat.Location = New Point(750, 44)
        txtItNhat.Margin = New Padding(3, 4, 3, 4)
        txtItNhat.Name = "txtItNhat"
        txtItNhat.ReadOnly = True
        txtItNhat.Size = New Size(102, 27)
        txtItNhat.TabIndex = 7
        ' 
        ' btnXuatExcel
        ' 
        btnXuatExcel.Anchor = AnchorStyles.Bottom
        btnXuatExcel.Font = New Font("Segoe UI", 9.0F)
        btnXuatExcel.Location = New Point(229, 607)
        btnXuatExcel.Margin = New Padding(3, 4, 3, 4)
        btnXuatExcel.Name = "btnXuatExcel"
        btnXuatExcel.Size = New Size(126, 43)
        btnXuatExcel.TabIndex = 4
        btnXuatExcel.Text = "Xuất Excel"
        btnXuatExcel.UseVisualStyleBackColor = True
        ' 
        ' btnIn
        ' 
        btnIn.Anchor = AnchorStyles.Bottom
        btnIn.Font = New Font("Segoe UI", 9.0F)
        btnIn.Location = New Point(366, 607)
        btnIn.Margin = New Padding(3, 4, 3, 4)
        btnIn.Name = "btnIn"
        btnIn.Size = New Size(126, 43)
        btnIn.TabIndex = 5
        btnIn.Text = "In báo cáo"
        btnIn.UseVisualStyleBackColor = True
        ' 
        ' btnDong
        ' 
        btnDong.Anchor = AnchorStyles.Bottom
        btnDong.Font = New Font("Segoe UI", 9.0F)
        btnDong.Location = New Point(503, 607)
        btnDong.Margin = New Padding(3, 4, 3, 4)
        btnDong.Name = "btnDong"
        btnDong.Size = New Size(126, 43)
        btnDong.TabIndex = 6
        btnDong.Text = "Đóng"
        btnDong.UseVisualStyleBackColor = True
        ' 
        ' PrintDocument1
        ' 
        ' 
        ' PrintDialog1
        ' 
        PrintDialog1.UseEXDialog = True
        ' 
        ' Thongkevabaocao
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(896, 668)
        Controls.Add(btnDong)
        Controls.Add(btnIn)
        Controls.Add(btnXuatExcel)
        Controls.Add(grpTongHop)
        Controls.Add(dgvBaocao)
        Controls.Add(grpDieuKien)
        Font = New Font("Segoe UI", 9.0F)
        Margin = New Padding(3, 4, 3, 4)
        MinimumSize = New Size(912, 704)
        Name = "Thongkevabaocao"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Thống kê và báo cáo"
        grpDieuKien.ResumeLayout(False)
        grpDieuKien.PerformLayout()
        CType(dgvBaocao, ComponentModel.ISupportInitialize).EndInit()
        grpTongHop.ResumeLayout(False)
        grpTongHop.PerformLayout()
        ResumeLayout(False)
    End Sub

End Class
