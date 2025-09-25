<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Dangnhap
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
        lblUsername = New Label()
        lblPassword = New Label()
        txtUsername = New TextBox()
        txtPassword = New TextBox()
        btnLogin = New Button()
        btnExit = New Button()
        lnkRegister = New LinkLabel()
        lnkForgot = New LinkLabel()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Image = My.Resources.Resources.z6920792996978_b612bdbb9b7f49616eb40fa3d8086111
        Label1.Location = New Point(224, 29)
        Label1.Name = "Label1"
        Label1.Size = New Size(200, 46)
        Label1.TabIndex = 0
        Label1.Text = "Đăng Nhập"
        ' 
        ' lblUsername
        ' 
        lblUsername.AutoSize = True
        lblUsername.Image = My.Resources.Resources.z6920792996978_b612bdbb9b7f49616eb40fa3d8086111
        lblUsername.Location = New Point(66, 116)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(107, 20)
        lblUsername.TabIndex = 1
        lblUsername.Text = "Tên đăng nhập"
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = True
        lblPassword.Image = My.Resources.Resources.z6920792996978_b612bdbb9b7f49616eb40fa3d8086111
        lblPassword.Location = New Point(85, 182)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(70, 20)
        lblPassword.TabIndex = 2
        lblPassword.Text = "Mật khẩu"
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(224, 113)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(256, 27)
        txtUsername.TabIndex = 3
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(224, 179)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(256, 27)
        txtPassword.TabIndex = 4
        ' 
        ' btnLogin
        ' 
        btnLogin.Location = New Point(138, 264)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(144, 46)
        btnLogin.TabIndex = 5
        btnLogin.Text = "Đăng nhập"
        btnLogin.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(366, 264)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(147, 46)
        btnExit.TabIndex = 6
        btnExit.Text = "Thoát"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' lnkRegister
        ' 
        lnkRegister.AutoSize = True
        lnkRegister.Location = New Point(224, 349)
        lnkRegister.Name = "lnkRegister"
        lnkRegister.Size = New Size(193, 20)
        lnkRegister.TabIndex = 7
        lnkRegister.TabStop = True
        lnkRegister.Text = "Chưa có tài khoản? Đăng ký"
        ' 
        ' lnkForgot
        ' 
        lnkForgot.AutoSize = True
        lnkForgot.Image = My.Resources.Resources.z6920792996978_b612bdbb9b7f49616eb40fa3d8086111
        lnkForgot.Location = New Point(224, 209)
        lnkForgot.Name = "lnkForgot"
        lnkForgot.Size = New Size(116, 20)
        lnkForgot.TabIndex = 8
        lnkForgot.TabStop = True
        lnkForgot.Text = "Quên mật khẩu?"
        ' 
        ' Dangnhap
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(192), CByte(255), CByte(255))
        ClientSize = New Size(662, 372)
        Controls.Add(lnkForgot)
        Controls.Add(lnkRegister)
        Controls.Add(btnExit)
        Controls.Add(btnLogin)
        Controls.Add(txtPassword)
        Controls.Add(txtUsername)
        Controls.Add(lblPassword)
        Controls.Add(lblUsername)
        Controls.Add(Label1)
        Name = "Dangnhap"
        Text = "Dangnhap"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents lnkRegister As LinkLabel
    Friend WithEvents lnkForgot As LinkLabel
End Class
