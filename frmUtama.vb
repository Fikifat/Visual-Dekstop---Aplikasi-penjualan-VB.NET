Public Class frmUtama

    Private Sub KeluarToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles KeluarToolStripMenuItem.Click
        Application.Exit()
    End Sub

    Private Sub ItemsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ItemsToolStripMenuItem.Click
        Dim frm As New frmListItem
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub PenjualanToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PenjualanToolStripMenuItem.Click
        Dim frm As New frmSale
        frm.MdiParent = Me
        frm.Show()
    End Sub

    ' ====== INI YANG BARU & PENTING ======
    Private Sub PenjualanToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles PenjualanToolStripMenuItem1.Click
        Dim frm As New frmReportPenjualan
        frm.MdiParent = Me
        frm.Show()
    End Sub
End Class
