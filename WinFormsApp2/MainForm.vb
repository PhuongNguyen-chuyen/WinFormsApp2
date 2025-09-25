Imports System.Windows.Forms.DataVisualization.Charting
Imports System.Data.SqlClient

Partial Public Class MainForm
    Inherits System.Windows.Forms.Form

    ' Thuộc tính lưu user đăng nhập
    Private _userId As Integer
    Private _fullName As String

    ' Kết nối SQL
    Private connectionString As String = GlobalVariables.ConnectionString

    ' Biến tổng thu nhập
    Public Property TongThuNhapHienCo As Decimal = 0

    ' Nhận tham số từ Đăng nhập
    Public Sub New(userId As Integer, fullName As String)
        InitializeComponent()
        _userId = userId
        _fullName = fullName
    End Sub

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Hệ thống Quản lý chi tiêu"
        Me.WindowState = FormWindowState.Maximized
        MessageBox.Show("Đăng nhập thành công! Xin chào " & _fullName,
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Câu hỏi ngẫu nhiên
        Dim CauHoi() As String = {
            "Hôm nay bạn đã ghi lại khoản thu chi nào chưa?",
            "Bạn có muốn xem báo cáo chi tiêu trong tuần không?",
            "Bạn có muốn xem biến động số dư của bạn không?"
        }
        Dim rand As New Random()
        lblCauHoi1.Text = CauHoi(rand.Next(CauHoi.Length))
        lblCauHoi2.Text = CauHoi(rand.Next(CauHoi.Length))
        lblCauHoi3.Text = CauHoi(rand.Next(CauHoi.Length))

        ' Gắn sự kiện cập nhật số dư và danh mục
        AddHandler GlobalVariables.SoDuThayDoi, AddressOf CapNhatHienThiSoDu
        AddHandler GlobalVariables.DanhMucChiTieuThayDoi, AddressOf CapNhatDanhMucTrenMainForm

        ' Load dữ liệu ban đầu
        TaiSoDuMoiNhat()
        CapNhatHienThiSoDu()
        CapNhatDanhMucTrenMainForm()
    End Sub

    ' LẤY SỐ DƯ MỚI NHẤT TỪ SQL (và cập nhật GlobalVariables.SoDu)
    Private Sub TaiSoDuMoiNhat()
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query As String = "SELECT TOP 1 TongThuNhap FROM ThuNhap ORDER BY NgayCapNhat DESC"
                Using cmd As New SqlCommand(query, conn)
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso result IsNot DBNull.Value Then
                        TongThuNhapHienCo = Convert.ToDecimal(result)
                    Else
                        TongThuNhapHienCo = 0
                    End If
                End Using
            End Using

            GlobalVariables.CapNhatSoDu(TongThuNhapHienCo)
            txtSoTienThucCo.Text = TongThuNhapHienCo.ToString("N0")
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' CẬP NHẬT SỐ DƯ
    Public Sub CapNhatHienThiSoDu()
        txtTongThuNhap.Text = GlobalVariables.SoDu.ToString("N0")

        Dim tongChi As Decimal = 0
        If IsNumeric(txtTongChiTieu.Text) Then tongChi = CDec(txtTongChiTieu.Text)

        Dim soDu As Decimal = GlobalVariables.SoDu - tongChi
        txtSoDu.Text = soDu.ToString("N0")
        txtSoTienThucCo.Text = soDu.ToString("N0")
    End Sub

    ' CẬP NHẬT DANH MỤC
    Public Sub CapNhatDanhMucTrenMainForm()
        Try
            Dim table As DataTable = GlobalVariables.LoadCategories(_userId)

            txtAnUong.Clear()
            txtDiLai.Clear()
            txtHocTap.Clear()
            txtMuaSam.Clear()

            For Each row As DataRow In table.Rows
                Dim tenMuc As String = row("Name").ToString()
                Dim moTa As String = If(row("Description") IsNot DBNull.Value, row("Description").ToString(), "")
                Select Case tenMuc
                    Case "Ăn uống" : txtAnUong.Text = moTa
                    Case "Đi lại" : txtDiLai.Text = moTa
                    Case "Học tập" : txtHocTap.Text = moTa
                    Case "Mua sắm" : txtMuaSam.Text = moTa
                End Select
            Next

            CapNhatTongQuan()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải danh mục chi tiêu: " & ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' MENU
    Private Sub ĐặtLạiMậtKhẩuToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ĐặtLạiMậtKhẩuToolStripMenuItem.Click
        Dim f As New Quenmatkhau()
        f.ShowDialog()
    End Sub

    Private Sub ThôngTinCáNhânToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ThôngTinCáNhânToolStripMenuItem.Click
        Dim f As New Thongtincanhan(_userId)
        f.ShowDialog()
    End Sub

    Private Sub lnkThemMucChiTieu_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkThemMucChiTieu.LinkClicked
        Dim frm As New Danhmucchitieu()
        frm.ShowDialog()
        CapNhatDanhMucTrenMainForm()
    End Sub

    Private Sub MụcChiTiêuToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MụcChiTiêuToolStripMenuItem.Click
        Dim frm As New Danhmucchitieu()
        frm.ShowDialog()
        CapNhatDanhMucTrenMainForm()
    End Sub

    Private Sub ĐăngXuấtToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ĐăngXuấtToolStripMenuItem.Click
        If MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Me.Hide()
            Dim frmLogin As New Dangnhap()
            frmLogin.Show()
        End If
    End Sub

    Private Sub LịchSửGiaoDịchToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LịchSửGiaoDịchToolStripMenuItem.Click
        Dim frm As New LichSuGiaoDich(_userId)
        frm.ShowDialog()
    End Sub

    Private Sub ThốngKêVàBáoCáoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ThốngKêVàBáoCáoToolStripMenuItem.Click
        Dim frm As New Thongkevabaocao(_userId)
        frm.ShowDialog()
    End Sub

    Private Sub GhilaikhoanchiToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles GhilaikhoanchiToolStripMenuItem1.Click
        Dim frm As New Ghilaikhoanchi(Me, _userId)
        frm.ShowDialog()
    End Sub

    Private Sub btnThuNhap_Click(sender As Object, e As EventArgs) Handles btnThuNhap.Click
        Dim frm As New Thunhap(Me)
        frm.ShowDialog()
    End Sub

    ' TÍNH TỔNG QUAN
    Public Sub CapNhatTongQuan()
        txtTongThuNhap.Text = TongThuNhapHienCo.ToString("N0")

        Dim tongChiTieu As Decimal = 0
        If IsNumeric(txtAnUong.Text) Then tongChiTieu += CDec(txtAnUong.Text)
        If IsNumeric(txtDiLai.Text) Then tongChiTieu += CDec(txtDiLai.Text)
        If IsNumeric(txtHocTap.Text) Then tongChiTieu += CDec(txtHocTap.Text)
        If IsNumeric(txtMuaSam.Text) Then tongChiTieu += CDec(txtMuaSam.Text)

        txtTongChiTieu.Text = tongChiTieu.ToString("N0")
        Dim soDu As Decimal = TongThuNhapHienCo - tongChiTieu
        txtSoDu.Text = soDu.ToString("N0")
        txtSoTienThucCo.Text = soDu.ToString("N0")
    End Sub

    Private Sub PhânLoạiTiềnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PhânLoạiTiềnToolStripMenuItem.Click
        Dim frm As New Phanloaitien(Me, _userId)
        frm.ShowDialog()
    End Sub
End Class
