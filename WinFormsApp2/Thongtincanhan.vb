Imports System.Text.RegularExpressions
Imports System.Data.SqlClient

Public Class Thongtincanhan
    Inherits Form

    Private connectionString As String =
        "Data Source=MINHPHUONG\SQLEXPRESS;Initial Catalog=QLChiTieu;Integrated Security=True"

    Private _userId As Integer

    Public Sub New(userId As Integer)
        InitializeComponent()
        _userId = userId
        picAvatar.SizeMode = PictureBoxSizeMode.StretchImage
    End Sub

    ' -------------------- LOAD DATA --------------------
    Private Sub Thongtincanhan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Using cmd As New SqlCommand("SELECT FullName, Email, Phone, BirthDate FROM Users WHERE UserId=@UserId", conn)
                    cmd.Parameters.AddWithValue("@UserId", _userId)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            If Not IsDBNull(reader("FullName")) Then txtHoTen.Text = reader("FullName").ToString()
                            If Not IsDBNull(reader("Email")) Then txtEmail.Text = reader("Email").ToString()
                            If Not IsDBNull(reader("Phone")) Then txtSDT.Text = reader("Phone").ToString()
                            If Not IsDBNull(reader("BirthDate")) Then dtpNgaySinh.Value = CDate(reader("BirthDate"))
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        ' Luôn đặt ảnh mặc định từ Resources
        picAvatar.Image = My.Resources.z6920786772332_b7080bcc7ae9e86809bceae1ac36d9e5
    End Sub

    ' -------------------- CẬP NHẬT --------------------
    Private Sub btnCapNhat_Click(sender As Object, e As EventArgs) Handles btnCapNhat.Click
        Dim hoTen As String = txtHoTen.Text.Trim()
        Dim email As String = txtEmail.Text.Trim()
        Dim soDienThoai As String = txtSDT.Text.Trim()
        Dim ngaySinh As Date = dtpNgaySinh.Value

        If hoTen = "" Then
            MessageBox.Show("Vui lòng nhập Họ tên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtHoTen.Focus()
            Return
        End If
        If Not Regex.IsMatch(email, "^[^@\s]+@[^@\s]+\.[^@\s]+$") Then
            MessageBox.Show("Email không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtEmail.Focus()
            Return
        End If
        If Not Regex.IsMatch(soDienThoai, "^\d{10}$") Then
            MessageBox.Show("Số điện thoại phải đủ 10 chữ số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtSDT.Focus()
            Return
        End If

        ' Update vào SQL (bỏ Avatar, vì ta dùng mặc định)
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Using cmd As New SqlCommand("UPDATE Users SET FullName=@FullName, Email=@Email, Phone=@Phone, BirthDate=@BirthDate WHERE UserId=@UserId", conn)
                    cmd.Parameters.AddWithValue("@UserId", _userId)
                    cmd.Parameters.AddWithValue("@FullName", hoTen)
                    cmd.Parameters.AddWithValue("@Email", email)
                    cmd.Parameters.AddWithValue("@Phone", soDienThoai)
                    cmd.Parameters.AddWithValue("@BirthDate", ngaySinh)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi cập nhật vào DB: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnHuy_Click(sender As Object, e As EventArgs) Handles btnHuy.Click
        Me.Close()
    End Sub
End Class
