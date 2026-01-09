<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmReportPenjualan
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.dgvReport = New System.Windows.Forms.DataGridView()
        Me.rvPenjualan = New Microsoft.Reporting.WinForms.ReportViewer()
        CType(Me.dgvReport, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvReport
        '
        Me.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvReport.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvReport.Location = New System.Drawing.Point(0, 0)
        Me.dgvReport.Name = "dgvReport"
        Me.dgvReport.RowHeadersWidth = 51
        Me.dgvReport.RowTemplate.Height = 24
        Me.dgvReport.Size = New System.Drawing.Size(1002, 541)
        Me.dgvReport.TabIndex = 0
        '
        'rvPenjualan
        '
        Me.rvPenjualan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.rvPenjualan.LocalReport.ReportEmbeddedResource = "WindowsApplication1.Reports.RptPenjualan.rdlc"
        Me.rvPenjualan.Location = New System.Drawing.Point(0, 0)
        Me.rvPenjualan.Name = "rvPenjualan"
        Me.rvPenjualan.ServerReport.BearerToken = Nothing
        Me.rvPenjualan.Size = New System.Drawing.Size(1002, 541)
        Me.rvPenjualan.TabIndex = 1
        '
        'frmReportPenjualan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1002, 541)
        Me.Controls.Add(Me.rvPenjualan)
        Me.Controls.Add(Me.dgvReport)
        Me.Name = "frmReportPenjualan"
        Me.Text = "frmReportPenjualan"
        CType(Me.dgvReport, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents dgvReport As DataGridView
    Friend WithEvents rvPenjualan As Microsoft.Reporting.WinForms.ReportViewer
End Class
