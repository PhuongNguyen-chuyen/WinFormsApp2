Imports System.Data.SqlClient
Imports System.Text
Imports System.IO
Imports System.Drawing.Printing

Public Class Thongkevabaocao
    Private ReadOnly _userId As Integer
    Private printFont As Font
    Private printOffsetY As Integer
    Private currentPrintRow As Integer

    Public Sub New(userId As Integer)
        InitializeComponent()
        _userId = userId
    End Sub

    Private Sub Thongkevabaocao_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Format datepickers
        dtpNgay.Format = DateTimePickerFormat.Short
        dtpThang.Format = DateTimePickerFormat.Custom
        dtpThang.CustomFormat = "MM/yyyy"
        dtpNam.Format = DateTimePickerFormat.Custom
        dtpNam.CustomFormat = "yyyy"

        ' Load danh mục cho combobox
        Try
            Dim dt As DataTable = GlobalVariables.LoadCategories(_userId)
            cboMucChiTieu.DataSource = dt
            cboMucChiTieu.DisplayMember = "Name"
            cboMucChiTieu.ValueMember = "CategoryId"
            cboMucChiTieu.SelectedIndex = -1
        Catch ex As Exception
            MessageBox.Show("Lỗi load danh mục: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        ' DataGridView setup để không bị lặp cột
        dgvBaocao.AutoGenerateColumns = True
    End Sub

    Private Sub btnXemBaoCao_Click(sender As Object, e As EventArgs) Handles btnXemBaoCao.Click
        ' Build query + parameters
        Dim sql = "SELECT NgayChi, SoTien, GhiChu, CategoryId FROM KhoanChi WHERE UserId = @UserId"
        Dim parameters As New List(Of SqlParameter) From {New SqlParameter("@UserId", _userId)}

        If rdoNgay.Checked Then
            sql &= " AND CONVERT(DATE, NgayChi) = @Ngay"
            parameters.Add(New SqlParameter("@Ngay", dtpNgay.Value.Date))
        ElseIf rdoThang.Checked Then
            sql &= " AND MONTH(NgayChi) = @Thang AND YEAR(NgayChi) = @Nam"
            parameters.Add(New SqlParameter("@Thang", dtpThang.Value.Month))
            parameters.Add(New SqlParameter("@Nam", dtpThang.Value.Year))
        ElseIf rdoNam.Checked Then
            sql &= " AND YEAR(NgayChi) = @Nam"
            parameters.Add(New SqlParameter("@Nam", dtpNam.Value.Year))
        End If

        If cboMucChiTieu.SelectedValue IsNot Nothing AndAlso IsNumeric(cboMucChiTieu.SelectedValue) Then
            sql &= " AND CategoryId = @CategoryId"
            parameters.Add(New SqlParameter("@CategoryId", Convert.ToInt32(cboMucChiTieu.SelectedValue)))
        End If

        sql &= " ORDER BY NgayChi"

        Try
            Dim dt As New DataTable()
            Using conn As New SqlConnection(GlobalVariables.ConnectionString)
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddRange(parameters.ToArray())
                    Using da As New SqlDataAdapter(cmd)
                        da.Fill(dt)
                    End Using
                End Using
            End Using

            ' FIX lặp cột
            dgvBaocao.DataSource = Nothing
            dgvBaocao.Columns.Clear()
            dgvBaocao.DataSource = dt

            ' Tính tổng, nhiều nhất, ít nhất, tổng khoản
            Dim tongChi As Decimal = 0
            Dim tongKhoan As Integer = dt.Rows.Count
            Dim maxChi As Decimal = 0
            Dim minChi As Decimal = Decimal.MaxValue

            For Each r As DataRow In dt.Rows
                Dim v As Decimal = 0
                If Decimal.TryParse(Convert.ToString(r("SoTien")), v) Then
                    tongChi += v
                    If v > maxChi Then maxChi = v
                    If v < minChi Then minChi = v
                End If
            Next

            txtTongChi.Text = tongChi.ToString("N0")
            txtTongKhoan.Text = tongKhoan.ToString()
            txtNhieuNhat.Text = If(tongKhoan > 0, maxChi.ToString("N0"), "")
            txtItNhat.Text = If(tongKhoan > 0, minChi.ToString("N0"), "")
        Catch ex As Exception
            MessageBox.Show("Lỗi khi lấy báo cáo: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' === Xuất CSV (mở bằng Excel) ===
    Private Sub btnXuatExcel_Click(sender As Object, e As EventArgs) Handles btnXuatExcel.Click
        If dgvBaocao.Rows.Count = 0 Then
            MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Using sfd As New SaveFileDialog()
            sfd.Filter = "CSV (Comma delimited)|*.csv"
            sfd.FileName = "BaoCao.csv"
            If sfd.ShowDialog() <> DialogResult.OK Then Return

            Try
                ' UTF-8 w/ BOM để Excel hiển thị tiếng Việt đúng
                Using sw As New StreamWriter(sfd.FileName, False, New UTF8Encoding(True))
                    ' Header
                    Dim headers As New List(Of String)
                    For Each col As DataGridViewColumn In dgvBaocao.Columns
                        headers.Add(QuoteCSV(col.HeaderText))
                    Next
                    sw.WriteLine(String.Join(",", headers))

                    ' Rows
                    For Each row As DataGridViewRow In dgvBaocao.Rows
                        If Not row.IsNewRow Then
                            Dim fields As New List(Of String)
                            For Each col As DataGridViewColumn In dgvBaocao.Columns
                                Dim val = If(row.Cells(col.Index).Value, "")
                                fields.Add(QuoteCSV(Convert.ToString(val)))
                            Next
                            sw.WriteLine(String.Join(",", fields))
                        End If
                    Next
                End Using

                MessageBox.Show("Xuất CSV thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Lỗi khi xuất CSV: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Function QuoteCSV(value As String) As String
        ' Escape " bằng "" và wrap toàn bộ bằng "
        If value Is Nothing Then value = ""
        value = value.Replace("""", """""")
        Return $"""{value}"""
    End Function

    ' === In báo cáo (đơn giản) ===
    Private Sub btnIn_Click(sender As Object, e As EventArgs) Handles btnIn.Click
        If dgvBaocao.Rows.Count = 0 Then
            MessageBox.Show("Không có dữ liệu để in.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Using pd As New PrintDialog()
            PrintDocument1.DefaultPageSettings.Margins = New Margins(40, 40, 40, 40)
            pd.Document = PrintDocument1
            If pd.ShowDialog() = DialogResult.OK Then
                printFont = New Font("Segoe UI", 10)
                currentPrintRow = 0
                PrintDocument1.Print()
            End If
        End Using
    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim g = e.Graphics
        Dim x As Integer = e.MarginBounds.Left
        Dim y As Integer = e.MarginBounds.Top
        Dim lineHeight As Integer = CInt(printFont.GetHeight(e.Graphics) + 6)

        ' Title
        g.DrawString("BÁO CÁO CHI TIÊU", New Font("Segoe UI", 12, FontStyle.Bold), Brushes.Black, x, y)
        y += lineHeight * 2

        ' Header
        For Each col As DataGridViewColumn In dgvBaocao.Columns
            g.DrawString(col.HeaderText, printFont, Brushes.Black, x, y)
            x += 150 ' column width approx
        Next
        x = e.MarginBounds.Left
        y += lineHeight

        ' Rows
        While currentPrintRow < dgvBaocao.Rows.Count
            Dim row As DataGridViewRow = dgvBaocao.Rows(currentPrintRow)
            If Not row.IsNewRow Then
                For Each col As DataGridViewColumn In dgvBaocao.Columns
                    Dim text = If(row.Cells(col.Index).Value, "").ToString()
                    g.DrawString(text, printFont, Brushes.Black, x, y)
                    x += 150
                Next
                x = e.MarginBounds.Left
                y += lineHeight
            End If
            currentPrintRow += 1

            If y + lineHeight > e.MarginBounds.Bottom Then
                e.HasMorePages = True
                Return
            End If
        End While

        e.HasMorePages = False
    End Sub

    Private Sub btnDong_Click(sender As Object, e As EventArgs) Handles btnDong.Click
        Me.Close()
    End Sub

End Class
