<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Danhmucchitieu
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer
    Friend WithEvents dgvCategories As DataGridView
    Friend WithEvents txtTenDanhMuc As TextBox
    Friend WithEvents txtMoTa As TextBox
    Friend WithEvents lblTen As Label
    Friend WithEvents lblMoTa As Label
    Friend WithEvents btnThem As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnRefresh As Button

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.dgvCategories = New System.Windows.Forms.DataGridView()
        Me.txtTenDanhMuc = New System.Windows.Forms.TextBox()
        Me.txtMoTa = New System.Windows.Forms.TextBox()
        Me.lblTen = New System.Windows.Forms.Label()
        Me.lblMoTa = New System.Windows.Forms.Label()
        Me.btnThem = New System.Windows.Forms.Button()
        Me.btnSua = New System.Windows.Forms.Button()
        Me.btnXoa = New System.Windows.Forms.Button()
        Me.btnRefresh = New System.Windows.Forms.Button()
        CType(Me.dgvCategories, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        ' dgvCategories
        '
        Me.dgvCategories.AllowUserToAddRows = False
        Me.dgvCategories.AllowUserToDeleteRows = False
        Me.dgvCategories.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.dgvCategories.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvCategories.Location = New System.Drawing.Point(12, 12)
        Me.dgvCategories.MultiSelect = False
        Me.dgvCategories.Name = "dgvCategories"
        Me.dgvCategories.ReadOnly = True
        Me.dgvCategories.RowHeadersVisible = False
        Me.dgvCategories.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvCategories.Size = New System.Drawing.Size(520, 300)
        Me.dgvCategories.TabIndex = 0
        '
        ' txtTenDanhMuc
        '
        Me.txtTenDanhMuc.Location = New System.Drawing.Point(565, 40)
        Me.txtTenDanhMuc.Name = "txtTenDanhMuc"
        Me.txtTenDanhMuc.Size = New System.Drawing.Size(300, 27)
        Me.txtTenDanhMuc.TabIndex = 1
        '
        ' txtMoTa
        '
        Me.txtMoTa.Location = New System.Drawing.Point(565, 110)
        Me.txtMoTa.Multiline = True
        Me.txtMoTa.Name = "txtMoTa"
        Me.txtMoTa.Size = New System.Drawing.Size(300, 120)
        Me.txtMoTa.TabIndex = 2
        '
        ' lblTen
        '
        Me.lblTen.AutoSize = True
        Me.lblTen.Location = New System.Drawing.Point(565, 17)
        Me.lblTen.Name = "lblTen"
        Me.lblTen.Size = New System.Drawing.Size(126, 20)
        Me.lblTen.TabIndex = 3
        Me.lblTen.Text = "Tên mục chi tiêu:"
        '
        ' lblMoTa
        '
        Me.lblMoTa.AutoSize = True
        Me.lblMoTa.Location = New System.Drawing.Point(565, 87)
        Me.lblMoTa.Name = "lblMoTa"
        Me.lblMoTa.Size = New System.Drawing.Size(48, 20)
        Me.lblMoTa.TabIndex = 4
        Me.lblMoTa.Text = "Mô tả"
        '
        ' btnThem
        '
        Me.btnThem.BackColor = System.Drawing.Color.FromArgb(CType(CType(135, Byte), Integer), CType(CType(211, Byte), Integer), CType(CType(177, Byte), Integer))
        Me.btnThem.Location = New System.Drawing.Point(565, 250)
        Me.btnThem.Name = "btnThem"
        Me.btnThem.Size = New System.Drawing.Size(90, 34)
        Me.btnThem.TabIndex = 5
        Me.btnThem.Text = "Thêm"
        Me.btnThem.UseVisualStyleBackColor = False
        '
        ' btnSua
        '
        Me.btnSua.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(145, Byte), Integer))
        Me.btnSua.Location = New System.Drawing.Point(665, 250)
        Me.btnSua.Name = "btnSua"
        Me.btnSua.Size = New System.Drawing.Size(90, 34)
        Me.btnSua.TabIndex = 6
        Me.btnSua.Text = "Sửa"
        Me.btnSua.UseVisualStyleBackColor = False
        '
        ' btnXoa
        '
        Me.btnXoa.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(135, Byte), Integer), CType(CType(135, Byte), Integer))
        Me.btnXoa.Location = New System.Drawing.Point(765, 250)
        Me.btnXoa.Name = "btnXoa"
        Me.btnXoa.Size = New System.Drawing.Size(100, 34)
        Me.btnXoa.TabIndex = 7
        Me.btnXoa.Text = "Xóa"
        Me.btnXoa.UseVisualStyleBackColor = False
        '
        ' btnRefresh
        '
        Me.btnRefresh.Location = New System.Drawing.Point(12, 324)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(90, 30)
        Me.btnRefresh.TabIndex = 8
        Me.btnRefresh.Text = "Làm mới"
        Me.btnRefresh.UseVisualStyleBackColor = True
        '
        ' Danhmucchitieu
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(890, 370)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.btnXoa)
        Me.Controls.Add(Me.btnSua)
        Me.Controls.Add(Me.btnThem)
        Me.Controls.Add(Me.lblMoTa)
        Me.Controls.Add(Me.lblTen)
        Me.Controls.Add(Me.txtMoTa)
        Me.Controls.Add(Me.txtTenDanhMuc)
        Me.Controls.Add(Me.dgvCategories)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Danhmucchitieu"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Danh mục chi tiêu"
        CType(Me.dgvCategories, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

End Class

