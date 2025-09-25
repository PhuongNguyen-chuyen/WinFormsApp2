<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Thunhap
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        txtSoTienMoi = New TextBox()
        txtSoDuCu = New TextBox()
        txtTongThuNhapHienTai = New TextBox()
        Label4 = New Label()
        btnCapNhat = New Button()
        btnThoat = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(83, 116)
        Label1.Name = "Label1"
        Label1.Size = New Size(85, 20)
        Label1.TabIndex = 0
        Label1.Text = "Số tiền mới"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(83, 181)
        Label2.Name = "Label2"
        Label2.Size = New Size(67, 20)
        Label2.TabIndex = 1
        Label2.Text = "Số dư cũ"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(48, 242)
        Label3.Name = "Label3"
        Label3.Size = New Size(158, 20)
        Label3.TabIndex = 2
        Label3.Text = "Tổng thu nhập hiện tại"
        ' 
        ' txtSoTienMoi
        ' 
        txtSoTienMoi.Location = New Point(240, 109)
        txtSoTienMoi.Name = "txtSoTienMoi"
        txtSoTienMoi.Size = New Size(213, 27)
        txtSoTienMoi.TabIndex = 3
        ' 
        ' txtSoDuCu
        ' 
        txtSoDuCu.Location = New Point(240, 174)
        txtSoDuCu.Name = "txtSoDuCu"
        txtSoDuCu.Size = New Size(213, 27)
        txtSoDuCu.TabIndex = 4
        ' 
        ' txtTongThuNhapHienTai
        ' 
        txtTongThuNhapHienTai.Location = New Point(240, 235)
        txtTongThuNhapHienTai.Name = "txtTongThuNhapHienTai"
        txtTongThuNhapHienTai.Size = New Size(213, 27)
        txtTongThuNhapHienTai.TabIndex = 5
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(240, 33)
        Label4.Name = "Label4"
        Label4.Size = New Size(180, 28)
        Label4.TabIndex = 6
        Label4.Text = "Tổng tiền thực có"
        ' 
        ' btnCapNhat
        ' 
        btnCapNhat.Location = New Point(128, 306)
        btnCapNhat.Name = "btnCapNhat"
        btnCapNhat.Size = New Size(124, 47)
        btnCapNhat.TabIndex = 7
        btnCapNhat.Text = "Cập nhật"
        btnCapNhat.UseVisualStyleBackColor = True
        ' 
        ' btnThoat
        ' 
        btnThoat.Location = New Point(368, 306)
        btnThoat.Name = "btnThoat"
        btnThoat.Size = New Size(118, 47)
        btnThoat.TabIndex = 8
        btnThoat.Text = "Thoát"
        btnThoat.UseVisualStyleBackColor = True
        ' 
        ' Thunhap
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnThoat)
        Controls.Add(btnCapNhat)
        Controls.Add(Label4)
        Controls.Add(txtTongThuNhapHienTai)
        Controls.Add(txtSoDuCu)
        Controls.Add(txtSoTienMoi)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Thunhap"
        Text = "Thunhap"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtSoTienMoi As TextBox
    Friend WithEvents txtSoDuCu As TextBox
    Friend WithEvents txtTongThuNhapHienTai As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents btnCapNhat As Button
    Friend WithEvents btnThoat As Button
End Class
