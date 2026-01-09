Imports MySql.Data.MySqlClient

Public Class SaleModel
    Public Property idTrans As String
    Public Property saleDate As DateTime
    Public Property totalSale As Double
    Public Property details As List(Of SaleDetailModel)

    Public Shared Function Insert(sale As SaleModel) As Boolean
        Using conn = Koneksi.OpenConnection()
            Try
                If conn Is Nothing Then Return False

                ' Insert Master (sale)
                Using cmd As New MySqlCommand(
                    "INSERT INTO sale (idTrans, saleDate) VALUES (@kode, @tanggal)", conn)

                    cmd.Parameters.AddWithValue("@kode", sale.idTrans)
                    cmd.Parameters.AddWithValue("@tanggal", sale.saleDate)
                    cmd.ExecuteNonQuery()
                End Using

                Dim saleId As String = sale.idTrans

                ' Insert Detail (saledetail)
                For Each d In sale.details
                    Using cmdDet As New MySqlCommand(
                        "INSERT INTO saledetail (idSale, itemID, qtySale, price, subtotal) " &
                        "VALUES (@sale_id, @item_id, @qty, @price, @subtotal)", conn)

                        cmdDet.Parameters.AddWithValue("@sale_id", saleId)
                        cmdDet.Parameters.AddWithValue("@item_id", d.ProductId)
                        cmdDet.Parameters.AddWithValue("@qty", d.Qty)
                        cmdDet.Parameters.AddWithValue("@price", d.Price)
                        cmdDet.Parameters.AddWithValue("@subtotal", d.Subtotal)
                        cmdDet.ExecuteNonQuery()
                    End Using
                Next

                Return True

            Catch ex As Exception
                MessageBox.Show("Error Insert detail Sale: " & ex.Message)
                Return False
            End Try
        End Using
    End Function

    Public Shared Function GenerateKodeTransaksi() As String
        Dim kodeBaru As String = "TRX0001"

        Try
            Using conn = Koneksi.OpenConnection()
                If conn Is Nothing Then Return kodeBaru

                ' Ambil kode terakhir yang formatnya TRX####
                Dim sql As String =
                    "SELECT idTrans FROM sale " &
                    "WHERE idTrans LIKE 'TRX%' " &
                    "ORDER BY idTrans DESC LIMIT 1"

                Using cmd As New MySqlCommand(sql, conn)
                    Using rd = cmd.ExecuteReader()
                        If rd.Read() Then
                            Dim kodeLama As String = rd("idTrans").ToString().Trim()

                            ' Ambil angka belakang TRX dengan aman
                            Dim angka As Integer = 0
                            If Integer.TryParse(kodeLama.Replace("TRX", ""), angka) Then
                                angka += 1
                                kodeBaru = "TRX" & angka.ToString("0000")
                            Else
                                ' Kalau format tidak sesuai, tetap mulai dari TRX0001
                                kodeBaru = "TRX0001"
                            End If
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error generate kode: " & ex.Message)
        End Try

        Return kodeBaru
    End Function
End Class
