Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports Microsoft.Data.SqlClient
Imports MultipageTest.DynamicDGVModule
Imports System.Windows.Forms

Public Class Dashboard
    Dim _searchConfig As SearchConfig
    Private Sub Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Style the table header
        dgvNewJobs.EnableHeadersVisualStyles = False
        dgvNewJobs.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(224, 224, 224)
        dgvNewJobs.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgvNewJobs.ColumnHeadersHeight = 40
        dgvNewJobs.RowTemplate.Height = 38

        ' Color-code the Status column
        For Each row As DataGridViewRow In dgvNewJobs.Rows
            Dim status As String = If(row.Cells("colStatus").Value?.ToString(), "")
            If status = "In Progress" Then
                row.Cells("colStatus").Style.BackColor = Color.FromArgb(255, 226, 122)
            ElseIf status = "Waiting For The Part" Then
                row.Cells("colStatus").Style.BackColor = Color.FromArgb(217, 217, 217)
            ElseIf status = "Done" Then
                row.Cells("colStatus").Style.BackColor = Color.White
            End If
        Next

        dgvNewJobs.ClearSelection()

        lblMonthJob.Text = DatabaseManager.GetAggregateData("Job", "COUNT", "JobID", DashboardQueryTemplate.ThisMonth("StartDate"))
        lblInProgress.Text = DatabaseManager.GetAggregateData("Job", "COUNT", "JobID", DashboardQueryTemplate.ThisMonth("StartDate") & " AND JobStatus = 'In-Progress'")
        lblDone.Text = DatabaseManager.GetAggregateData("Job", "COUNT", "JobID", DashboardQueryTemplate.ThisMonth("StartDate") & " AND JobStatus = 'Completed'")

        _searchConfig = New SearchConfig With {
            .TableName = "Job",
            .DefaultPlaceholder = "",
            .AllowedHeaders = New List(Of (Id As String, Name As String)) From {
                ("JobID", "Job No"),
                ("CarPlate", "Plate"),
                ("CustomerName", "Customer"),
                ("JobStatus", "Status")
            },
            .SearchableColumns = New List(Of (Id As String, Name As String)) From {
                ("JobID", "Job No"),
                ("StartDate", "StartDate"),
                ("JobStatus", "Status")
            },
            .DateColumns = New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {},
            .BaseWhereCondition = DashboardQueryTemplate.ThisMonth("StartDate") & " AND EndDate = Null"
        }
        DynamicDGVModule.InitializeSearch(_searchConfig, dgvNewJobs, New System.Windows.Forms.ComboBox(), New System.Windows.Forms.TextBox())
        dgvNewJobs.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        dgvNewJobs.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

    End Sub

    ' Navigasi Sidebar
    'Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
    '    PageControl.OpenNewPage(Dashboard)
    'End Sub

    Private Sub btnJob_Click(sender As Object, e As EventArgs) Handles btnJob.Click
        PageControl.OpenNewPage(JobPanel)
    End Sub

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