Imports System.Data.SqlClient

Public Class Phanloaitien
    Inherits Form

    ' Connection string - chỉnh lại nếu cần giống MainForm của bạn
    Private ReadOnly connectionString As String = "Data Source=MINHPHUONG\SQLEXPRESS;Initial Catalog=QLChiTieu;Integrated Security=True"

    Private _main As MainForm
    Private _userId As Integer
    Private _total As Decimal = 0D

    ' dynamic controls map: CategoryId -> (nud, txtAmount)
    Private ReadOnly controlsMap As New Dictionary(Of Integer, (nud As NumericUpDown, txt As TextBox))
    Private ReadOnly prevPercent As New Dictionary(Of Integer, Decimal)

    Public Sub New(main As MainForm, userId As Integer)
        InitializeComponent()
        _main = main
        _userId = userId
    End Sub

    Private Sub Phanloaitien_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Lấy tổng tiền thực có từ MainForm (dùng property)
        Try
            _total = _main.TongThuNhapHienCo
        Catch
            _total = 0
        End Try
        txtTotal.Text = _total.ToString("N0")
        LoadCategoriesAndBuildUI()
        UpdateTotalPercentLabel()
        AddHandler btnSave.Click, AddressOf BtnSave_Click
        AddHandler btnReset.Click, AddressOf BtnReset_Click
        AddHandler btnClose.Click, AddressOf BtnClose_Click
    End Sub

    Private Sub LoadCategoriesAndBuildUI()
        controlsMap.Clear()
        prevPercent.Clear()
        tblCategories.Controls.Clear()
        tblCategories.RowStyles.Clear()
        tblCategories.RowCount = 0

        Dim dt As New DataTable()
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                ' Lấy danh mục — gồm category của tất cả users (hoặc gán UserId nếu có)
                Dim sql As String = "SELECT CategoryId, [Name] FROM Categories ORDER BY [Name]"
                Using cmd As New SqlCommand(sql, conn)
                    Using da As New SqlDataAdapter(cmd)
                        da.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi lấy danh mục: " & ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

        ' Build header row labels (Name | % | Số tiền)
        Dim headerName As New Label() With {
            .Text = "Mục chi tiêu",
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0!, FontStyle.Bold),
            .Padding = New Padding(3)
        }
        Dim headerPercent As New Label() With {
            .Text = "% phân bổ",
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0!, FontStyle.Bold),
            .Padding = New Padding(3)
        }
        Dim headerAmount As New Label() With {
            .Text = "Số tiền (VNĐ)",
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0!, FontStyle.Bold),
            .Padding = New Padding(3)
        }

        tblCategories.RowCount = tblCategories.RowCount + 1
        tblCategories.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tblCategories.Controls.Add(headerName, 0, 0)
        tblCategories.Controls.Add(headerPercent, 1, 0)
        tblCategories.Controls.Add(headerAmount, 2, 0)

        ' For each category add a row
        Dim rowIndex As Integer = 1
        For Each r As DataRow In dt.Rows
            Dim catId As Integer = Convert.ToInt32(r("CategoryId"))
            Dim catName As String = r("Name").ToString()

            ' controls
            Dim lbl As New Label() With {
                .Text = catName,
                .AutoSize = True,
                .Padding = New Padding(3)
            }
            Dim nud As New NumericUpDown() With {
                .Minimum = 0,
                .Maximum = 100,
                .DecimalPlaces = 2,
                .Increment = Convert.ToDecimal(0.5),
                .Width = 100
            }
            Dim txtAmt As New TextBox() With {
                .ReadOnly = True,
                .Width = 150
            }

            ' if there is previously saved allocation, load percentage
            Dim savedPercent As Decimal = 0D
            Try
                Using conn As New SqlConnection(connectionString)
                    conn.Open()
                    Dim q2 As String = "SELECT TOP 1 Percentage FROM CategoryAllocation WHERE UserId = @u AND CategoryId = @c ORDER BY UpdatedAt DESC"
                    Using cmd2 As New SqlCommand(q2, conn)
                        cmd2.Parameters.AddWithValue("@u", _userId)
                        cmd2.Parameters.AddWithValue("@c", catId)
                        Dim obj = cmd2.ExecuteScalar()
                        If obj IsNot Nothing AndAlso Not IsDBNull(obj) Then
                            savedPercent = Convert.ToDecimal(obj)
                        End If
                    End Using
                End Using
            Catch
                savedPercent = 0D
            End Try

            nud.Value = Math.Min(nud.Maximum, Math.Max(nud.Minimum, savedPercent))
            prevPercent(catId) = nud.Value

            AddHandler nud.ValueChanged, Sub(s, ev) Nud_ValueChanged(catId, nud)
            ' add to map
            controlsMap(catId) = (nud, txtAmt)

            ' add row to table
            tblCategories.RowCount = tblCategories.RowCount + 1
            tblCategories.RowStyles.Add(New RowStyle(SizeType.AutoSize))
            tblCategories.Controls.Add(lbl, 0, rowIndex)
            tblCategories.Controls.Add(nud, 1, rowIndex)
            tblCategories.Controls.Add(txtAmt, 2, rowIndex)

            rowIndex += 1
        Next

        ' recalc to fill amounts initially
        RecalculateAllAmounts()
    End Sub

    Private Sub Nud_ValueChanged(catId As Integer, nud As NumericUpDown)
        ' Kiểm tra tổng phần trăm
        Dim total As Decimal = 0D
        For Each kv In controlsMap
            total += kv.Value.nud.Value
        Next

        If total > 100D Then
            ' rollback to previous value
            If prevPercent.ContainsKey(catId) Then
                Dim pv = prevPercent(catId)
                nud.Value = pv
            Else
                nud.Value = 0
            End If
            MessageBox.Show("Tổng phần trăm không được vượt quá 100%. Vui lòng điều chỉnh.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' update prev
        prevPercent(catId) = nud.Value

        ' recalc amounts
        RecalculateAllAmounts()
    End Sub

    Private Sub RecalculateAllAmounts()
        Dim sumPercent As Decimal = 0D
        For Each kv In controlsMap
            Dim catId As Integer = kv.Key
            Dim nud = kv.Value.nud
            Dim txt = kv.Value.txt
            Dim pct As Decimal = nud.Value
            sumPercent += pct
            Dim amount As Decimal = Math.Round(_total * pct / 100D, 2)
            txt.Text = amount.ToString("N0")
        Next
        lblTotalPercent.Text = $"Tổng %: {sumPercent.ToString("F2")}%"
    End Sub

    Private Sub BtnSave_Click(sender As Object, e As EventArgs)
        ' Lưu mọi phân bổ vào bảng CategoryAllocation (delete old -> insert new)
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Using tr = conn.BeginTransaction()
                    Using cmdDel As New SqlCommand("DELETE FROM CategoryAllocation WHERE UserId = @u", conn, tr)
                        cmdDel.Parameters.AddWithValue("@u", _userId)
                        cmdDel.ExecuteNonQuery()
                    End Using

                    Using cmdIns As New SqlCommand("INSERT INTO CategoryAllocation(UserId, CategoryId, Percentage, Amount, UpdatedAt) VALUES(@u, @c, @p, @a, GETDATE())", conn, tr)
                        cmdIns.Parameters.Add("@u", SqlDbType.Int)
                        cmdIns.Parameters.Add("@c", SqlDbType.Int)
                        cmdIns.Parameters.Add("@p", SqlDbType.Decimal)
                        cmdIns.Parameters.Add("@a", SqlDbType.Decimal)

                        For Each kv In controlsMap
                            Dim cid = kv.Key
                            Dim pct = kv.Value.nud.Value
                            Dim amount = Decimal.Parse(kv.Value.txt.Text.Replace(",", "").Trim())
                            cmdIns.Parameters("@u").Value = _userId
                            cmdIns.Parameters("@c").Value = cid
                            cmdIns.Parameters("@p").Value = pct
                            cmdIns.Parameters("@a").Value = amount
                            cmdIns.ExecuteNonQuery()
                        Next
                    End Using

                    tr.Commit()
                End Using
            End Using

            ' Sau khi lưu: cập nhật MainForm (để hiển thị)
            ' Cập nhật tổng tiền (giữ nguyên)
            _main.TongThuNhapHienCo = _total
            _main.CapNhatTongQuan()
            ' Cập nhật danh mục trên MainForm (nếu MainForm đọc Description từ DB/GlobalVariables thì gọi lại)
            Try
                _main.CapNhatDanhMucTrenMainForm()
            Catch
                ' không quan trọng nếu không có
            End Try

            MessageBox.Show("Lưu phân bổ thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Lỗi khi lưu phân bổ: " & ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnReset_Click(sender As Object, e As EventArgs)
        ' reset UI và xóa phân bổ trong DB cho user này
        If MessageBox.Show("Bạn có chắc muốn xóa tất cả phân bổ đã lưu cho người dùng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Using cmdDel As New SqlCommand("DELETE FROM CategoryAllocation WHERE UserId = @u", conn)
                    cmdDel.Parameters.AddWithValue("@u", _userId)
                    cmdDel.ExecuteNonQuery()
                End Using
            End Using

            ' reset UI nud to 0
            For Each kv In controlsMap
                kv.Value.nud.Value = 0
                kv.Value.txt.Text = "0"
            Next
            UpdateTotalPercentLabel()
            MessageBox.Show("Đã xóa phân bổ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Lỗi khi xóa phân bổ: " & ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnClose_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    Private Sub UpdateTotalPercentLabel()
        Dim sum As Decimal = 0D
        For Each kv In controlsMap
            sum += kv.Value.nud.Value
        Next
        lblTotalPercent.Text = $"Tổng %: {sum.ToString("F2")}%"
    End Sub

End Class
