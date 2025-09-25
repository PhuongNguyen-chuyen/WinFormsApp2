Imports System.Data.SqlClient

Public Class Ghilaikhoanchi
    Private ReadOnly _userId As Integer
    Private ReadOnly _frmMain As MainForm

    ' Constructor: nhận MainForm và UserId
    Public Sub New(frm As MainForm, userId As Integer)
        InitializeComponent()
        _frmMain = frm
        _userId = userId

        ' Các handler
        AddHandler Me.Load, AddressOf Ghilaikhoanchi_Load
        AddHandler btnUpdate.Click, AddressOf btnUpdate_Click
        AddHandler btnDelete.Click, AddressOf btnDelete_Click
        AddHandler btnClear.Click, AddressOf btnClear_Click
        AddHandler cboDanhMuc.SelectedIndexChanged, AddressOf cboDanhMuc_SelectedIndexChanged
    End Sub

    ' Load danh mục vào ComboBox và load khoản chi
    Private Sub Ghilaikhoanchi_Load(sender As Object, e As EventArgs)
        Try
            ' Load danh mục do GlobalVariables.LoadCategories trả về DataTable
            Dim dt As DataTable = GlobalVariables.LoadCategories(_userId)
            cboDanhMuc.DisplayMember = "Name"
            cboDanhMuc.ValueMember = "CategoryId"
            cboDanhMuc.DataSource = dt

            LoadKhoanChi()
        Catch ex As Exception
            MessageBox.Show("Lỗi load danh mục: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Load các khoản chi của user vào DataGridView
    Private Sub LoadKhoanChi()
        Try
            Using conn As New SqlConnection(GlobalVariables.ConnectionString)
                conn.Open()
                Dim sql As String = "SELECT k.Id, k.CategoryId, c.Name AS CategoryName, k.GhiChu, k.NgayChi, k.SoTien 
                                     FROM KhoanChi k 
                                     LEFT JOIN Categories c ON k.CategoryId = c.CategoryId
                                     WHERE k.UserId = @UserId
                                     ORDER BY k.NgayChi DESC"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@UserId", _userId)
                    Dim dt As New DataTable()
                    Using da As New SqlDataAdapter(cmd)
                        da.Fill(dt)
                    End Using
                    dgvBienDongSoDu.DataSource = dt

                    ' Ẩn cột CategoryId nếu có
                    If dgvBienDongSoDu.Columns.Contains("CategoryId") Then
                        dgvBienDongSoDu.Columns("CategoryId").Visible = False
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi load khoản chi: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Lấy số tiền còn lại trong CategoryAllocation cho category và user
    Private Function GetSoTienConLaiTrongMuc(categoryId As Integer) As Decimal
        Try
            Using conn As New SqlConnection(GlobalVariables.ConnectionString)
                conn.Open()
                Dim sql As String = "SELECT Amount FROM CategoryAllocation WHERE CategoryId = @CategoryId AND UserId = @UserId"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@CategoryId", categoryId)
                    cmd.Parameters.AddWithValue("@UserId", _userId)
                    Dim obj = cmd.ExecuteScalar()
                    If obj IsNot Nothing AndAlso obj IsNot DBNull.Value Then
                        Return Convert.ToDecimal(obj)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi lấy số tiền còn lại: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return 0D
    End Function

    ' Khi đổi danh mục -> cập nhật số tiền còn lại hiển thị
    Private Sub cboDanhMuc_SelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            If cboDanhMuc.SelectedItem Is Nothing Then
                txtSoTienConLai.Text = ""
                Return
            End If

            Dim categoryId As Integer = 0
            ' SelectedValue thường là integer nếu ValueMember đã được set
            If TypeOf cboDanhMuc.SelectedValue Is Integer OrElse TypeOf cboDanhMuc.SelectedValue Is Int32 Then
                categoryId = Convert.ToInt32(cboDanhMuc.SelectedValue)
            Else
                ' Fallback: lấy từ DataRowView
                Dim drv As DataRowView = TryCast(cboDanhMuc.SelectedItem, DataRowView)
                If drv IsNot Nothing Then
                    categoryId = Convert.ToInt32(drv("CategoryId"))
                End If
            End If

            If categoryId > 0 Then
                Dim remain = GetSoTienConLaiTrongMuc(categoryId)
                txtSoTienConLai.Text = remain.ToString("N0")
            Else
                txtSoTienConLai.Text = "0"
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi khi chọn danh mục: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Ghi lại khoản chi (trên nút UPDATE của bạn)
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs)
        Try
            If cboDanhMuc.SelectedItem Is Nothing Then
                MessageBox.Show("Vui lòng chọn danh mục!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If Not Decimal.TryParse(txtSoTienDaDung.Text, New Decimal()) Then
                MessageBox.Show("Vui lòng nhập số tiền hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim categoryId As Integer = 0
            If TypeOf cboDanhMuc.SelectedValue Is Integer OrElse TypeOf cboDanhMuc.SelectedValue Is Int32 Then
                categoryId = Convert.ToInt32(cboDanhMuc.SelectedValue)
            Else
                Dim drv As DataRowView = TryCast(cboDanhMuc.SelectedItem, DataRowView)
                If drv IsNot Nothing Then categoryId = Convert.ToInt32(drv("CategoryId"))
            End If

            Dim soTienDaDung As Decimal = CDec(txtSoTienDaDung.Text)
            Dim soTienConLai As Decimal = GetSoTienConLaiTrongMuc(categoryId)

            If soTienDaDung > soTienConLai Then
                MessageBox.Show("Số tiền vượt quá số tiền còn lại trong mục này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Using conn As New SqlConnection(GlobalVariables.ConnectionString)
                conn.Open()
                Dim tran = conn.BeginTransaction()
                Try
                    ' 1) Insert KhoanChi
                    Dim sqlInsert As String = "INSERT INTO KhoanChi(UserId, CategoryId, SoTien, GhiChu, NgayChi) VALUES(@UserId,@CategoryId,@SoTien,@GhiChu,@NgayChi)"
                    Using cmd As New SqlCommand(sqlInsert, conn, tran)
                        cmd.Parameters.AddWithValue("@UserId", _userId)
                        cmd.Parameters.AddWithValue("@CategoryId", categoryId)
                        cmd.Parameters.AddWithValue("@SoTien", soTienDaDung)
                        cmd.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text)
                        cmd.Parameters.AddWithValue("@NgayChi", dtpThoiGian.Value)
                        cmd.ExecuteNonQuery()
                    End Using

                    ' 2) Cập nhật CategoryAllocation: trừ amount
                    Dim sqlUpd As String = "UPDATE CategoryAllocation SET Amount = Amount - @SoTien, UpdatedAt = GETDATE() WHERE CategoryId = @CategoryId AND UserId = @UserId"
                    Using cmd As New SqlCommand(sqlUpd, conn, tran)
                        cmd.Parameters.AddWithValue("@SoTien", soTienDaDung)
                        cmd.Parameters.AddWithValue("@CategoryId", categoryId)
                        cmd.Parameters.AddWithValue("@UserId", _userId)
                        cmd.ExecuteNonQuery()
                    End Using

                    ' 3) Cập nhật số dư toàn cục
                    GlobalVariables.CapNhatSoDu(GlobalVariables.SoDu - soTienDaDung) ' event sẽ cập nhật MainForm
                    tran.Commit()
                Catch ex As Exception
                    tran.Rollback()
                    Throw
                End Try
            End Using

            MessageBox.Show("Ghi lại khoản chi thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadKhoanChi()

            ' cập nhật hiển thị số tiền còn lại ở form này
            txtSoTienConLai.Text = GetSoTienConLaiTrongMuc(categoryId).ToString("N0")
            ' cập nhật main form
            _frmMain.CapNhatHienThiSoDu()

            ' để tiện: clear ô nhập
            txtSoTienDaDung.Clear()
            txtGhiChu.Clear()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi lưu khoản chi: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Xóa khoản chi (DELETE)
    Private Sub btnDelete_Click(sender As Object, e As EventArgs)
        Try
            If dgvBienDongSoDu.SelectedRows.Count = 0 Then
                MessageBox.Show("Vui lòng chọn 1 khoản chi để xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim row As DataGridViewRow = dgvBienDongSoDu.SelectedRows(0)
            Dim id As Integer = Convert.ToInt32(row.Cells("Id").Value)
            Dim categoryId As Integer = If(row.Cells("CategoryId") IsNot Nothing, Convert.ToInt32(row.Cells("CategoryId").Value), 0)
            Dim soTien As Decimal = Convert.ToDecimal(row.Cells("SoTien").Value)

            If MessageBox.Show("Bạn có chắc chắn muốn xóa khoản chi này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
                Return
            End If

            Using conn As New SqlConnection(GlobalVariables.ConnectionString)
                conn.Open()
                Dim tran = conn.BeginTransaction()
                Try
                    ' 1) Xóa KhoanChi
                    Dim sqlDel As String = "DELETE FROM KhoanChi WHERE Id = @Id"
                    Using cmd As New SqlCommand(sqlDel, conn, tran)
                        cmd.Parameters.AddWithValue("@Id", id)
                        cmd.ExecuteNonQuery()
                    End Using

                    ' 2) Hoàn tiền vào CategoryAllocation
                    Dim sqlUpd As String = "UPDATE CategoryAllocation SET Amount = Amount + @SoTien, UpdatedAt = GETDATE() WHERE CategoryId = @CategoryId AND UserId = @UserId"
                    Using cmd As New SqlCommand(sqlUpd, conn, tran)
                        cmd.Parameters.AddWithValue("@SoTien", soTien)
                        cmd.Parameters.AddWithValue("@CategoryId", categoryId)
                        cmd.Parameters.AddWithValue("@UserId", _userId)
                        cmd.ExecuteNonQuery()
                    End Using

                    ' 3) Hoàn tiền vào SoDu
                    GlobalVariables.CapNhatSoDu(GlobalVariables.SoDu + soTien)

                    tran.Commit()
                Catch ex As Exception
                    tran.Rollback()
                    Throw
                End Try
            End Using

            MessageBox.Show("Đã xóa khoản chi và hoàn tiền.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadKhoanChi()
            _frmMain.CapNhatHienThiSoDu()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi xóa khoản chi: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Clear inputs
    Private Sub btnClear_Click(sender As Object, e As EventArgs)
        txtGhiChu.Clear()
        txtSoTienDaDung.Clear()
        txtSoTienConLai.Clear()
        cboDanhMuc.SelectedIndex = -1
    End Sub
End Class
