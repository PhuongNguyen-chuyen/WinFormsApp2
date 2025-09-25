<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Themkhoanchitieu
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer
    Friend WithEvents lblName As Label
    Friend WithEvents lblDesc As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents txtDesc As TextBox
    Friend WithEvents btnOK As Button
    Friend WithEvents btnCancel As Button

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblName = New System.Windows.Forms.Label()
        Me.lblDesc = New System.Windows.Forms.Label()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.txtDesc = New System.Windows.Forms.TextBox()
        Me.btnOK = New System.Windows.Forms.Button()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        ' lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.Location = New System.Drawing.Point(16, 14)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(126, 20)
        Me.lblName.TabIndex = 0
        Me.lblName.Text = "Tên mục chi tiêu:"
        '
        ' lblDesc
        '
        Me.lblDesc.AutoSize = True
        Me.lblDesc.Location = New System.Drawing.Point(16, 72)
        Me.lblDesc.Name = "lblDesc"
        Me.lblDesc.Size = New System.Drawing.Size(48, 20)
        Me.lblDesc.TabIndex = 1
        Me.lblDesc.Text = "Mô tả"
        '
        ' txtName
        '
        Me.txtName.Location = New System.Drawing.Point(20, 37)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(360, 27)
        Me.txtName.TabIndex = 2
        '
        ' txtDesc
        '
        Me.txtDesc.Location = New System.Drawing.Point(20, 95)
        Me.txtDesc.Multiline = True
        Me.txtDesc.Name = "txtDesc"
        Me.txtDesc.Size = New System.Drawing.Size(360, 110)
        Me.txtDesc.TabIndex = 3
        '
        ' btnOK
        '
        Me.btnOK.BackColor = System.Drawing.Color.FromArgb(CType(CType(135, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(177, Byte), Integer))
        Me.btnOK.Location = New System.Drawing.Point(62, 215)
        Me.btnOK.Name = "btnOK"
        Me.btnOK.Size = New System.Drawing.Size(100, 36)
        Me.btnOK.TabIndex = 4
        Me.btnOK.Text = "OK"
        Me.btnOK.UseVisualStyleBackColor = False
        '
        ' btnCancel
        '
        Me.btnCancel.Location = New System.Drawing.Point(200, 215)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(100, 36)
        Me.btnCancel.TabIndex = 5
        Me.btnCancel.Text = "Hủy"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        ' Themkhoanchitieu
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(404, 265)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.btnOK)
        Me.Controls.Add(Me.txtDesc)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.lblDesc)
        Me.Controls.Add(Me.lblName)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Themkhoanchitieu"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Thêm / Sửa mục chi tiêu"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

End Class


