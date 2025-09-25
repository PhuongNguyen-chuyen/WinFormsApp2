<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Phanloaitien
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.tblCategories = New System.Windows.Forms.TableLayoutPanel()
        Me.lblTotalLabel = New System.Windows.Forms.Label()
        Me.txtTotal = New System.Windows.Forms.TextBox()
        Me.lblTotalPercent = New System.Windows.Forms.Label()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        ' lblTitle
        '
        Me.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.Location = New System.Drawing.Point(12, 9)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(560, 34)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Phân loại tiền"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        ' tblCategories
        '
        Me.tblCategories.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.tblCategories.AutoScroll = True
        Me.tblCategories.ColumnCount = 3
        Me.tblCategories.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40.0!))
        Me.tblCategories.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.0!))
        Me.tblCategories.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.0!))
        Me.tblCategories.Location = New System.Drawing.Point(16, 64)
        Me.tblCategories.Name = "tblCategories"
        Me.tblCategories.RowCount = 1
        Me.tblCategories.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tblCategories.Size = New System.Drawing.Size(556, 330)
        Me.tblCategories.TabIndex = 1
        '
        ' lblTotalLabel
        '
        Me.lblTotalLabel.AutoSize = True
        Me.lblTotalLabel.Location = New System.Drawing.Point(16, 412)
        Me.lblTotalLabel.Name = "lblTotalLabel"
        Me.lblTotalLabel.Size = New System.Drawing.Size(118, 20)
        Me.lblTotalLabel.TabIndex = 2
        Me.lblTotalLabel.Text = "Tổng tiền thực có:"
        '
        ' txtTotal
        '
        Me.txtTotal.Location = New System.Drawing.Point(150, 409)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.ReadOnly = True
        Me.txtTotal.Size = New System.Drawing.Size(170, 27)
        Me.txtTotal.TabIndex = 3
        '
        ' lblTotalPercent
        '
        Me.lblTotalPercent.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTotalPercent.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalPercent.Location = New System.Drawing.Point(340, 408)
        Me.lblTotalPercent.Name = "lblTotalPercent"
        Me.lblTotalPercent.Size = New System.Drawing.Size(232, 27)
        Me.lblTotalPercent.TabIndex = 4
        Me.lblTotalPercent.Text = "Tổng %: 0%"
        Me.lblTotalPercent.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        ' btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(96, 450)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(120, 40)
        Me.btnSave.TabIndex = 5
        Me.btnSave.Text = "Lưu"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        ' btnReset
        '
        Me.btnReset.Location = New System.Drawing.Point(236, 450)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(120, 40)
        Me.btnReset.TabIndex = 6
        Me.btnReset.Text = "Xóa/Reset"
        Me.btnReset.UseVisualStyleBackColor = True
        '
        ' btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(376, 450)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(120, 40)
        Me.btnClose.TabIndex = 7
        Me.btnClose.Text = "Đóng"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        ' Phanloaitien
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(584, 511)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnReset)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.lblTotalPercent)
        Me.Controls.Add(Me.txtTotal)
        Me.Controls.Add(Me.lblTotalLabel)
        Me.Controls.Add(Me.tblCategories)
        Me.Controls.Add(Me.lblTitle)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.MaximizeBox = False
        Me.MinimumSize = New System.Drawing.Size(600, 550)
        Me.Name = "Phanloaitien"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Phân loại tiền"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents tblCategories As TableLayoutPanel
    Friend WithEvents lblTotalLabel As Label
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents lblTotalPercent As Label
    Friend WithEvents btnSave As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents btnClose As Button

End Class
