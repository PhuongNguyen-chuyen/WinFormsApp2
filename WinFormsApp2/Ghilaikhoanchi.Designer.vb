<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Ghilaikhoanchi
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    ' Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        dtpThoiGian = New DateTimePicker()
        cboDanhMuc = New ComboBox()
        txtGhiChu = New TextBox()
        txtSoTienDaDung = New TextBox()
        dgvBienDongSoDu = New DataGridView()
        btnUpdate = New Button()
        btnDelete = New Button()
        btnClear = New Button()
        Label6 = New Label()
        Label1 = New Label()
        txtSoTienConLai = New TextBox()
        CType(dgvBienDongSoDu, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(26, 164)
        Label2.Name = "Label2"
        Label2.Size = New Size(71, 20)
        Label2.TabIndex = 1
        Label2.Text = "Thời gian"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(26, 226)
        Label3.Name = "Label3"
        Label3.Size = New Size(58, 20)
        Label3.TabIndex = 2
        Label3.Text = "Ghi chú"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(12, 291)
        Label4.Name = "Label4"
        Label4.Size = New Size(114, 20)
        Label4.TabIndex = 3
        Label4.Text = "Số tiền đã dùng"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(29, 91)
        Label5.Name = "Label5"
        Label5.Size = New Size(76, 20)
        Label5.TabIndex = 4
        Label5.Text = "Danh mục"
        ' 
        ' dtpThoiGian
        ' 
        dtpThoiGian.Location = New Point(145, 157)
        dtpThoiGian.Name = "dtpThoiGian"
        dtpThoiGian.Size = New Size(254, 27)
        dtpThoiGian.TabIndex = 6
        ' 
        ' cboDanhMuc
        ' 
        cboDanhMuc.FormattingEnabled = True
        cboDanhMuc.Location = New Point(145, 83)
        cboDanhMuc.Name = "cboDanhMuc"
        cboDanhMuc.Size = New Size(254, 28)
        cboDanhMuc.TabIndex = 7
        ' 
        ' txtGhiChu
        ' 
        txtGhiChu.Location = New Point(145, 223)
        txtGhiChu.Name = "txtGhiChu"
        txtGhiChu.Size = New Size(254, 27)
        txtGhiChu.TabIndex = 8
        ' 
        ' txtSoTienDaDung
        ' 
        txtSoTienDaDung.Location = New Point(145, 284)
        txtSoTienDaDung.Name = "txtSoTienDaDung"
        txtSoTienDaDung.Size = New Size(254, 27)
        txtSoTienDaDung.TabIndex = 9
        ' 
        ' dgvBienDongSoDu
        ' 
        dgvBienDongSoDu.BackgroundColor = SystemColors.Window
        dgvBienDongSoDu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvBienDongSoDu.Location = New Point(459, 83)
        dgvBienDongSoDu.Name = "dgvBienDongSoDu"
        dgvBienDongSoDu.RowHeadersWidth = 51
        dgvBienDongSoDu.Size = New Size(364, 370)
        dgvBienDongSoDu.TabIndex = 10
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Location = New Point(11, 408)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(94, 29)
        btnUpdate.TabIndex = 11
        btnUpdate.Text = "UPDATE"
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' btnDelete
        ' 
        btnDelete.Location = New Point(161, 408)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(94, 29)
        btnDelete.TabIndex = 12
        btnDelete.Text = "DELETE"
        btnDelete.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(305, 408)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(94, 29)
        btnClear.TabIndex = 13
        btnClear.Text = "CLEAR"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(305, 28)
        Label6.Name = "Label6"
        Label6.Size = New Size(179, 28)
        Label6.TabIndex = 14
        Label6.Text = "Ghi Lại Khoản Chi"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(12, 354)
        Label1.Name = "Label1"
        Label1.Size = New Size(103, 20)
        Label1.TabIndex = 15
        Label1.Text = "Số tiền còn lại"
        ' 
        ' txtSoTienConLai
        ' 
        txtSoTienConLai.Location = New Point(145, 354)
        txtSoTienConLai.Name = "txtSoTienConLai"
        txtSoTienConLai.Size = New Size(254, 27)
        txtSoTienConLai.TabIndex = 16
        ' 
        ' Ghilaikhoanchi
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(192), CByte(255), CByte(255))
        ClientSize = New Size(885, 491)
        Controls.Add(txtSoTienConLai)
        Controls.Add(Label1)
        Controls.Add(Label6)
        Controls.Add(btnClear)
        Controls.Add(btnDelete)
        Controls.Add(btnUpdate)
        Controls.Add(dgvBienDongSoDu)
        Controls.Add(txtSoTienDaDung)
        Controls.Add(txtGhiChu)
        Controls.Add(cboDanhMuc)
        Controls.Add(dtpThoiGian)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Name = "Ghilaikhoanchi"
        Text = "Ghilaikhoanchi"
        CType(dgvBienDongSoDu, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents dtpThoiGian As DateTimePicker
    Friend WithEvents cboDanhMuc As ComboBox
    Friend WithEvents txtGhiChu As TextBox
    Friend WithEvents txtSoTienDaDung As TextBox
    Friend WithEvents dgvBienDongSoDu As DataGridView
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtSoTienConLai As TextBox
End Class
