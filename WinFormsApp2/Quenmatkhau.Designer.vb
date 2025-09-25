<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Quenmatkhau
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
        lblEmail = New Label()
        btnSubmit = New Button()
        btnCancel = New Button()
        txtUsername = New TextBox()
        txtEmail = New TextBox()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(174, 63)
        Label1.Name = "Label1"
        Label1.Size = New Size(168, 28)
        Label1.TabIndex = 0
        Label1.Text = "Lấy lại mật khẩu"
        ' 
        ' lblUsername
        ' 
        lblUsername.AutoSize = True
        lblUsername.Location = New Point(53, 141)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(107, 20)
        lblUsername.TabIndex = 1
        lblUsername.Text = "Tên đăng nhập"
        ' 
        ' lblEmail
        ' 
        lblEmail.AutoSize = True
        lblEmail.Location = New Point(82, 205)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(46, 20)
        lblEmail.TabIndex = 2
        lblEmail.Text = "Email"
        ' 
        ' btnSubmit
        ' 
        btnSubmit.Location = New Point(105, 278)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(113, 58)
        btnSubmit.TabIndex = 3
        btnSubmit.Text = "Gửi yêu cầu"
        btnSubmit.UseVisualStyleBackColor = True
        ' 
        ' btnCancel
        ' 
        btnCancel.Location = New Point(328, 278)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(125, 58)
        btnCancel.TabIndex = 4
        btnCancel.Text = "Hủy"
        btnCancel.UseVisualStyleBackColor = True
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(223, 138)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(230, 27)
        txtUsername.TabIndex = 5
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(223, 202)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(230, 27)
        txtEmail.TabIndex = 6
        ' 
        ' Quenmatkhau
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(192), CByte(255), CByte(255))
        ClientSize = New Size(590, 421)
        Controls.Add(txtEmail)
        Controls.Add(txtUsername)
        Controls.Add(btnCancel)
        Controls.Add(btnSubmit)
        Controls.Add(lblEmail)
        Controls.Add(lblUsername)
        Controls.Add(Label1)
        Name = "Quenmatkhau"
        Text = "Quenmatkhau"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents lblEmail As Label
    Friend WithEvents btnSubmit As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtEmail As TextBox
End Class
