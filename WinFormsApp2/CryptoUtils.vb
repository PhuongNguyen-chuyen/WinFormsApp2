Imports System.Security.Cryptography
Imports System.Text

Module CryptoUtils
    ' Trả về byte[] SHA256
    Public Function HashPassword(password As String) As Byte()
        Using sha As SHA256 = SHA256.Create()
            Return sha.ComputeHash(Encoding.UTF8.GetBytes(password))
        End Using
    End Function
End Module
