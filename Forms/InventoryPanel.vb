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

        dgvStock.ClearSelection()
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

    Private Sub btnNewItems_Click(sender As Object, e As EventArgs) Handles btnNewItems.Click
        Using frm As New NewItemsPanel()
            If frm.ShowDialog() = DialogResult.OK Then RefreshInventory()
        End Using
    End Sub

    Private Sub btnEditItems_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If dgvStock.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select an item to edit.", "No Item Selected", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim selectedRow As DataGridViewRow = dgvStock.SelectedRows(0)
        Dim itemId As String = If(selectedRow.Cells("PartId").Value?.ToString(), String.Empty)
        If String.IsNullOrWhiteSpace(itemId) Then
            MessageBox.Show("Could not read the selected item's ID.", "Unable to Edit Item", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Using frm As New NewItemsPanel With {.IsEditMode = True, .ItemID = itemId}
            If frm.ShowDialog() = DialogResult.OK Then RefreshInventory()
        End Using
    End Sub

    Private Sub RefreshInventory()
        DynamicDGVModule.InitializeSearch(_searchConfig, dgvStock, New ComboBox(), New TextBox())
        dgvStock.ClearSelection()
    End Sub
End Class


