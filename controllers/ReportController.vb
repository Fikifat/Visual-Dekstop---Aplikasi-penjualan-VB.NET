Public Class ReportController
    Private _model As New ReportModel()

    Public Function LoadPenjualanReport() As DataTable
        Return _model.GetPenjualan()
    End Function
End Class
