Imports MultipageTest.DynamicDGVModule

Public Class InventoryPanel
    Dim _searchConfig As SearchConfig
    Private Sub InventoryPanel_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvStock.EnableHeadersVisualStyles = False
        dgvStock.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(224, 224, 224)
        dgvStock.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgvStock.ColumnHeadersHeight = 40
        dgvStock.RowTemplate.Height = 38
#If DEBUG Then
        DatabaseManager.StartDatabase()
#End If

        '(ColumnName, Display Name)
        _searchConfig = New SearchConfig With {
            .TableName = "Inventory",
            .DefaultPlaceholder = "Default placeholder goes here",
            .AllowedHeaders = New List(Of (Id As String, Name As String)) From {
                ("PartName", "Items"),
                ("PartCostUnit", "Cost/Unit"),
                ("PartQuantity", "Balance"),
                ("PartPriceUnit", "Selling Price")
            },
            .SearchableColumns = New List(Of (Id As String, Name As String)) From {
                ("Name", "Items")
            },
            .DateColumns = New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
                Nothing
            },
            .BaseWhereCondition = $"1=1"
        }
        DynamicDGVModule.InitializeSearch(_searchConfig, dgvStock, New ComboBox(), New TextBox())
    End Sub

    Private Sub ApplyStatusColors()
        'For Each row As DataGridViewRow In dgvStock.Rows
        '    Dim status As String = If(row.Cells("colStatus").Value?.ToString(), "")
        '    Dim cell = row.Cells("colStatus").Style

        '    If status = "Low Stock" Then
        '        cell.BackColor = Color.FromArgb(255, 226, 122) ' Kuning
        '        cell.ForeColor = Color.Black
        '    ElseIf status = "Sufficient Stock" Then
        '        cell.BackColor = Color.White
        '        cell.ForeColor = Color.Black
        '    ElseIf status = "Out Of Stock" Then
        '        cell.BackColor = Color.Red
        '        cell.ForeColor = Color.Black
        '    End If
        'Next
    End Sub


    ' Navigasi Sidebar
    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        PageControl.OpenNewPage(Dashboard)
    End Sub

    Private Sub btnJob_Click(sender As Object, e As EventArgs) Handles btnJob.Click
        PageControl.OpenNewPage(JobPanel)
    End Sub

    'Private Sub btnStock_Click(sender As Object, e As EventArgs) Handles btnStock.Click
    '    PageControl.OpenNewPage(InventoryPanel)
    'End Sub

    Private Sub btnFinance_Click(sender As Object, e As EventArgs) Handles btnFinanceReport.Click
        PageControl.OpenNewPage(FinanceReportPanel)
    End Sub
    Private Sub btnWorkTracker_Click(sender As Object, e As EventArgs) Handles btnWorkTracker.Click
        PageControl.OpenNewPage(WorkTrackerPanel)
    End Sub
End Class


