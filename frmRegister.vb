Imports MySql.Data.MySqlClient
Imports System.Drawing
Imports System.Windows.Forms

Public Class frmRegister

    Private lblTitle As Label
    Private lblUser As Label
    Private lblFull As Label
    Private lblPass As Label
    Private lblRole As Label

    Private TxtUsername As TextBox
    Private TxtFullname As TextBox
    Private TxtPassword As TextBox
    Private CmbRole As ComboBox

    Private btnRegister As Button
    Private btnBatal As Button

    Public Sub New()
        MyBase.New()
        InitializeComponentByCode()
    End Sub

    Private Sub InitializeComponentByCode()
        ' ===== FORM =====
        Me.Text = "Register User"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.ClientSize = New Size(420, 360)
        Me.BackColor = Color.White

        ' ===== TITLE =====
        lblTitle = New Label() With {
            .Text = "REGISTER",
            .Font = New Font("Segoe UI", 18, FontStyle.Bold),
            .AutoSize = False,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Dock = DockStyle.Top,
            .Height = 70
        }
        Me.Controls.Add(lblTitle)

        ' ===== LABELS =====
        lblUser = New Label() With {.Text = "Username", .Left = 30, .Top = 90, .Width = 120}
        lblFull = New Label() With {.Text = "Full Name", .Left = 30, .Top = 140, .Width = 120}
        lblPass = New Label() With {.Text = "Password", .Left = 30, .Top = 190, .Width = 120}
        lblRole = New Label() With {.Text = "Role", .Left = 30, .Top = 240, .Width = 120}

        Me.Controls.AddRange(New Control() {lblUser, lblFull, lblPass, lblRole})

        ' ===== INPUTS =====
        TxtUsername = New TextBox() With {.Left = 160, .Top = 86, .Width = 220}
        TxtFullname = New TextBox() With {.Left = 160, .Top = 136, .Width = 220}
        TxtPassword = New TextBox() With {.Left = 160, .Top = 186, .Width = 220, .PasswordChar = "*"c}

        CmbRole = New ComboBox() With {.Left = 160, .Top = 236, .Width = 220, .DropDownStyle = ComboBoxStyle.DropDownList}
        CmbRole.Items.AddRange(New Object() {"admin", "kasir"})
        CmbRole.SelectedIndex = 1 ' default kasir

        Me.Controls.AddRange(New Control() {TxtUsername, TxtFullname, TxtPassword, CmbRole})

        ' ===== BUTTONS =====
        btnRegister = New Button() With {
            .Text = "Register",
            .Left = 160,
            .Top = 290,
            .Width = 100,
            .Height = 35
        }

        btnBatal = New Button() With {
            .Text = "Batal",
            .Left = 280,
            .Top = 290,
            .Width = 100,
            .Height = 35
        }

        Me.Controls.AddRange(New Control() {btnRegister, btnBatal})

        ' ===== EVENTS =====
        AddHandler btnRegister.Click, AddressOf btnRegister_Click
        AddHandler btnBatal.Click, AddressOf btnBatal_Click

        ' Enter untuk register, Esc untuk batal
        Me.AcceptButton = btnRegister
        Me.CancelButton = btnBatal
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    Private Sub btnRegister_Click(sender As Object, e As EventArgs)
        Dim u = TxtUsername.Text.Trim()
        Dim f = TxtFullname.Text.Trim()
        Dim p = TxtPassword.Text.Trim()
        Dim r = CmbRole.Text.Trim()

        ' ===== VALIDASI =====
        If u = "" OrElse f = "" OrElse p = "" OrElse r = "" Then
            MessageBox.Show("Semua field wajib diisi!", "Register", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If p.Length < 5 Then
            MessageBox.Show("Password minimal 5 karakter.", "Register", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Using conn = Koneksi.OpenConnection()
                If conn Is Nothing Then Exit Sub

                ' cek username sudah ada
                Using cekCmd As New MySqlCommand("SELECT COUNT(*) FROM users WHERE username=@u", conn)
                    cekCmd.Parameters.AddWithValue("@u", u)
                    Dim exists = Convert.ToInt32(cekCmd.ExecuteScalar())
                    If exists > 0 Then
                        MessageBox.Show("Username sudah digunakan!", "Register", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Exit Sub
                    End If
                End Using

                ' insert user baru (password disimpan SHA2)
                Using cmd As New MySqlCommand(
                    "INSERT INTO users(username, fullname, password_hash, role) " &
                    "VALUES(@u, @f, SHA2(@p,256), @r)", conn)

                    cmd.Parameters.AddWithValue("@u", u)
                    cmd.Parameters.AddWithValue("@f", f)
                    cmd.Parameters.AddWithValue("@p", p)
                    cmd.Parameters.AddWithValue("@r", r)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Register berhasil! Silakan login.", "Register", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Register error: " & ex.Message, "Register", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub frmRegister_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
