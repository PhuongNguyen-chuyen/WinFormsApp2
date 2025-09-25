Imports System.Data.SqlClient

Public Class LichSuGiaoDich
    Private _userId As Integer

    Public Sub New(userId As Integer)
        InitializeComponent()
        _userId = userId
    End Sub

    Private Sub LichSuGiaoDich_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadLichSu()
    End Sub

    Private Sub LoadLichSu()
        Dim sql As String = "SELECT NgayChi, GhiChu, SoTien 
                             FROM KhoanChi 
                             WHERE UserId=@UserId 
                             ORDER BY NgayChi DESC"

        Try
            Using conn As New SqlConnection(GlobalVariables.ConnectionString)
                conn.Open()
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@UserId", _userId)
                    Dim da As New SqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    da.Fill(dt)

                    dgvLichSu.AutoGenerateColumns = True
                    dgvLichSu.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải lịch sử: " & ex.Message)
        End Try
    End Sub

    Private Sub btnQuayLai_Click(sender As Object, e As EventArgs) Handles btnQuayLai.Click
        Me.Close()
    End Sub
End Class
