Imports System.Data.SqlClient

Public Class Dangki
    Inherits System.Windows.Forms.Form

    Private connectionString As String = "Data Source=MINHPHUONG\SQLEXPRESS;Initial Catalog=QLChiTieu;Integrated Security=True"

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        Dim user As String = txtNewUser.Text.Trim()
        Dim pass As String = txtNewPass.Text.Trim()
        Dim confirm As String = txtConfirmPass.Text.Trim()
        Dim email As String = txtEmail.Text.Trim()
        Dim sdt As String = txtSDT.Text.Trim()

        ' ======= Kiểm tra nhập liệu =======
        If user = "" Or pass = "" Or confirm = "" Then
            MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If pass <> confirm Then
            MessageBox.Show("Mật khẩu xác nhận không khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If Not System.Text.RegularExpressions.Regex.IsMatch(sdt, "^\d{10}$") Then
            MessageBox.Show("Số điện thoại phải có đúng 10 chữ số!", "Lỗi nhập liệu")
            txtSDT.Focus()
            Return
        End If

        If Not email.Contains("@") Or Not email.Contains(".") Then
            MessageBox.Show("Email không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' ======= Gọi SP để đăng ký =======
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                Using cmd As New SqlCommand("sp_RegisterUser", conn)
                    cmd.CommandType = CommandType.StoredProcedure

                    ' Thêm tham số với SqlDbType để chắc chắn khớp NVARCHAR
                    cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = user
                    cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = pass
                    cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = DBNull.Value ' Bạn có thể cho nhập nếu muốn
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email

                    Dim newId As Object = cmd.ExecuteScalar()
                    If newId IsNot Nothing Then
                        MessageBox.Show("Đăng ký thành công! Bạn có thể đăng nhập ngay.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Me.Close()
                    Else
                        MessageBox.Show("Đăng ký thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            End Using
        Catch ex As SqlException
            MessageBox.Show("Lỗi khi đăng ký: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub
End Class
