Imports MySql.Data.MySqlClient

' ===============================
' MODEL UNTUK AMBIL DATA REPORT
' ===============================
Public Class ReportModel

    ' Report Penjualan (gabungan sale + saledetail + items)
    ' ✅ JANGAN DIUBAH: dipakai code lama (DataTable)
    Public Function GetPenjualan() As DataTable
        Dim dt As New DataTable()

        Try
            Using conn = Koneksi.OpenConnection()
                If conn Is Nothing Then Return dt

                Dim sql As String =
                    "SELECT " &
                    " s.idTrans, s.saleDate, " &
                    " i.itemID, i.itemDesc, " &
                    " d.qtySale, d.price, d.subtotal " &
                    "FROM sale s " &
                    "JOIN saledetail d ON d.idSale = s.idTrans " &
                    "JOIN items i ON i.id = d.itemID " &
                    "ORDER BY s.saleDate DESC, s.idTrans DESC"

                Using da As New MySqlDataAdapter(sql, conn)
                    da.Fill(dt)
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error Report Penjualan: " & ex.Message)
        End Try

        Return dt
    End Function

    ' ✅ TAMBAHAN: khusus RDLC Object Data Source (agar field muncul di designer)
    Public Function GetPenjualanRows() As List(Of ReportPenjualanRow)
        Dim list As New List(Of ReportPenjualanRow)

        Try
            Using conn = Koneksi.OpenConnection()
                If conn Is Nothing Then Return list

                Dim sql As String =
                    "SELECT " &
                    " s.idTrans, s.saleDate, " &
                    " i.itemID, i.itemDesc, " &
                    " d.qtySale, d.price, d.subtotal " &
                    "FROM sale s " &
                    "JOIN saledetail d ON d.idSale = s.idTrans " &
                    "JOIN items i ON i.id = d.itemID " &
                    "ORDER BY s.saleDate DESC, s.idTrans DESC"

                Using cmd As New MySqlCommand(sql, conn)
                    Using rd = cmd.ExecuteReader()
                        While rd.Read()
                            Dim row As New ReportPenjualanRow With {
                                .idTrans = rd("idTrans").ToString(),
                                .saleDate = If(IsDBNull(rd("saleDate")), DateTime.MinValue, CDate(rd("saleDate"))),
                                .itemID = rd("itemID").ToString(),
                                .itemDesc = rd("itemDesc").ToString(),
                                .qtySale = If(IsDBNull(rd("qtySale")), 0, Convert.ToInt32(rd("qtySale"))),
                                .price = If(IsDBNull(rd("price")), 0D, Convert.ToDecimal(rd("price"))),
                                .subtotal = If(IsDBNull(rd("subtotal")), 0D, Convert.ToDecimal(rd("subtotal")))
                            }
                            list.Add(row)
                        End While
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error Report Penjualan Rows: " & ex.Message)
        End Try

        Return list
    End Function

End Class


' =========================================
' SCHEMA/ROW CLASS UNTUK RDLC (OBJECT DATA)
' =========================================
Public Class ReportPenjualanRow
    Public Property idTrans As String
    Public Property saleDate As DateTime
    Public Property itemID As String
    Public Property itemDesc As String
    Public Property qtySale As Integer
    Public Property price As Decimal
    Public Property subtotal As Decimal
End Class
