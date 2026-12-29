Imports System.Windows.Forms.DataVisualization.Charting
Imports System.Globalization
Imports System.Drawing.Printing
Imports System.IO
Imports System.Text

Public Class FinanceReportPanel
    Private WithEvents PrintDoc1 As New PrintDocument()
    Private PrintDlg1 As New PrintDialog()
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

    Private Sub btnWorkTracker_Click(sender As Object, e As EventArgs) Handles btnWorkTracker.Click
        Dim wt As New WorkTrackerPanel()
        wt.Show()
        Me.Hide()
    End Sub

    Private Sub BtnPDF_Click(sender As Object, e As EventArgs) Handles BtnPDF.Click
        Dim sfd As New SaveFileDialog()
        sfd.Filter = "PDF Files (*.pdf)|*.pdf"
        sfd.FileName = "FinanceReport_" & DateTime.Now.ToString("yyyyMM") & ".pdf"

        If sfd.ShowDialog() = DialogResult.OK Then
            PrintDoc1.PrinterSettings.PrinterName = "Microsoft Print to PDF"
            PrintDoc1.PrinterSettings.PrintToFile = True
            PrintDoc1.PrinterSettings.PrintFileName = sfd.FileName
            PrintDoc1.Print()
            PrintDoc1.PrinterSettings.PrintToFile = False
            MessageBox.Show("Laporan PDF berjaya disimpan!", "Berjaya", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnExcel_Click(sender As Object, e As EventArgs) Handles btnExcel.Click
        Dim sfd As New SaveFileDialog()
        sfd.Filter = "Excel CSV (*.csv)|*.csv"
        sfd.FileName = "FinanceReport_" & DateTime.Now.ToString("yyyyMM") & ".csv"

        If sfd.ShowDialog() = DialogResult.OK Then
            Dim sb As New StringBuilder()

            ' Header lajur
            Dim headers = dgvLatestJobs.Columns.Cast(Of DataGridViewColumn)().Select(Function(c) $"""{c.HeaderText}""")
            sb.AppendLine(String.Join(",", headers))

            ' Baris data
            For Each row As DataGridViewRow In dgvLatestJobs.Rows
                If Not row.IsNewRow Then
                    Dim cells = row.Cells.Cast(Of DataGridViewCell)().Select(Function(c) $"""{If(c.Value?.ToString(), "").Replace("""", """""")}""")
                    sb.AppendLine(String.Join(",", cells))
                End If
            Next

            File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8)
            MessageBox.Show("Laporan Excel (CSV) berjaya disimpan!", "Berjaya", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        PrintDlg1.Document = PrintDoc1
        If PrintDlg1.ShowDialog() = DialogResult.OK Then
            PrintDoc1.Print()
        End If
    End Sub

    Private Sub PrintDoc1_PrintPage(sender As Object, e As PrintPageEventArgs) Handles PrintDoc1.PrintPage
        Dim g = e.Graphics
        Dim y As Integer = 40
        Dim fTitle As New Font("Segoe UI", 16, FontStyle.Bold)
        Dim fNormal As New Font("Segoe UI", 10)

        g.DrawString("Tangga Terbang Workshop - Finance Report", fTitle, Brushes.Black, 40, y)
        y += 40
        g.DrawString("Tarikh: " & DateTime.Now.ToString("dd/MM/yyyy"), fNormal, Brushes.Black, 40, y)
        y += 30
        g.DrawString("Total Sales: " & lblTotalSales.Text, fNormal, Brushes.Black, 40, y)
        y += 22
        g.DrawString("Jobs Completed: " & lblJobsCompleted.Text, fNormal, Brushes.Black, 40, y)
        y += 22
        g.DrawString("Total Cost: " & lblTotalCost.Text, fNormal, Brushes.Black, 40, y)
        y += 35

        ' Cetak jadual Latest Completed Job
        g.DrawString("No.Job Customer RM", New Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 40, y)
        y += 25
        For Each row As DataGridViewRow In dgvLatestJobs.Rows
            If Not row.IsNewRow Then
                Dim line As String = $"{row.Cells(0).Value,-14} {row.Cells(1).Value,-24} {row.Cells(2).Value}"
                g.DrawString(line, fNormal, Brushes.Black, 40, y)
                y += 22
            End If
        Next
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim result As DialogResult = MessageBox.Show(
        "Adakah anda pasti mahu log keluar?",
        "Pengesahan Log Keluar",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    )

        If result = DialogResult.Yes Then
            ' Buka semula form login (tukar LoginForm ikut nama sebenar form login anda)
            Dim login As New LoginForm()
            login.Show()

            ' Tutup semua form lain yang masih terbuka/tersembunyi kecuali LoginForm
            For i As Integer = Application.OpenForms.Count - 1 To 0 Step -1
                Dim frm As Form = Application.OpenForms(i)
                If frm IsNot login Then
                    frm.Hide()
                End If
            Next
        End If
    End Sub
End Class