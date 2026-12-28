Imports System.Windows.Forms.DataVisualization.Charting
Imports System.Globalization

Public Class FinanceReportPanel
    Private Sub FinanceReportPanel_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Tetapkan pilihan default ComboBox & bulan semasa
        If cmbPeriod.Items.Count > 0 Then cmbPeriod.SelectedIndex = 0
        lblTitle.Text = "Finance Report For The" & vbCrLf & DateTime.Now.ToString("MMMM yyyy")

        ' Gaya header jadual
        dgvLatestJobs.EnableHeadersVisualStyles = False
        dgvLatestJobs.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(224, 224, 224)
        dgvLatestJobs.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgvLatestJobs.ColumnHeadersHeight = 38
        dgvLatestJobs.RowTemplate.Height = 36

        ' Tambah data contoh jadual
        dgvLatestJobs.Rows.Add("JB-0121", "Customer Name", "180.00")
        dgvLatestJobs.Rows.Add("JB-0118", "Customer Name", "880.00")
        dgvLatestJobs.Rows.Add("JB-0115", "Customer Name", "350.00")
        dgvLatestJobs.Rows.Add("JB-0112", "Customer Name", "1,200.00")
        dgvLatestJobs.ClearSelection()

        ' Muatkan graf bar
        LoadSalesChart()

        ' start database and load the completed jobs
#If DEBUG Then
        DatabaseManager.StartDatabase()
#End If
        Dim calendarMonth As String = DashboardQueryTemplate.ThisMonth("StartDate")
        Dim sqlJobCondition As String = $"{calendarMonth} AND Status = 'Completed'"
        lblJobsCompleted.Text = DatabaseManager.GetAggregateData("Job", "COUNT", "JobId", sqlJobCondition)

        Dim rCalendarMonth As String = DashboardQueryTemplate.ThisMonth("EntryDate")
        Dim sqlRevenueCondition As String = $"{rCalendarMonth} AND Sides = 'Credit' AND AccountCode = 'ACC-REV'"
        lblTotalSales.Text = CDec(DatabaseManager.GetAggregateData("AccountEntry", "SUM", "Amount", sqlRevenueCondition)).ToString("C2", CultureInfo.CreateSpecificCulture("ms-MY"))

        Dim cCalendarMonth As String = DashboardQueryTemplate.ThisMonth("EntryDate")
        Dim sqlCostCondition As String = $"{rCalendarMonth} AND Sides = 'Debit' AND AccountCode = 'ACC-COST'"
        lblTotalCostOut.Text = CDec(DatabaseManager.GetAggregateData("AccountEntry", "SUM", "Amount", sqlCostCondition)).ToString("C2", CultureInfo.CreateSpecificCulture("ms-MY"))
    End Sub

    Private Sub LoadSalesChart()
        chartSales.Series.Clear()
        chartSales.Titles.Clear()
        chartSales.Titles.Add("Total Sale (RM)")

        Dim series As New Series("Sales")
        series.ChartType = SeriesChartType.Column
        series.Color = Color.FromArgb(255, 226, 122) ' Kuning
        series.IsValueShownAsLabel = True
        series.IsXValueIndexed = True ' <-- Tambah baris ini (elak bar bertindih)

        series.Points.AddXY("Week 1", 5200)
        series.Points.AddXY("Week 2", 6800)
        series.Points.AddXY("Week 3", 5900)
        series.Points.AddXY("Week 4", 6600)

        chartSales.Series.Add(series)
        chartSales.Legends.Clear()

        ' Tetapkan skala paksi X dan Y
        Dim area = chartSales.ChartAreas(0)
        area.AxisX.Interval = 1 ' <-- Tambah baris ini (papar semua label Week 1 - Week 4)
        area.AxisY.Minimum = 0
        area.AxisY.Maximum = 8000
        area.AxisY.Interval = 1000
        area.AxisX.MajorGrid.Enabled = False
        area.AxisY.MajorGrid.LineColor = Color.LightGray
    End Sub

    ' Navigasi Sidebar
    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        Dim dash As New Dashboard()
        dash.Show()
        Me.Hide()
    End Sub

    Private Sub btnJob_Click(sender As Object, e As EventArgs) Handles btnJob.Click
        Dim job As New JobPanel()
        job.Show()
        Me.Hide()
    End Sub

    Private Sub btnStock_Click(sender As Object, e As EventArgs) Handles btnStock.Click
        Dim inv As New InventoryPanel()
        inv.Show()
        Me.Hide()
    End Sub

    Private Sub brnFinanceReport_Click(sender As Object, e As EventArgs) Handles brnFinanceReport.Click
        Dim fin As New FinanceReportPanel()
        fin.Show()
        Me.Hide()
    End Sub

    Private Sub lblJobsCompleted_Click(sender As Object, e As EventArgs) Handles lblJobsCompleted.Click
    End Sub
End Class