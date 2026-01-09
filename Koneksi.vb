Imports MySql.Data.MySqlClient

Module Koneksi
    Private ReadOnly server As String = "127.0.0.1"
    Private ReadOnly port As Integer = 3306
    Private ReadOnly database As String = "dbpenjualan"
    Private ReadOnly username As String = "root"
    Private ReadOnly password As String = ""

    Public Function OpenConnection() As MySqlConnection
        Dim connString As String =
            $"server={server};port={port};user id={username};password={password};database={database};"

        Try
            Dim conn As New MySqlConnection(connString)
            conn.Open()
            Return conn
        Catch ex As Exception
            MessageBox.Show("Koneksi gagal: " & ex.Message, "Error Koneksi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
End Module
