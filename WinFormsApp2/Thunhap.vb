Imports System.Data.SqlClient

Public Class Thunhap
    Private mainForm As MainForm
    Private connectionString As String = GlobalVariables.ConnectionString

    Public Sub New(frm As MainForm)
        InitializeComponent()
        mainForm = frm
    End Sub

    Private Sub Thunhap_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TaiThuNhapGanNhat()
    End Sub

    Private Sub TaiThuNhapGanNhat()
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query As String = "SELECT TOP 1 SoTienMoi, SoDuCu, TongThuNhap FROM ThuNhap ORDER BY NgayCapNhat DESC"
                Using cmd As New SqlCommand(query, conn)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            txtSoTienMoi.Text = ""
                            txtSoDuCu.Text = reader("SoDuCu").ToString()
                            txtTongThuNhapHienTai.Text = reader("TongThuNhap").ToString()
                        Else
                            txtSoTienMoi.Text = ""
                            txtSoDuCu.Text = "0"
                            txtTongThuNhapHienTai.Text = "0"
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải thu nhập: " & ex.Message)
        End Try
    End Sub

    Private Sub btnCapNhat_Click(sender As Object, e As EventArgs) Handles btnCapNhat.Click
        If Not IsNumeric(txtSoTienMoi.Text) Then
            MessageBox.Show("Vui lòng nhập số tiền hợp lệ!")
            Return
        End If

        Dim soTienMoi As Decimal = CDec(txtSoTienMoi.Text)
        Dim soDuCu As Decimal = CDec(txtSoDuCu.Text)
        Dim tongThuNhapMoi As Decimal = soTienMoi + soDuCu

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query As String = "INSERT INTO ThuNhap (SoTienMoi, SoDuCu, TongThuNhap, NgayCapNhat) 
                                       VALUES (@SoTienMoi, @SoDuCu, @TongThuNhap, GETDATE())"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@SoTienMoi", soTienMoi)
                    cmd.Parameters.AddWithValue("@SoDuCu", soDuCu)
                    cmd.Parameters.AddWithValue("@TongThuNhap", tongThuNhapMoi)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            txtSoDuCu.Text = tongThuNhapMoi.ToString()
            txtTongThuNhapHienTai.Text = tongThuNhapMoi.ToString()

            ' Update MainForm + Global
            mainForm.TongThuNhapHienCo = tongThuNhapMoi
            mainForm.CapNhatTongQuan()
            GlobalVariables.CapNhatSoDu(tongThuNhapMoi)

            MessageBox.Show("Cập nhật thu nhập thành công!")
        Catch ex As Exception
            MessageBox.Show("Lỗi khi lưu dữ liệu: " & ex.Message)
        End Try
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Me.Close()
    End Sub
End Class
