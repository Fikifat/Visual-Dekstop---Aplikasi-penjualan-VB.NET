Imports MySql.Data.MySqlClient

Public Class AuthModel

    Public Function Login(username As String, password As String) As DataRow
        Dim dt As New DataTable()

        Try
            Using conn = Koneksi.OpenConnection()
                If conn Is Nothing Then Return Nothing

                Dim sql As String =
                    "SELECT id, username, fullname, role " &
                    "FROM users " &
                    "WHERE username=@u AND password_hash = SHA2(@p, 256) " &
                    "LIMIT 1"

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@u", username.Trim())
                    cmd.Parameters.AddWithValue("@p", password)

                    Using da As New MySqlDataAdapter(cmd)
                        da.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Login error: " & ex.Message)
        End Try

        If dt.Rows.Count = 1 Then
            Return dt.Rows(0)
        End If

        Return Nothing
    End Function

    Public Function Register(username As String, fullname As String, password As String, role As String) As Boolean
        Try
            Using conn = Koneksi.OpenConnection()
                If conn Is Nothing Then Return False

                ' cek username sudah ada?
                Dim cekSql As String = "SELECT COUNT(*) FROM users WHERE username=@u"
                Using cekCmd As New MySqlCommand(cekSql, conn)
                    cekCmd.Parameters.AddWithValue("@u", username.Trim())
                    Dim exists = Convert.ToInt32(cekCmd.ExecuteScalar())
                    If exists > 0 Then
                        MessageBox.Show("Username sudah dipakai.")
                        Return False
                    End If
                End Using

                ' insert user baru
                Dim sql As String =
                    "INSERT INTO users(username, fullname, password_hash, role) " &
                    "VALUES(@u, @f, SHA2(@p,256), @r)"

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@u", username.Trim())
                    cmd.Parameters.AddWithValue("@f", fullname.Trim())
                    cmd.Parameters.AddWithValue("@p", password)
                    cmd.Parameters.AddWithValue("@r", role)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            Return True
        Catch ex As Exception
            MessageBox.Show("Register error: " & ex.Message)
            Return False
        End Try
    End Function

End Class
