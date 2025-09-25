<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Thongtincanhan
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblHoTen = New System.Windows.Forms.Label()
        Me.lblNgaySinh = New System.Windows.Forms.Label()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.lblSDT = New System.Windows.Forms.Label()
        Me.dtpNgaySinh = New System.Windows.Forms.DateTimePicker()
        Me.txtHoTen = New System.Windows.Forms.TextBox()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.txtSDT = New System.Windows.Forms.TextBox()
        Me.picAvatar = New System.Windows.Forms.PictureBox()
        Me.btnCapNhat = New System.Windows.Forms.Button()
        Me.btnHuy = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        CType(Me.picAvatar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblHoTen
        '
        Me.lblHoTen.AutoSize = True
        Me.lblHoTen.Location = New System.Drawing.Point(86, 204)
        Me.lblHoTen.Name = "lblHoTen"
        Me.lblHoTen.Size = New System.Drawing.Size(54, 20)
        Me.lblHoTen.TabIndex = 1
        Me.lblHoTen.Text = "Họ tên"
        '
        'lblNgaySinh
        '
        Me.lblNgaySinh.AutoSize = True
        Me.lblNgaySinh.Location = New System.Drawing.Point(86, 272)
        Me.lblNgaySinh.Name = "lblNgaySinh"
        Me.lblNgaySinh.Size = New System.Drawing.Size(74, 20)
        Me.lblNgaySinh.TabIndex = 2
        Me.lblNgaySinh.Text = "Ngày sinh"
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Location = New System.Drawing.Point(94, 331)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(46, 20)
        Me.lblEmail.TabIndex = 3
        Me.lblEmail.Text = "Email"
        '
        'lblSDT
        '
        Me.lblSDT.AutoSize = True
        Me.lblSDT.Location = New System.Drawing.Point(63, 390)
        Me.lblSDT.Name = "lblSDT"
        Me.lblSDT.Size = New System.Drawing.Size(97, 20)
        Me.lblSDT.TabIndex = 4
        Me.lblSDT.Text = "Số điện thoại"
        '
        'dtpNgaySinh
        '
        Me.dtpNgaySinh.Location = New System.Drawing.Point(193, 267)
        Me.dtpNgaySinh.Name = "dtpNgaySinh"
        Me.dtpNgaySinh.Size = New System.Drawing.Size(283, 27)
        Me.dtpNgaySinh.TabIndex = 5
        '
        'txtHoTen
        '
        Me.txtHoTen.Location = New System.Drawing.Point(193, 201)
        Me.txtHoTen.Name = "txtHoTen"
        Me.txtHoTen.Size = New System.Drawing.Size(283, 27)
        Me.txtHoTen.TabIndex = 6
        '
        'txtEmail
        '
        Me.txtEmail.Location = New System.Drawing.Point(193, 328)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(283, 27)
        Me.txtEmail.TabIndex = 7
        '
        'txtSDT
        '
        Me.txtSDT.Location = New System.Drawing.Point(193, 383)
        Me.txtSDT.Name = "txtSDT"
        Me.txtSDT.Size = New System.Drawing.Size(283, 27)
        Me.txtSDT.TabIndex = 8
        '
        'picAvatar
        '
        Me.picAvatar.Image = Global.WinFormsApp2.My.Resources.Resources.z6920786772332_b7080bcc7ae9e86809bceae1ac36d9e5
        Me.picAvatar.Location = New System.Drawing.Point(258, 70)
        Me.picAvatar.Name = "picAvatar"
        Me.picAvatar.Size = New System.Drawing.Size(127, 94)
        Me.picAvatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picAvatar.TabIndex = 9
        Me.picAvatar.TabStop = False
        '
        'btnCapNhat
        '
        Me.btnCapNhat.Location = New System.Drawing.Point(144, 462)
        Me.btnCapNhat.Name = "btnCapNhat"
        Me.btnCapNhat.Size = New System.Drawing.Size(111, 69)
        Me.btnCapNhat.TabIndex = 10
        Me.btnCapNhat.Text = "Cập Nhật"
        Me.btnCapNhat.UseVisualStyleBackColor = True
        '
        'btnHuy
        '
        Me.btnHuy.Location = New System.Drawing.Point(355, 462)
        Me.btnHuy.Name = "btnHuy"
        Me.btnHuy.Size = New System.Drawing.Size(121, 69)
        Me.btnHuy.TabIndex = 11
        Me.btnHuy.Text = "Hủy"
        Me.btnHuy.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(222, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(194, 28)
        Me.Label1.TabIndex = 12
        Me.Label1.Text = "Thông Tin Cá Nhân"
        '
        'Thongtincanhan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(650, 614)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnHuy)
        Me.Controls.Add(Me.btnCapNhat)
        Me.Controls.Add(Me.picAvatar)
        Me.Controls.Add(Me.txtSDT)
        Me.Controls.Add(Me.txtEmail)
        Me.Controls.Add(Me.txtHoTen)
        Me.Controls.Add(Me.dtpNgaySinh)
        Me.Controls.Add(Me.lblSDT)
        Me.Controls.Add(Me.lblEmail)
        Me.Controls.Add(Me.lblNgaySinh)
        Me.Controls.Add(Me.lblHoTen)
        Me.Name = "Thongtincanhan"
        Me.Text = "Thongtincanhan"
        CType(Me.picAvatar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHoTen As Label
    Friend WithEvents lblNgaySinh As Label
    Friend WithEvents lblEmail As Label
    Friend WithEvents lblSDT As Label
    Friend WithEvents dtpNgaySinh As DateTimePicker
    Friend WithEvents txtHoTen As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtSDT As TextBox
    Friend WithEvents picAvatar As PictureBox
    Friend WithEvents btnCapNhat As Button
    Friend WithEvents btnHuy As Button
    Friend WithEvents Label1 As Label
End Class
