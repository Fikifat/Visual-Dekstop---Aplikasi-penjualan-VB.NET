Imports MySql.Data.MySqlClient

Public Class ItemController

    Public Function LoadItems() As DataTable
        Return ItemModel.getAll()
    End Function

    ' Tetap dipakai untuk operasi berdasarkan PK items.id (Integer)
    Public Function GetItemById(id As Integer) As ItemModel
        Return ItemModel.GetItemById(id)
    End Function

    ' ✅ TAMBAHAN: dipakai di transaksi penjualan saat user input KODE barang (items.itemID = varchar, contoh B0001)
    Public Function GetItemByKode(kode As String) As ItemModel
        Try
            Using conn = Koneksi.OpenConnection()
                If conn Is Nothing Then Return Nothing

                Dim sql As String = "SELECT id, itemID, itemDesc, unit, salesPrice, minStock, itemCate " &
                                    "FROM items WHERE itemID=@kode LIMIT 1"

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@kode", kode)

                    Using rd = cmd.ExecuteReader()
                        If rd.Read() Then
                            Dim it As New ItemModel()
                            it.id = Convert.ToInt32(rd("id"))
                            it.itemID = rd("itemID").ToString()
                            it.itemDesc = rd("itemDesc").ToString()
                            it.unit = rd("unit").ToString()
                            it.salesPrice = Convert.ToDecimal(rd("salesPrice"))

                            ' kolom opsional (kalau ada di model kamu)
                            If Not IsDBNull(rd("minStock")) Then it.minStock = Convert.ToInt32(rd("minStock"))
                            If Not IsDBNull(rd("itemCate")) Then it.itemCate = Convert.ToInt32(rd("itemCate"))

                            Return it
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error GetItemByKode: " & ex.Message)
        End Try

        Return Nothing
    End Function

    Public Function Create(item As ItemModel) As Boolean
        If Not ValidateItem(item) Then Return False
        Return item.CreateItem(item)
    End Function

    ' UPDATE
    Public Function Update(item As ItemModel) As Boolean
        If Not ValidateItem(item) Then Return False
        Return item.UpdateItem(item)
    End Function

    ' DELETE
    Public Function Delete(id As Integer) As Boolean
        Return New ItemModel().DeleteItem(id)
    End Function

    Private Function ValidateItem(item As ItemModel) As Boolean
        If String.IsNullOrWhiteSpace(item.itemID) Then
            MessageBox.Show("Item ID tidak boleh kosong")
            Return False
        End If

        If String.IsNullOrWhiteSpace(item.itemDesc) Then
            MessageBox.Show("Item Description tidak boleh kosong")
            Return False
        End If

        If item.salesPrice < 0 Then
            MessageBox.Show("Harga tidak boleh negatif")
            Return False
        End If

        Return True
    End Function

End Class
