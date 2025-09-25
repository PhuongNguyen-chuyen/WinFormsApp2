Imports System.Data.SqlClient

Public Class Dangnhap
    Inherits System.Windows.Forms.Form

    Private connectionString As String = "Data Source=MINHPHUONG\SQLEXPRESS;Initial Catalog=QLChiTieu;Integrated Security=True"

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text.Trim()

        If username = "" Or password = "" Then
            MessageBox.Show("Vui lòng nhập đầy đủ Tên đăng nhập và Mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                Using cmd As New SqlCommand("sp_LoginUser", conn)
                    cmd.CommandType = CommandType.StoredProcedure

                    ' Thêm tham số rõ ràng NVARCHAR để tránh mismatch
                    cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username
                    cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = password

                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.HasRows Then
                            reader.Read()
                            Dim userId As Integer = Convert.ToInt32(reader("UserId"))
                            Dim fullName As String = If(reader.IsDBNull(reader.GetOrdinal("FullName")), "", reader("FullName").ToString())

                            MessageBox.Show("Đăng nhập thành công! Xin chào " & fullName, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)

                            Dim mainForm As New MainForm(userId, fullName)
                            mainForm.Show()
                            Me.Hide()
                        Else
                            MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi kết nối CSDL: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub

    Private Sub lnkRegister_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkRegister.LinkClicked
        Dangki.Show()
    End Sub

    Private Sub lnkForgot_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkForgot.LinkClicked
        Quenmatkhau.Show()
    End Sub
End Class
