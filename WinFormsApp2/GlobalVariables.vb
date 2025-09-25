Imports System.Data.SqlClient

Public Module GlobalVariables
    ' Connection String
    Public ConnectionString As String = "Data Source=MINHPHUONG\SQLEXPRESS;Initial Catalog=QLChiTieu;Integrated Security=True"

    ' Lưu thông tin user đăng nhập
    Public UserId As Integer = 0
    Public FullName As String = ""

    ' Số dư toàn cục và event
    Public SoDu As Decimal = 0
    Public Event SoDuThayDoi()

    ' Event khi danh mục thay đổi
    Public Event DanhMucChiTieuThayDoi()

    Public Sub CapNhatSoDu(soDuMoi As Decimal)
        SoDu = soDuMoi
        RaiseEvent SoDuThayDoi()
    End Sub

    ' Load Categories
    Public Function LoadCategories(userId As Integer) As DataTable
        Dim dt As New DataTable()
        Try
            Using conn As New SqlConnection(ConnectionString)
                conn.Open()
                Dim sql As String = "SELECT CategoryId, Name, Description, UserId 
                                     FROM Categories 
                                     WHERE UserId IS NULL OR UserId = @UserId 
                                     ORDER BY Name"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@UserId", userId)
                    Using da As New SqlDataAdapter(cmd)
                        da.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi load danh mục: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return dt
    End Function

    ' Thêm danh mục
    Public Sub ThemDanhMuc(userId As Integer, name As String, description As String)
        Try
            Using conn As New SqlConnection(ConnectionString)
                conn.Open()
                Dim sql As String = "INSERT INTO Categories(UserId, Name, Description) 
                                     VALUES(@UserId, @Name, @Description)"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@UserId", If(userId = 0, CType(DBNull.Value, Object), userId))
                    cmd.Parameters.AddWithValue("@Name", name)
                    cmd.Parameters.AddWithValue("@Description", description)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            RaiseEvent DanhMucChiTieuThayDoi()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi thêm danh mục: " & ex.Message)
        End Try
    End Sub

    ' Sửa danh mục
    Public Sub SuaDanhMuc(categoryId As Integer, name As String, description As String)
        Try
            Using conn As New SqlConnection(ConnectionString)
                conn.Open()
                Dim sql As String = "UPDATE Categories SET Name=@Name, Description=@Description WHERE CategoryId=@CategoryId"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@CategoryId", categoryId)
                    cmd.Parameters.AddWithValue("@Name", name)
                    cmd.Parameters.AddWithValue("@Description", description)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            RaiseEvent DanhMucChiTieuThayDoi()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi sửa danh mục: " & ex.Message)
        End Try
    End Sub

    ' Xóa danh mục
    Public Sub XoaDanhMuc(categoryId As Integer)
        Try
            Using conn As New SqlConnection(ConnectionString)
                conn.Open()
                Dim sql As String = "DELETE FROM Categories WHERE CategoryId=@CategoryId"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@CategoryId", categoryId)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            RaiseEvent DanhMucChiTieuThayDoi()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi xóa danh mục: " & ex.Message)
        End Try
    End Sub
End Module
