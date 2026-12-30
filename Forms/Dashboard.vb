Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports Microsoft.Data.SqlClient

Public Class Dashboard
    Private Sub MainForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
#If DEBUG Then
        ' 1. Release LocalDB file locks cleanly before copying
        SqlConnection.ClearAllPools()

        ' 2. Copy runtime DB back to the project's Database folder
        Dim runtimeDir As String = IO.Path.Combine(Application.StartupPath, "Database")
        Dim projectDir As String = IO.Path.GetFullPath(IO.Path.Combine(Application.StartupPath, "..\..\..\Database"))

        If IO.Directory.Exists(projectDir) Then
            IO.File.Copy(IO.Path.Combine(runtimeDir, "WorkshopDatabase.mdf"), IO.Path.Combine(projectDir, "WorkshopDatabase.mdf"), True)
            IO.File.Copy(IO.Path.Combine(runtimeDir, "WorkshopDatabase_log.ldf"), IO.Path.Combine(projectDir, "WorkshopDatabase_log.ldf"), True)
        End If
#End If
    End Sub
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
        lblInProgress.Text = DatabaseManager.GetAggregateData("Job", "COUNT", "JobID", DashboardQueryTemplate.ThisMonth("StartDate") & " AND Status = 'In-Progress'")
        lblDone.Text = DatabaseManager.GetAggregateData("Job", "COUNT", "JobID", DashboardQueryTemplate.ThisMonth("StartDate") & " AND Status = 'Completed'")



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