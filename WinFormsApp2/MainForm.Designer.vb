<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        MenuStrip1 = New MenuStrip()
        ToolStripMenuItem2 = New ToolStripMenuItem()
        ToolStripMenuItem1 = New ToolStripMenuItem()
        MụcChiTiêuToolStripMenuItem = New ToolStripMenuItem()
        GhilaikhoanchiToolStripMenuItem1 = New ToolStripMenuItem()
        PhânLoạiTiềnToolStripMenuItem = New ToolStripMenuItem()
        ThốngKêVàBáoCáoToolStripMenuItem = New ToolStripMenuItem()
        TàiKhoảnToolStripMenuItem = New ToolStripMenuItem()
        ThôngTinCáNhânToolStripMenuItem = New ToolStripMenuItem()
        MậtKhẩuVàToolStripMenuItem = New ToolStripMenuItem()
        ĐặtLạiMậtKhẩuToolStripMenuItem = New ToolStripMenuItem()
        BảoMậtToolStripMenuItem = New ToolStripMenuItem()
        LịchSửGiaoDịchToolStripMenuItem = New ToolStripMenuItem()
        ĐăngXuấtToolStripMenuItem = New ToolStripMenuItem()
        grbTongQuanSoTienThangMoiNhat = New GroupBox()
        txtSoDu = New TextBox()
        txtTongChiTieu = New TextBox()
        txtTongThuNhap = New TextBox()
        lblSoDu = New Label()
        Label2 = New Label()
        Label1 = New Label()
        BackgroundWorker1 = New ComponentModel.BackgroundWorker()
        pnlCauHoi = New Panel()
        lblCauHoi3 = New Label()
        lblCauHoi2 = New Label()
        lblCauHoi1 = New Label()
        GroupBox1 = New GroupBox()
        lnkThemMucChiTieu = New LinkLabel()
        txtMuaSam = New TextBox()
        txtHocTap = New TextBox()
        txtDiLai = New TextBox()
        txtAnUong = New TextBox()
        lblHocTap = New Label()
        lblMuaSam = New Label()
        lblDiLai = New Label()
        lblAnUong = New Label()
        Label4 = New Label()
        txtSoTienThucCo = New TextBox()
        btnThuNhap = New Button()
        MenuStrip1.SuspendLayout()
        grbTongQuanSoTienThangMoiNhat.SuspendLayout()
        pnlCauHoi.SuspendLayout()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.ImageScalingSize = New Size(20, 20)
        MenuStrip1.Items.AddRange(New ToolStripItem() {ToolStripMenuItem2, ToolStripMenuItem1, ThốngKêVàBáoCáoToolStripMenuItem, TàiKhoảnToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1024, 28)
        MenuStrip1.TabIndex = 0
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' ToolStripMenuItem2
        ' 
        ToolStripMenuItem2.Name = "ToolStripMenuItem2"
        ToolStripMenuItem2.Size = New Size(87, 24)
        ToolStripMenuItem2.Text = "&Trang chủ"
        ' 
        ' ToolStripMenuItem1
        ' 
        ToolStripMenuItem1.DropDownItems.AddRange(New ToolStripItem() {MụcChiTiêuToolStripMenuItem, GhilaikhoanchiToolStripMenuItem1, PhânLoạiTiềnToolStripMenuItem})
        ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        ToolStripMenuItem1.Size = New Size(125, 24)
        ToolStripMenuItem1.Text = "&Quản lý chi tiêu"
        ' 
        ' MụcChiTiêuToolStripMenuItem
        ' 
        MụcChiTiêuToolStripMenuItem.Name = "MụcChiTiêuToolStripMenuItem"
        MụcChiTiêuToolStripMenuItem.Size = New Size(201, 26)
        MụcChiTiêuToolStripMenuItem.Text = "&Mục chi tiêu"
        ' 
        ' GhilaikhoanchiToolStripMenuItem1
        ' 
        GhilaikhoanchiToolStripMenuItem1.Name = "GhilaikhoanchiToolStripMenuItem1"
        GhilaikhoanchiToolStripMenuItem1.Size = New Size(201, 26)
        GhilaikhoanchiToolStripMenuItem1.Text = "&Ghi lại khoản chi"
        ' 
        ' PhânLoạiTiềnToolStripMenuItem
        ' 
        PhânLoạiTiềnToolStripMenuItem.Name = "PhânLoạiTiềnToolStripMenuItem"
        PhânLoạiTiềnToolStripMenuItem.Size = New Size(201, 26)
        PhânLoạiTiềnToolStripMenuItem.Text = "&Phân loại tiền"
        ' 
        ' ThốngKêVàBáoCáoToolStripMenuItem
        ' 
        ThốngKêVàBáoCáoToolStripMenuItem.Name = "ThốngKêVàBáoCáoToolStripMenuItem"
        ThốngKêVàBáoCáoToolStripMenuItem.Size = New Size(161, 24)
        ThốngKêVàBáoCáoToolStripMenuItem.Text = "&Thống kê và báo cáo"
        ' 
        ' TàiKhoảnToolStripMenuItem
        ' 
        TàiKhoảnToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ThôngTinCáNhânToolStripMenuItem, MậtKhẩuVàToolStripMenuItem, LịchSửGiaoDịchToolStripMenuItem, ĐăngXuấtToolStripMenuItem})
        TàiKhoảnToolStripMenuItem.Name = "TàiKhoảnToolStripMenuItem"
        TàiKhoảnToolStripMenuItem.Size = New Size(85, 24)
        TàiKhoảnToolStripMenuItem.Text = "&Tài khoản"
        ' 
        ' ThôngTinCáNhânToolStripMenuItem
        ' 
        ThôngTinCáNhânToolStripMenuItem.Name = "ThôngTinCáNhânToolStripMenuItem"
        ThôngTinCáNhânToolStripMenuItem.Size = New Size(232, 26)
        ThôngTinCáNhânToolStripMenuItem.Text = "&Thông tin cá nhân"
        ' 
        ' MậtKhẩuVàToolStripMenuItem
        ' 
        MậtKhẩuVàToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ĐặtLạiMậtKhẩuToolStripMenuItem, BảoMậtToolStripMenuItem})
        MậtKhẩuVàToolStripMenuItem.Name = "MậtKhẩuVàToolStripMenuItem"
        MậtKhẩuVàToolStripMenuItem.Size = New Size(232, 26)
        MậtKhẩuVàToolStripMenuItem.Text = "&Mật khẩu và bảo mật"
        ' 
        ' ĐặtLạiMậtKhẩuToolStripMenuItem
        ' 
        ĐặtLạiMậtKhẩuToolStripMenuItem.Name = "ĐặtLạiMậtKhẩuToolStripMenuItem"
        ĐặtLạiMậtKhẩuToolStripMenuItem.Size = New Size(201, 26)
        ĐặtLạiMậtKhẩuToolStripMenuItem.Text = "&Đặt lại mật khẩu"
        ' 
        ' BảoMậtToolStripMenuItem
        ' 
        BảoMậtToolStripMenuItem.Name = "BảoMậtToolStripMenuItem"
        BảoMậtToolStripMenuItem.Size = New Size(201, 26)
        BảoMậtToolStripMenuItem.Text = "Bảo mật"
        ' 
        ' LịchSửGiaoDịchToolStripMenuItem
        ' 
        LịchSửGiaoDịchToolStripMenuItem.Name = "LịchSửGiaoDịchToolStripMenuItem"
        LịchSửGiaoDịchToolStripMenuItem.Size = New Size(232, 26)
        LịchSửGiaoDịchToolStripMenuItem.Text = "&Lịch sử giao dịch"
        ' 
        ' ĐăngXuấtToolStripMenuItem
        ' 
        ĐăngXuấtToolStripMenuItem.Name = "ĐăngXuấtToolStripMenuItem"
        ĐăngXuấtToolStripMenuItem.Size = New Size(232, 26)
        ĐăngXuấtToolStripMenuItem.Text = "&Đăng xuất"
        ' 
        ' grbTongQuanSoTienThangMoiNhat
        ' 
        grbTongQuanSoTienThangMoiNhat.BackColor = Color.White
        grbTongQuanSoTienThangMoiNhat.Controls.Add(txtSoDu)
        grbTongQuanSoTienThangMoiNhat.Controls.Add(txtTongChiTieu)
        grbTongQuanSoTienThangMoiNhat.Controls.Add(txtTongThuNhap)
        grbTongQuanSoTienThangMoiNhat.Controls.Add(lblSoDu)
        grbTongQuanSoTienThangMoiNhat.Controls.Add(Label2)
        grbTongQuanSoTienThangMoiNhat.Controls.Add(Label1)
        grbTongQuanSoTienThangMoiNhat.Location = New Point(33, 150)
        grbTongQuanSoTienThangMoiNhat.Name = "grbTongQuanSoTienThangMoiNhat"
        grbTongQuanSoTienThangMoiNhat.Size = New Size(378, 184)
        grbTongQuanSoTienThangMoiNhat.TabIndex = 1
        grbTongQuanSoTienThangMoiNhat.TabStop = False
        grbTongQuanSoTienThangMoiNhat.Text = "Tổng quan số tiền"
        ' 
        ' txtSoDu
        ' 
        txtSoDu.Location = New Point(117, 133)
        txtSoDu.Name = "txtSoDu"
        txtSoDu.Size = New Size(173, 27)
        txtSoDu.TabIndex = 5
        ' 
        ' txtTongChiTieu
        ' 
        txtTongChiTieu.Location = New Point(117, 85)
        txtTongChiTieu.Name = "txtTongChiTieu"
        txtTongChiTieu.Size = New Size(173, 27)
        txtTongChiTieu.TabIndex = 4
        ' 
        ' txtTongThuNhap
        ' 
        txtTongThuNhap.Location = New Point(117, 43)
        txtTongThuNhap.Name = "txtTongThuNhap"
        txtTongThuNhap.Size = New Size(173, 27)
        txtTongThuNhap.TabIndex = 3
        ' 
        ' lblSoDu
        ' 
        lblSoDu.AutoSize = True
        lblSoDu.Location = New Point(25, 133)
        lblSoDu.Name = "lblSoDu"
        lblSoDu.Size = New Size(48, 20)
        lblSoDu.TabIndex = 2
        lblSoDu.Text = "Số dư"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(6, 88)
        Label2.Name = "Label2"
        Label2.Size = New Size(95, 20)
        Label2.TabIndex = 1
        Label2.Text = "Tổng chi tiêu"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(6, 43)
        Label1.Name = "Label1"
        Label1.Size = New Size(105, 20)
        Label1.TabIndex = 0
        Label1.Text = "Tổng thu nhập"
        ' 
        ' pnlCauHoi
        ' 
        pnlCauHoi.Controls.Add(lblCauHoi3)
        pnlCauHoi.Controls.Add(lblCauHoi2)
        pnlCauHoi.Controls.Add(lblCauHoi1)
        pnlCauHoi.Location = New Point(33, 369)
        pnlCauHoi.Name = "pnlCauHoi"
        pnlCauHoi.Size = New Size(415, 155)
        pnlCauHoi.TabIndex = 2
        ' 
        ' lblCauHoi3
        ' 
        lblCauHoi3.AutoSize = True
        lblCauHoi3.Location = New Point(16, 119)
        lblCauHoi3.Name = "lblCauHoi3"
        lblCauHoi3.Size = New Size(0, 20)
        lblCauHoi3.TabIndex = 2
        ' 
        ' lblCauHoi2
        ' 
        lblCauHoi2.AutoSize = True
        lblCauHoi2.Location = New Point(16, 71)
        lblCauHoi2.Name = "lblCauHoi2"
        lblCauHoi2.Size = New Size(0, 20)
        lblCauHoi2.TabIndex = 1
        ' 
        ' lblCauHoi1
        ' 
        lblCauHoi1.AutoSize = True
        lblCauHoi1.Location = New Point(16, 21)
        lblCauHoi1.Name = "lblCauHoi1"
        lblCauHoi1.Size = New Size(0, 20)
        lblCauHoi1.TabIndex = 0
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.White
        GroupBox1.Controls.Add(lnkThemMucChiTieu)
        GroupBox1.Controls.Add(txtMuaSam)
        GroupBox1.Controls.Add(txtHocTap)
        GroupBox1.Controls.Add(txtDiLai)
        GroupBox1.Controls.Add(txtAnUong)
        GroupBox1.Controls.Add(lblHocTap)
        GroupBox1.Controls.Add(lblMuaSam)
        GroupBox1.Controls.Add(lblDiLai)
        GroupBox1.Controls.Add(lblAnUong)
        GroupBox1.Location = New Point(602, 150)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(373, 374)
        GroupBox1.TabIndex = 3
        GroupBox1.TabStop = False
        GroupBox1.Text = "Mục chi tiêu"
        ' 
        ' lnkThemMucChiTieu
        ' 
        lnkThemMucChiTieu.AutoSize = True
        lnkThemMucChiTieu.LinkColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        lnkThemMucChiTieu.Location = New Point(102, 323)
        lnkThemMucChiTieu.Name = "lnkThemMucChiTieu"
        lnkThemMucChiTieu.Size = New Size(130, 20)
        lnkThemMucChiTieu.TabIndex = 8
        lnkThemMucChiTieu.TabStop = True
        lnkThemMucChiTieu.Text = "Thêm mục chi tiêu"
        ' 
        ' txtMuaSam
        ' 
        txtMuaSam.Location = New Point(115, 264)
        txtMuaSam.Name = "txtMuaSam"
        txtMuaSam.Size = New Size(152, 27)
        txtMuaSam.TabIndex = 7
        ' 
        ' txtHocTap
        ' 
        txtHocTap.Location = New Point(115, 191)
        txtHocTap.Name = "txtHocTap"
        txtHocTap.Size = New Size(152, 27)
        txtHocTap.TabIndex = 6
        ' 
        ' txtDiLai
        ' 
        txtDiLai.Location = New Point(115, 126)
        txtDiLai.Name = "txtDiLai"
        txtDiLai.Size = New Size(152, 27)
        txtDiLai.TabIndex = 5
        ' 
        ' txtAnUong
        ' 
        txtAnUong.Location = New Point(115, 72)
        txtAnUong.Name = "txtAnUong"
        txtAnUong.Size = New Size(152, 27)
        txtAnUong.TabIndex = 4
        ' 
        ' lblHocTap
        ' 
        lblHocTap.AutoSize = True
        lblHocTap.Location = New Point(18, 194)
        lblHocTap.Name = "lblHocTap"
        lblHocTap.Size = New Size(62, 20)
        lblHocTap.TabIndex = 3
        lblHocTap.Text = "Học tập"
        ' 
        ' lblMuaSam
        ' 
        lblMuaSam.AutoSize = True
        lblMuaSam.Location = New Point(16, 264)
        lblMuaSam.Name = "lblMuaSam"
        lblMuaSam.Size = New Size(69, 20)
        lblMuaSam.TabIndex = 2
        lblMuaSam.Text = "Mua sắm"
        ' 
        ' lblDiLai
        ' 
        lblDiLai.AutoSize = True
        lblDiLai.Location = New Point(16, 133)
        lblDiLai.Name = "lblDiLai"
        lblDiLai.Size = New Size(44, 20)
        lblDiLai.TabIndex = 1
        lblDiLai.Text = "Đi lại"
        ' 
        ' lblAnUong
        ' 
        lblAnUong.AutoSize = True
        lblAnUong.Location = New Point(15, 71)
        lblAnUong.Name = "lblAnUong"
        lblAnUong.Size = New Size(65, 20)
        lblAnUong.TabIndex = 0
        lblAnUong.Text = "Ăn uống"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(437, 43)
        Label4.Name = "Label4"
        Label4.Size = New Size(140, 23)
        Label4.TabIndex = 4
        Label4.Text = "Số tiền thực có: "
        ' 
        ' txtSoTienThucCo
        ' 
        txtSoTienThucCo.Location = New Point(427, 82)
        txtSoTienThucCo.Name = "txtSoTienThucCo"
        txtSoTienThucCo.Size = New Size(160, 27)
        txtSoTienThucCo.TabIndex = 5
        ' 
        ' btnThuNhap
        ' 
        btnThuNhap.Location = New Point(598, 82)
        btnThuNhap.Name = "btnThuNhap"
        btnThuNhap.Size = New Size(84, 33)
        btnThuNhap.TabIndex = 6
        btnThuNhap.Text = "Thu nhập"
        btnThuNhap.UseVisualStyleBackColor = True
        ' 
        ' MainForm
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(192), CByte(255), CByte(255))
        ClientSize = New Size(1024, 536)
        Controls.Add(btnThuNhap)
        Controls.Add(txtSoTienThucCo)
        Controls.Add(Label4)
        Controls.Add(GroupBox1)
        Controls.Add(pnlCauHoi)
        Controls.Add(grbTongQuanSoTienThangMoiNhat)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "MainForm"
        Text = "MainForm"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        grbTongQuanSoTienThangMoiNhat.ResumeLayout(False)
        grbTongQuanSoTienThangMoiNhat.PerformLayout()
        pnlCauHoi.ResumeLayout(False)
        pnlCauHoi.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents TàiKhoảnToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ThôngTinCáNhânToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ThốngKêVàBáoCáoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MậtKhẩuVàToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ĐặtLạiMậtKhẩuToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LịchSửGiaoDịchToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BảoMậtToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents grbTongQuanSoTienThangMoiNhat As GroupBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtSoDu As TextBox
    Friend WithEvents txtTongChiTieu As TextBox
    Friend WithEvents txtTongThuNhap As TextBox
    Friend WithEvents lblSoDu As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents pnlCauHoi As Panel
    Friend WithEvents lblCauHoi2 As Label
    Friend WithEvents lblCauHoi1 As Label
    Friend WithEvents lblCauHoi3 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lblHocTap As Label
    Friend WithEvents lblMuaSam As Label
    Friend WithEvents lblDiLai As Label
    Friend WithEvents lblAnUong As Label
    Friend WithEvents txtMuaSam As TextBox
    Friend WithEvents txtHocTap As TextBox
    Friend WithEvents txtDiLai As TextBox
    Friend WithEvents txtAnUong As TextBox
    Friend WithEvents lnkThemMucChiTieu As LinkLabel
    Friend WithEvents ToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents MụcChiTiêuToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GhilaikhoanchiToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem2 As ToolStripMenuItem
    Friend WithEvents ĐăngXuấtToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Label4 As Label
    Friend WithEvents txtSoTienThucCo As TextBox
    Friend WithEvents btnThuNhap As Button
    Friend WithEvents PhânLoạiTiềnToolStripMenuItem As ToolStripMenuItem

End Class
