Imports System.Text.RegularExpressions
Imports System.Data.SqlClient

Public Class Quenmatkhau
    Private connectionString As String =
        "Data Source=MINHPHUONG\SQLEXPRESS;Initial Catalog=QLChiTieu;Integrated Security=True"

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim username As String = txtUsername.Text.Trim()
        Dim email As String = txtEmail.Text.Trim()

        ' --- Kiểm tra dữ liệu nhập ---
        If username = "" Then
            MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUsername.Focus()
            Exit Sub
        End If

        If email = "" Then
            MessageBox.Show("Vui lòng nhập email!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtEmail.Focus()
            Exit Sub
        End If

        Dim regex As New Regex("^[\w\.-]+@[\w\.-]+\.\w+$")
        If Not regex.IsMatch(email) Then
            MessageBox.Show("Email không hợp lệ!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtEmail.Focus()
            Exit Sub
        End If

        ' --- Bắt đầu xử lý ---
        Using conn As New SqlConnection(connectionString)
            Try
                conn.Open()

                ' Kiểm tra xem user có tồn tại hay không
                Dim checkQuery As String = "SELECT COUNT(*) FROM Users WHERE Username=@u AND Email=@e"
                Dim exists As Integer
                Using cmd As New SqlCommand(checkQuery, conn)
                    cmd.Parameters.Add("@u", SqlDbType.NVarChar, 50).Value = username
                    cmd.Parameters.Add("@e", SqlDbType.NVarChar, 100).Value = email
                    exists = Convert.ToInt32(cmd.ExecuteScalar())
                End Using

                If exists = 0 Then
                    MessageBox.Show("Không tìm thấy người dùng với thông tin đã nhập!",
                                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                ' Nhập mật khẩu mới
                Dim newPass As String = InputBox("Nhập mật khẩu mới:", "Đặt lại mật khẩu")
                If String.IsNullOrWhiteSpace(newPass) Then
                    MessageBox.Show("Mật khẩu mới không được để trống!",
                                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                ' Gọi Stored Procedure sp_ResetPassword
                Using cmd As New SqlCommand("sp_ResetPassword", conn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@Username", username.Trim())
                    cmd.Parameters.AddWithValue("@Email", email.Trim())
                    cmd.Parameters.AddWithValue("@NewPassword", newPass.Trim())
                    cmd.ExecuteNonQuery()
                End Using

                MessageBox.Show("Đặt lại mật khẩu thành công! Bạn có thể đăng nhập bằng mật khẩu mới.",
                                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()

            Catch ex As Exception
                MessageBox.Show("Lỗi kết nối/SQL: " & ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub
End Class
