Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class frmLogin

    Dim Interval As Integer

    Sub Reset()
        Interval = 0
        Timer1.Enabled = True
        Timer1.Start()
    End Sub

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call Reset()
        TxtPass.PasswordChar = "*"c
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If Interval = 100 Then
            Interval = 0
            ProgressBar1.Value = Interval
        Else
            Interval += 10
            ProgressBar1.Value = Interval
        End If
    End Sub

    ' ==== LOGIN ====
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim userKey As String = TxtUserName.Text.Trim()
        Dim pass As String = TxtPass.Text.Trim()

        If userKey = "" Then userKey = TxtUserID.Text.Trim()

        If userKey = "" OrElse pass = "" Then
            MessageBox.Show("UserID/Username dan Password wajib diisi!", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Using conn = Koneksi.OpenConnection()
                If conn Is Nothing Then Exit Sub

                Dim sql As String =
                "SELECT id, username, fullname, password_hash, role " &
                "FROM users " &
                "WHERE username=@k OR id=@id " &
                "LIMIT 1"

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@k", userKey)

                    Dim idInt As Integer = 0
                    Integer.TryParse(userKey, idInt)
                    cmd.Parameters.AddWithValue("@id", idInt)

                    Using rd = cmd.ExecuteReader()
                        If Not rd.Read() Then
                            MessageBox.Show("UserID / Username tidak ditemukan!", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Exit Sub
                        End If

                        Dim dbId As Integer = Convert.ToInt32(rd("id"))
                        Dim dbUsername As String = rd("username").ToString()
                        Dim dbFullname As String = rd("fullname").ToString()
                        Dim dbPass As String = rd("password_hash").ToString()
                        Dim dbRole As String = rd("role").ToString()

                        Dim ok As Boolean = False

                        If dbPass.Length = 64 AndAlso IsHex(dbPass) Then
                            ok = (Sha256Hex(pass).ToLower() = dbPass.ToLower())
                        Else
                            ok = (pass = dbPass)
                        End If

                        If Not ok Then
                            MessageBox.Show("UserID / Password salah!", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            TxtPass.Clear()
                            TxtPass.Focus()
                            Exit Sub
                        End If

                        SessionUser.UserId = dbId
                        SessionUser.Username = dbUsername
                        SessionUser.Fullname = dbFullname
                        SessionUser.Role = dbRole
                    End Using
                End Using
            End Using

            ' ✅ Notifikasi sukses (koneksi + login)
            MessageBox.Show(
                "Koneksi ke database berhasil!" & vbCrLf &
                "Login berhasil. Selamat datang, " & SessionUser.Fullname & " (" & SessionUser.Role & ").",
                "Sukses",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )

            ' ✅ lanjut ke main.vb (supaya buka frmUtama)
            Me.DialogResult = DialogResult.OK
            Me.Close()


        Catch ex As Exception
            MessageBox.Show("Login error: " & ex.Message, "Login", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    ' ==== helper SHA256 ====
    Private Function Sha256Hex(input As String) As String
        Using sha = SHA256.Create()
            Dim bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input))
            Dim sb As New StringBuilder()
            For Each b In bytes
                sb.Append(b.ToString("x2"))
            Next
            Return sb.ToString()
        End Using
    End Function

    Private Function IsHex(s As String) As Boolean
        For Each c As Char In s
            If Not Uri.IsHexDigit(c) Then Return False
        Next
        Return True
    End Function

    ' ===== efek UI kamu (tetap) =====
    Private Sub Label1_MouseLeave(sender As Object, e As EventArgs) Handles Label1.MouseLeave
        Label1.ForeColor = Color.Black
    End Sub

    Private Sub Label1_MouseMove(sender As Object, e As EventArgs) Handles Label1.MouseMove
        Label1.ForeColor = Color.FromArgb(255, 156, 89) ' NOTE: 1566 itu kebesaran, aku betulin jadi 156
    End Sub

    Private Sub TxtUserID_MouseMove(sender As Object, e As EventArgs) Handles TxtUserID.MouseMove
        TxtUserID.BackColor = Color.FromArgb(255, 255, 89)
        TxtUserID.ForeColor = Color.White
    End Sub

    Private Sub TxtUserID_MouseLeave(sender As Object, e As EventArgs) Handles TxtUserID.MouseLeave
        TxtUserID.BackColor = Color.White
        TxtUserID.ForeColor = Color.Black
    End Sub

    Private Sub TxtPass_MouseMove(sender As Object, e As MouseEventArgs) Handles TxtPass.MouseMove
        TxtPass.BackColor = Color.FromArgb(255, 255, 89)
        TxtPass.ForeColor = Color.White
    End Sub

    Private Sub TxtPass_MouseLeave(sender As Object, e As EventArgs) Handles TxtPass.MouseLeave
        TxtPass.BackColor = Color.White
        TxtPass.ForeColor = Color.Black
    End Sub

    Private Sub btnRegistrasi_Click(sender As Object, e As EventArgs) Handles btnRegistrasi.Click
        Dim f As New frmRegister()
        f.ShowDialog()
    End Sub

End Class
