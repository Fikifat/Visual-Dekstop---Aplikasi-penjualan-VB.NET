Public Class frmSale

    Private ctrl As New SaleController()

    ' =========================
    ' TRANSAKSI BARU / BATAL
    ' =========================
    Private Sub createNew()
        txtKode.Text = ctrl.generateCode()
        txtTglTrans.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")

        dgvItems.ReadOnly = False
        dgvItems.Rows.Clear()

        ' Pastikan ada 1 baris untuk mulai input
        If dgvItems.Rows.Count = 0 Then
            dgvItems.Rows.Add()
        End If

        ' Fokus ke kolom Kode (itemID)
        If dgvItems.Columns.Contains("itemID") Then
            dgvItems.CurrentCell = dgvItems.Rows(0).Cells("itemID")
            dgvItems.BeginEdit(True)
        End If

        btnNew.Text = "Batalkan Transaksi [F2]"
        btnNew.BackColor = Color.Aqua
        btnSave.Enabled = True

        txtTotal.Text = "0"
    End Sub

    Private Sub cancelNew()
        txtKode.Text = ""
        txtTglTrans.Text = ""

        dgvItems.ReadOnly = True
        dgvItems.Rows.Clear()

        btnNew.Text = "Transaksi Baru [F1]"
        btnNew.BackColor = Color.AliceBlue
        btnSave.Enabled = False

        txtTotal.Text = "0"
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        If btnNew.Text = "Transaksi Baru [F1]" Then
            createNew()
        Else
            cancelNew()
        End If
    End Sub

    Private Sub frmSale_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F1 Then
            createNew()
        End If

        If e.KeyCode = Keys.F2 Then
            cancelNew()
        End If
    End Sub

    ' =========================
    ' GRID LOGIC
    ' =========================
    Private Sub dgvItems_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles dgvItems.CellEndEdit
        If e.RowIndex < 0 Then Exit Sub

        ' Saat input kode barang
        If e.ColumnIndex = dgvItems.Columns("itemID").Index Then

            Dim cellVal = dgvItems.Rows(e.RowIndex).Cells("itemID").Value
            If cellVal Is Nothing Then Exit Sub

            Dim kode As String = cellVal.ToString().Trim()
            If kode = "" Then Exit Sub

            ' Isi detail barang + otomatis hitung subtotal (di dalam IsiDetailBarang)
            IsiDetailBarang(e.RowIndex, kode)

            ' Saat edit jumlah
        ElseIf e.ColumnIndex = dgvItems.Columns("qtySale").Index Then
            HitungSubtotal(e.RowIndex)
        End If
    End Sub

    Private Sub IsiDetailBarang(rowIndex As Integer, kode As String)
        Dim rowBarang = New ItemController().GetItemByKode(kode)


        If rowBarang Is Nothing Then
            MessageBox.Show("Kode barang tidak ditemukan")
            dgvItems.Rows(rowIndex).Cells("itemID").Value = ""
            dgvItems.Rows(rowIndex).Cells("itemDesc").Value = ""
            dgvItems.Rows(rowIndex).Cells("priceSale").Value = 0
            dgvItems.Rows(rowIndex).Cells("unit").Value = ""
            dgvItems.Rows(rowIndex).Cells("SubTotal").Value = 0
            HitungTotalKeseluruhan()
            Exit Sub
        End If

        dgvItems.Rows(rowIndex).Cells("itemDesc").Value = rowBarang.itemDesc
        dgvItems.Rows(rowIndex).Cells("priceSale").Value = CDec(rowBarang.salesPrice)
        dgvItems.Rows(rowIndex).Cells("unit").Value = rowBarang.unit

        ' Default qty = 1
        Dim qtyVal = dgvItems.Rows(rowIndex).Cells("qtySale").Value
        If qtyVal Is Nothing OrElse qtyVal.ToString() = "" Then
            dgvItems.Rows(rowIndex).Cells("qtySale").Value = 1
        End If

        HitungSubtotal(rowIndex)
    End Sub

    ' Hitung subtotal baris (AMAN dari kosong)
    Private Sub HitungSubtotal(rowIndex As Integer)
        Dim qty As Decimal = 0
        Dim harga As Decimal = 0

        Decimal.TryParse(If(dgvItems.Rows(rowIndex).Cells("qtySale").Value, "0").ToString(), qty)
        Decimal.TryParse(If(dgvItems.Rows(rowIndex).Cells("priceSale").Value, "0").ToString(), harga)

        dgvItems.Rows(rowIndex).Cells("SubTotal").Value = qty * harga
        HitungTotalKeseluruhan()
    End Sub

    Private Sub HitungTotalKeseluruhan()
        Dim total As Decimal = 0

        For Each row As DataGridViewRow In dgvItems.Rows
            If row.IsNewRow Then Continue For

            Dim subVal As Decimal = 0
            Decimal.TryParse(If(row.Cells("SubTotal").Value, "0").ToString(), subVal)
            total += subVal
        Next

        txtTotal.Text = total.ToString("N0")
    End Sub

    ' =========================
    ' SIMPAN TRANSAKSI
    ' =========================
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        ' Validasi sederhana
        If txtKode.Text.Trim() = "" Then
            MessageBox.Show("Klik Transaksi Baru dulu.")
            Exit Sub
        End If

        Dim sale As New SaleModel With {
            .idTrans = txtKode.Text.Trim(),
            .saleDate = DateTime.Now,
            .details = New List(Of SaleDetailModel)
        }

        For Each row As DataGridViewRow In dgvItems.Rows
            If row.IsNewRow Then Continue For

            Dim val = row.Cells("itemID").Value
            If val Is Nothing OrElse val Is DBNull.Value Then Continue For

            Dim kode As String = val.ToString().Trim()
            If kode = "" Then Continue For

            Dim product = New ItemController().GetItemByKode(kode)
            If product Is Nothing Then Continue For

            Dim qty As Integer = 0
            Integer.TryParse(If(row.Cells("qtySale").Value, "0").ToString(), qty)

            Dim price As Decimal = 0
            Decimal.TryParse(If(row.Cells("priceSale").Value, "0").ToString(), price)

            Dim subtotal As Decimal = 0
            Decimal.TryParse(If(row.Cells("SubTotal").Value, "0").ToString(), subtotal)

            If qty <= 0 Then Continue For

            sale.details.Add(New SaleDetailModel With {
                .ProductId = product.id,
                .Qty = qty,
                .Price = price,
                .Subtotal = subtotal
            })
        Next

        If sale.details.Count = 0 Then
            MessageBox.Show("Detail transaksi kosong. Isi minimal 1 barang.")
            Exit Sub
        End If

        If ctrl.SaveNew(sale) Then
            MessageBox.Show("Transaksi berhasil disimpan")
            dgvItems.Rows.Clear()
            txtTotal.Text = "0"
            cancelNew()
        End If
    End Sub

End Class
