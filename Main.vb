Imports System.Windows.Forms

Module Main

    <STAThread()>
    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        Dim fLogin As New frmLogin()
        Dim result As DialogResult = fLogin.ShowDialog()

        If result = DialogResult.OK Then
            Application.Run(New frmUtama())
        Else
            Application.Exit()
        End If
    End Sub

End Module
