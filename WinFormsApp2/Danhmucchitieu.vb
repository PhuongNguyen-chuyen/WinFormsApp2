Imports System.Data.SqlClient

Public Class Danhmucchitieu
    Inherits Form

    Private ReadOnly connectionString As String =
        "Data Source=MINHPHUONG\SQLEXPRESS;Initial Catalog=QLChiTieu;Integrated Security=True"

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub Danhmucchitieu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadCategories()
        AddHandler dgvCategories.SelectionChanged, AddressOf dgvCategories_SelectionChanged
    End Sub

    Private Sub LoadCategories()
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query As String = "SELECT CategoryId, [Name] AS Name, Description FROM Categories ORDER BY [Name]"
                Dim adapter As New SqlDataAdapter(query, conn)
                Dim table As New DataTable()
                adapter.Fill(table)
                dgvCategories.DataSource = table

                If table.Columns.Contains("CategoryId") Then
                    dgvCategories.Columns("CategoryId").Visible = False
                End If
                If dgvCategories.Rows.Count > 0 Then
                    dgvCategories.Rows(0).Selected = True
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải danh mục: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvCategories_SelectionChanged(sender As Object, e As EventArgs)
        If dgvCategories.SelectedRows.Count = 0 Then
            txtTenDanhMuc.Text = ""
            txtMoTa.Text = ""
            Return
        End If

        Dim row = dgvCategories.SelectedRows(0)
        txtTenDanhMuc.Text = Convert.ToString(row.Cells("Name").Value)
        txtMoTa.Text = If(row.Cells("Description").Value IsNot Nothing, row.Cells("Description").Value.ToString(), "")
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadCategories()
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Using f As New Themkhoanchitieu()
            If f.ShowDialog() = DialogResult.OK Then
                LoadCategories()
                NotifyMainFormToUpdate()
            End If
        End Using
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        If dgvCategories.SelectedRows.Count = 0 Then
            MessageBox.Show("Vui lòng chọn danh mục để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim row = dgvCategories.SelectedRows(0)
        Dim id As Integer = Convert.ToInt32(row.Cells("CategoryId").Value)
        Dim name As String = Convert.ToString(row.Cells("Name").Value)
        Dim desc As String = If(row.Cells("Description").Value IsNot Nothing, row.Cells("Description").Value.ToString(), "")

        Using f As New Themkhoanchitieu(id, name, desc)
            If f.ShowDialog() = DialogResult.OK Then
                LoadCategories()
                NotifyMainFormToUpdate()
            End If
        End Using
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        If dgvCategories.SelectedRows.Count = 0 Then
            MessageBox.Show("Vui lòng chọn danh mục để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim row = dgvCategories.SelectedRows(0)
        Dim id As Integer = Convert.ToInt32(row.Cells("CategoryId").Value)

        If MessageBox.Show("Bạn có chắc muốn xóa danh mục đã chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Using cmd As New SqlCommand("DELETE FROM Categories WHERE CategoryId = @id", conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            LoadCategories()
            NotifyMainFormToUpdate()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi xóa danh mục: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Gọi MainForm để cập nhật giao diện (an toàn: kiểm tra có form mở)
    Private Sub NotifyMainFormToUpdate()
        For Each f In Application.OpenForms
            If TypeOf f Is MainForm Then
                Try
                    DirectCast(f, MainForm).CapNhatTongQuan()
                Catch
                    ' không bắt buộc phải lỗi nếu không có method
                End Try
            End If
        Next
    End Sub

End Class
