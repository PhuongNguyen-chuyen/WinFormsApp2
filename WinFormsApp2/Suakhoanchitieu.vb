Imports System.Data.SqlClient

Public Class Suakhoanchitieu
    Inherits Form

    Private ReadOnly connectionString As String =
        "Data Source=MINHPHUONG\SQLEXPRESS;Initial Catalog=QLChiTieu;Integrated Security=True"

    Private _categoryId As Integer

    ' Nhận dữ liệu từ form gọi (id + name + desc)
    Public Sub New(categoryId As Integer, name As String, description As String)
        InitializeComponent()
        _categoryId = categoryId
        txtName.Text = name
        txtDesc.Text = description
    End Sub

    ' Nút Lưu
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim name As String = txtName.Text.Trim()
        Dim desc As String = txtDesc.Text.Trim()

        If String.IsNullOrEmpty(name) Then
            MessageBox.Show("Tên danh mục không được để trống!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtName.Focus()
            Return
        End If

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Using cmd As New SqlCommand("UPDATE Categories SET [Name] = @name, Description = @desc WHERE CategoryId = @id", conn)
                    cmd.Parameters.AddWithValue("@name", name)
                    cmd.Parameters.AddWithValue("@desc", If(String.IsNullOrWhiteSpace(desc), DBNull.Value, CType(desc, Object)))
                    cmd.Parameters.AddWithValue("@id", _categoryId)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Cập nhật danh mục thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Cập nhật lại MainForm
            NotifyMainFormToUpdate()

            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Lỗi SQL: " & ex.Message, "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Nút Hủy
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    ' Nút Thoát
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    ' Thông báo MainForm cập nhật lại giao diện
    Private Sub NotifyMainFormToUpdate()
        For Each f In Application.OpenForms
            If TypeOf f Is MainForm Then
                Try
                    DirectCast(f, MainForm).CapNhatDanhMucTrenMainForm()
                Catch
                    ' Nếu MainForm chưa có method thì bỏ qua
                End Try
            End If
        Next
    End Sub
End Class
