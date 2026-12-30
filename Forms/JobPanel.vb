Imports MultipageTest.DynamicDGVModule

Public Class JobPanel
    Dim _searchConfig As SearchConfig
    Private Sub JobPanel_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Style the table header
        dgvJobs.EnableHeadersVisualStyles = False
        dgvJobs.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(224, 224, 224)
        dgvJobs.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgvJobs.ColumnHeadersHeight = 40
        dgvJobs.RowTemplate.Height = 38

        ' Add sample rows
        dgvJobs.Rows.Add("JB-0123", "Customer Name", "Regular Servicing", "In Progress")
        dgvJobs.Rows.Add("JB-0122", "Customer Name", "Change Brakes", "Waiting For The Part")
        dgvJobs.Rows.Add("JB-0121", "Customer Name", "Change Oil", "Done")
        dgvJobs.Rows.Add("JB-0120", "Customer Name", "Repair Engine", "Late")

#If DEBUG Then
        DatabaseManager.StartDatabase()
#End If
        'searchable columns
        '("Folio", "Folio"),
        '("EntryDate", "Date"),
        '("Particular", "Particular"),
        '("Amount", "Amount")
        _searchConfig = New SearchConfig With {
            .TableName = "Job",
            .DefaultPlaceholder = txtSearch.PlaceholderText,
            .AllowedHeaders = New List(Of (Id As String, Name As String)) From {
                ("JobID", "Job No"),
                ("Date", "StartDate"),
                ("Status", "Status")
            },
            .SearchableColumns = New List(Of (Id As String, Name As String)) From {},
            .DateColumns = New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {},
            .BaseWhereCondition = DashboardQueryTemplate.ThisMonth("StartDate") & " OR EndDate = Null"
        }
        DynamicDGVModule.InitializeSearch(_searchConfig, dgvJobs, New ComboBox(), New TextBox())
        dgvJobs.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        dgvJobs.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        Dim entities As New List(Of String) From {"Job", "Car", "Customer"}

        Dim joins As New List(Of (fromKey As String, toKey As String)) From {
    ("CarID", "CarID"),
    ("OwnerID", "CustomerID")
}

        Dim targetCols As String() = {"CustomerName"}

        Dim rawData = DatabaseManager.GetChainedRow(entities, joins, "JobID", dgvJobs.Rows(0).Cells("JobID").Value.ToString(), targetCols)

        Dim data = rawData.ToDictionary(
    Function(x) x.column,
    Function(x) x.value,
    StringComparer.OrdinalIgnoreCase
)

        'If data.Count > 0 Then
        '    txtCustomerName.Text = data("CustomerName")
        'End If
        'data("CustomerName")


        ApplyStatusColors()
        dgvJobs.ClearSelection()
    End Sub

    Private Sub ApplyStatusColors()
        For Each row As DataGridViewRow In dgvJobs.Rows
            Dim status As String = If(row.Cells("colStatus").Value?.ToString(), "")
            Dim cell = row.Cells("colStatus").Style

            If status = "In Progress" Then
                cell.BackColor = Color.FromArgb(255, 226, 122) ' Yellow
                cell.ForeColor = Color.Black
            ElseIf status = "Waiting For The Part" Then
                cell.BackColor = Color.FromArgb(217, 217, 217) ' Light Gray
                cell.ForeColor = Color.Black
            ElseIf status = "Done" Then
                cell.BackColor = Color.White
                cell.ForeColor = Color.Black
            ElseIf status = "Late" Then
                cell.BackColor = Color.Red
                cell.ForeColor = Color.Black
            End If
        Next
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Dim keyword As String = txtSearch.Text.Trim().ToLower()

        For Each row As DataGridViewRow In dgvJobs.Rows
            Dim noJob As String = If(row.Cells("colNoJob").Value?.ToString().ToLower(), "")
            Dim customer As String = If(row.Cells("colCustomer").Value?.ToString().ToLower(), "")
            Dim work As String = If(row.Cells("colWorkToDo").Value?.ToString().ToLower(), "")

            row.Visible = noJob.Contains(keyword) OrElse customer.Contains(keyword) OrElse work.Contains(keyword)
        Next
    End Sub

    ' Navigasi Sidebar
    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        PageControl.OpenNewPage(Dashboard)
    End Sub

    'Private Sub btnJob_Click(sender As Object, e As EventArgs) Handles btnJob.Click
    '    PageControl.OpenNewPage(JobPanel)
    'End Sub

    Private Sub btnStock_Click(sender As Object, e As EventArgs) Handles btnStock.Click
        PageControl.OpenNewPage(InventoryPanel)
    End Sub

    Private Sub btnFinance_Click(sender As Object, e As EventArgs) Handles btnFinanceReport.Click
        PageControl.OpenNewPage(FinanceReportPanel)
    End Sub
    Private Sub btnWorkTracker_Click(sender As Object, e As EventArgs) Handles btnWorkTracker.Click
        PageControl.OpenNewPage(WorkTrackerPanel)
    End Sub
End Class
