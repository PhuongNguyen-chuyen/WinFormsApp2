Imports System.Data.SqlClient

Public Class Themkhoanchitieu
    Inherits Form

    Private ReadOnly connectionString As String =
        "Data Source=MINHPHUONG\SQLEXPRESS;Initial Catalog=QLChiTieu;Integrated Security=True"

    Private _isEdit As Boolean = False
    Private _categoryId As Integer = 0

    Public Sub New()
        InitializeComponent()
        _isEdit = False
    End Sub

    Public Sub New(categoryId As Integer, name As String, description As String)
        InitializeComponent()
        _isEdit = True
        _categoryId = categoryId
        txtName.Text = name
        txtDesc.Text = description
    End Sub

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        Dim name As String = txtName.Text.Trim()
        Dim desc As String = txtDesc.Text.Trim()

        If name = "" Then
            MessageBox.Show("Vui lòng nhập tên danh mục.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtName.Focus()
            Return
        End If

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                If _isEdit Then
                    Using cmd As New SqlCommand("UPDATE Categories SET [Name]=@name, Description=@desc WHERE CategoryId=@id", conn)
                        cmd.Parameters.AddWithValue("@name", name)
                        cmd.Parameters.AddWithValue("@desc", If(String.IsNullOrWhiteSpace(desc), DBNull.Value, CType(desc, Object)))
                        cmd.Parameters.AddWithValue("@id", _categoryId)
                        cmd.ExecuteNonQuery()
                    End Using
                Else
                    Using cmd As New SqlCommand("INSERT INTO Categories([UserId], [Name], Description) VALUES(NULL, @name, @desc)", conn)
                        cmd.Parameters.AddWithValue("@name", name)
                        cmd.Parameters.AddWithValue("@desc", If(String.IsNullOrWhiteSpace(desc), DBNull.Value, CType(desc, Object)))
                        cmd.ExecuteNonQuery()
                    End Using
                End If
            End Using

            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Lỗi SQL: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class
