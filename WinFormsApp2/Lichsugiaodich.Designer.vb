<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LichSuGiaoDich
    Inherits System.Windows.Forms.Form

    'Form overrides dispose
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.dgvLichSu = New System.Windows.Forms.DataGridView()
        Me.btnQuayLai = New System.Windows.Forms.Button()
        Me.lblTitle = New System.Windows.Forms.Label()
        CType(Me.dgvLichSu, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvLichSu
        '
        Me.dgvLichSu.AllowUserToAddRows = False
        Me.dgvLichSu.AllowUserToDeleteRows = False
        Me.dgvLichSu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvLichSu.BackgroundColor = System.Drawing.Color.White
        Me.dgvLichSu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvLichSu.Location = New System.Drawing.Point(20, 70)
        Me.dgvLichSu.MultiSelect = False
        Me.dgvLichSu.Name = "dgvLichSu"
        Me.dgvLichSu.ReadOnly = True
        Me.dgvLichSu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvLichSu.Size = New System.Drawing.Size(640, 320)
        Me.dgvLichSu.TabIndex = 0
        '
        'btnQuayLai
        '
        Me.btnQuayLai.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.btnQuayLai.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnQuayLai.Location = New System.Drawing.Point(290, 410)
        Me.btnQuayLai.Name = "btnQuayLai"
        Me.btnQuayLai.Size = New System.Drawing.Size(100, 35)
        Me.btnQuayLai.TabIndex = 1
        Me.btnQuayLai.Text = "Đóng"
        Me.btnQuayLai.UseVisualStyleBackColor = True
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblTitle.Location = New System.Drawing.Point(230, 20)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(210, 25)
        Me.lblTitle.TabIndex = 2
        Me.lblTitle.Text = "LỊCH SỬ GIAO DỊCH"
        '
        'LichSuGiaoDich
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(680, 460)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.btnQuayLai)
        Me.Controls.Add(Me.dgvLichSu)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Lịch sử giao dịch"
        CType(Me.dgvLichSu, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents dgvLichSu As DataGridView
    Friend WithEvents btnQuayLai As Button
    Friend WithEvents lblTitle As Label
End Class
