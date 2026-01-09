Imports Microsoft.Reporting.WinForms
Imports System.Reflection

Public Class frmReportPenjualan

    Private ctrl As New ReportController()

    Private Sub frmReportPenjualan_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' ===== SETTING GRID (TETAP) =====
        dgvReport.ReadOnly = True
        dgvReport.AllowUserToAddRows = False
        dgvReport.AutoGenerateColumns = True

        ' ===== AMBIL DATA (SEKALI SAJA) =====
        Dim dt As DataTable = ctrl.LoadPenjualanReport()

        ' ===== ISI GRID (TETAP) =====
        dgvReport.DataSource = dt

        ' ===== RAPIN TAMPILAN GRID (TETAP) =====
        dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvReport.MultiSelect = False

        ' Rename header + format (aman: dicek dulu kolomnya ada)
        If dgvReport.Columns.Contains("idTrans") Then
            dgvReport.Columns("idTrans").HeaderText = "Kode Transaksi"
        End If

        If dgvReport.Columns.Contains("saleDate") Then
            dgvReport.Columns("saleDate").HeaderText = "Tanggal"
            dgvReport.Columns("saleDate").DefaultCellStyle.Format = "dd/MM/yyyy HH:mm"
        End If

        If dgvReport.Columns.Contains("itemID") Then
            dgvReport.Columns("itemID").HeaderText = "Kode Barang"
        End If

        If dgvReport.Columns.Contains("itemDesc") Then
            dgvReport.Columns("itemDesc").HeaderText = "Nama Barang"
        End If

        If dgvReport.Columns.Contains("qtySale") Then
            dgvReport.Columns("qtySale").HeaderText = "Qty"
        End If

        If dgvReport.Columns.Contains("price") Then
            dgvReport.Columns("price").HeaderText = "Harga"
            dgvReport.Columns("price").DefaultCellStyle.Format = "N0"
        End If

        If dgvReport.Columns.Contains("subtotal") Then
            dgvReport.Columns("subtotal").HeaderText = "Subtotal"
            dgvReport.Columns("subtotal").DefaultCellStyle.Format = "N0"
        End If

        ' ====== TAMBAHAN: ISI REPORTVIEWER ======
        LoadReport(dt)

    End Sub

    ' ====== FUNGSI UNTUK REPORTVIEWER ======
    Private Sub LoadReport(dt As DataTable)
        Try
            If dt Is Nothing Then dt = New DataTable()

            ' Reset dulu biar bersih (HARUS DI ATAS)
            rvPenjualan.Reset()

            ' Pastikan ReportViewer pakai LocalReport (RDLC)
            rvPenjualan.ProcessingMode = ProcessingMode.Local

            ' ============================
            ' AUTO DETECT NAMA RDLC EMBEDDED
            ' ============================
            Dim asm As Assembly = Assembly.GetExecutingAssembly()
            Dim rdlcName As String = Nothing

            For Each n As String In asm.GetManifestResourceNames()
                If n.EndsWith("RptPenjualan.rdlc", StringComparison.OrdinalIgnoreCase) Then
                    rdlcName = n
                    Exit For
                End If
            Next

            If String.IsNullOrEmpty(rdlcName) Then
                ' Tampilkan daftar resource supaya kamu bisa lihat nama pastinya
                Dim allNames As String = String.Join(vbCrLf, asm.GetManifestResourceNames())
                Throw New Exception("RDLC 'RptPenjualan.rdlc' tidak ditemukan sebagai Embedded Resource." &
                                    vbCrLf & vbCrLf &
                                    "Daftar Embedded Resource:" & vbCrLf & allNames &
                                    vbCrLf & vbCrLf &
                                    "Cek: Build Action file RDLC = Embedded Resource")
            End If

            ' Set RDLC yang benar (tanpa tebak-tebakan)
            rvPenjualan.LocalReport.ReportEmbeddedResource = rdlcName

            ' Bersihkan datasource lama
            rvPenjualan.LocalReport.DataSources.Clear()

            ' Nama dataset HARUS sama persis dengan nama Dataset di RDLC
            rvPenjualan.LocalReport.DataSources.Add(New ReportDataSource("DataSetPenjualan", dt))

            ' Refresh
            rvPenjualan.RefreshReport()

        Catch ex As Exception
            MessageBox.Show("Gagal load report: " & ex.Message,
                            "Report",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvReport_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvReport.CellContentClick
        ' (biarkan kosong)
    End Sub

    Private Sub rvPenjualan_Load(sender As Object, e As EventArgs) Handles rvPenjualan.Load
        ' (biarkan kosong)
    End Sub

End Class
