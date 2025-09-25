<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Dangki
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
        lblNewUser = New Label()
        lblNewPass = New Label()
        lblConfirmPass = New Label()
        txtNewUser = New TextBox()
        txtNewPass = New TextBox()
        txtConfirmPass = New TextBox()
        btnRegister = New Button()
        btnCancel = New Button()
        lblEmail = New Label()
        txtEmail = New TextBox()
        Label2 = New Label()
        txtSDT = New TextBox()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(172, 22)
        Label1.Name = "Label1"
        Label1.Size = New Size(310, 46)
        Label1.TabIndex = 0
        Label1.Text = "Đăng Kí Tài Khoản"
        ' 
        ' lblNewUser
        ' 
        lblNewUser.AutoSize = True
        lblNewUser.Location = New Point(80, 121)
        lblNewUser.Name = "lblNewUser"
        lblNewUser.Size = New Size(107, 20)
        lblNewUser.TabIndex = 1
        lblNewUser.Text = "Tên đăng nhập"
        ' 
        ' lblNewPass
        ' 
        lblNewPass.AutoSize = True
        lblNewPass.Location = New Point(90, 175)
        lblNewPass.Name = "lblNewPass"
        lblNewPass.Size = New Size(70, 20)
        lblNewPass.TabIndex = 2
        lblNewPass.Text = "Mật khẩu"
        ' 
        ' lblConfirmPass
        ' 
        lblConfirmPass.AutoSize = True
        lblConfirmPass.Location = New Point(67, 229)
        lblConfirmPass.Name = "lblConfirmPass"
        lblConfirmPass.Size = New Size(134, 20)
        lblConfirmPass.TabIndex = 3
        lblConfirmPass.Text = "Xác nhận mật khẩu"
        ' 
        ' txtNewUser
        ' 
        txtNewUser.Location = New Point(235, 105)
        txtNewUser.Name = "txtNewUser"
        txtNewUser.Size = New Size(247, 27)
        txtNewUser.TabIndex = 4
        ' 
        ' txtNewPass
        ' 
        txtNewPass.Location = New Point(235, 168)
        txtNewPass.Name = "txtNewPass"
        txtNewPass.Size = New Size(247, 27)
        txtNewPass.TabIndex = 5
        ' 
        ' txtConfirmPass
        ' 
        txtConfirmPass.Location = New Point(235, 226)
        txtConfirmPass.Name = "txtConfirmPass"
        txtConfirmPass.Size = New Size(247, 27)
        txtConfirmPass.TabIndex = 6
        ' 
        ' btnRegister
        ' 
        btnRegister.Location = New Point(147, 404)
        btnRegister.Name = "btnRegister"
        btnRegister.Size = New Size(135, 54)
        btnRegister.TabIndex = 7
        btnRegister.Text = "Đăng kí"
        btnRegister.UseVisualStyleBackColor = True
        ' 
        ' btnCancel
        ' 
        btnCancel.Location = New Point(372, 404)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(138, 54)
        btnCancel.TabIndex = 8
        btnCancel.Text = "Hủy"
        btnCancel.UseVisualStyleBackColor = True
        ' 
        ' lblEmail
        ' 
        lblEmail.AutoSize = True
        lblEmail.Location = New Point(90, 291)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(46, 20)
        lblEmail.TabIndex = 9
        lblEmail.Text = "Email"
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(235, 284)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(247, 27)
        txtEmail.TabIndex = 10
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(80, 344)
        Label2.Name = "Label2"
        Label2.Size = New Size(97, 20)
        Label2.TabIndex = 11
        Label2.Text = "Số điện thoại"
        ' 
        ' txtSDT
        ' 
        txtSDT.Location = New Point(235, 342)
        txtSDT.Name = "txtSDT"
        txtSDT.Size = New Size(247, 27)
        txtSDT.TabIndex = 12
        ' 
        ' Dangki
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(192), CByte(255), CByte(255))
        ClientSize = New Size(691, 500)
        Controls.Add(txtSDT)
        Controls.Add(Label2)
        Controls.Add(txtEmail)
        Controls.Add(lblEmail)
        Controls.Add(btnCancel)
        Controls.Add(btnRegister)
        Controls.Add(txtConfirmPass)
        Controls.Add(txtNewPass)
        Controls.Add(txtNewUser)
        Controls.Add(lblConfirmPass)
        Controls.Add(lblNewPass)
        Controls.Add(lblNewUser)
        Controls.Add(Label1)
        Name = "Dangki"
        Text = "Dangki"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents lblNewUser As Label
    Friend WithEvents lblNewPass As Label
    Friend WithEvents lblConfirmPass As Label
    Friend WithEvents txtNewUser As TextBox
    Friend WithEvents txtNewPass As TextBox
    Friend WithEvents txtConfirmPass As TextBox
    Friend WithEvents btnRegister As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtSDT As TextBox
End Class
