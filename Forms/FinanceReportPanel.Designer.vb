<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FinanceReportPanel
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
        Dim ChartArea1 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New DataVisualization.Charting.ChartArea()
        Dim Legend1 As System.Windows.Forms.DataVisualization.Charting.Legend = New DataVisualization.Charting.Legend()
        Dim Series1 As System.Windows.Forms.DataVisualization.Charting.Series = New DataVisualization.Charting.Series()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FinanceReportPanel))
        Panel1 = New Panel()
        Button1 = New Button()
        btnLogout = New Button()
        btnWorkTracker = New Button()
        brnFinanceReport = New Button()
        btnStock = New Button()
        btnJob = New Button()
        btnDashboard = New Button()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        lblTitle = New Label()
        Panel2 = New Panel()
        lblTotalSales = New Label()
        Label2 = New Label()
        Panel3 = New Panel()
        lblJobsCompleted = New Label()
        Label4 = New Label()
        Panel4 = New Panel()
        lblTotalCostOut = New Label()
        lblTotalCost = New Label()
        cmbPeriod = New ComboBox()
        BtnPDF = New Button()
        btnExcel = New Button()
        btnPrint = New Button()
        Label3 = New Label()
        dgvLatestJobs = New DataGridView()
        colNoJob = New DataGridViewTextBoxColumn()
        colCustomer = New DataGridViewTextBoxColumn()
        colRM = New DataGridViewTextBoxColumn()
        chartSales = New DataVisualization.Charting.Chart()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        Panel3.SuspendLayout()
        Panel4.SuspendLayout()
        CType(dgvLatestJobs, ComponentModel.ISupportInitialize).BeginInit()
        CType(chartSales, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        Panel1.Controls.Add(Button1)
        Panel1.Controls.Add(btnLogout)
        Panel1.Controls.Add(btnWorkTracker)
        Panel1.Controls.Add(brnFinanceReport)
        Panel1.Controls.Add(btnStock)
        Panel1.Controls.Add(btnJob)
        Panel1.Controls.Add(btnDashboard)
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(PictureBox1)
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(284, 772)
        Panel1.TabIndex = 34
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.Transparent
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Agency FB", 12F)
        Button1.Location = New Point(24, 643)
        Button1.Name = "Button1"
        Button1.Size = New Size(84, 49)
        Button1.TabIndex = 47
        Button1.Text = "Logout"
        Button1.TextAlign = ContentAlignment.MiddleLeft
        Button1.UseVisualStyleBackColor = False
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Transparent
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Agency FB", 12F)
        btnLogout.Location = New Point(34, 1067)
        btnLogout.Margin = New Padding(4, 5, 4, 5)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(120, 82)
        btnLogout.TabIndex = 46
        btnLogout.Text = "Logout"
        btnLogout.TextAlign = ContentAlignment.MiddleLeft
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' btnWorkTracker
        ' 
        btnWorkTracker.BackColor = Color.Transparent
        btnWorkTracker.FlatStyle = FlatStyle.Flat
        btnWorkTracker.Font = New Font("Agency FB", 12F)
        btnWorkTracker.Location = New Point(24, 552)
        btnWorkTracker.Name = "btnWorkTracker"
        btnWorkTracker.Size = New Size(210, 63)
        btnWorkTracker.TabIndex = 6
        btnWorkTracker.Text = "Work Tracker"
        btnWorkTracker.TextAlign = ContentAlignment.MiddleLeft
        btnWorkTracker.UseVisualStyleBackColor = False
        ' 
        ' brnFinanceReport
        ' 
        brnFinanceReport.BackColor = Color.Khaki
        brnFinanceReport.FlatStyle = FlatStyle.Flat
        brnFinanceReport.Font = New Font("Agency FB", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        brnFinanceReport.Location = New Point(24, 453)
        brnFinanceReport.Name = "brnFinanceReport"
        brnFinanceReport.Size = New Size(210, 63)
        brnFinanceReport.TabIndex = 5
        brnFinanceReport.Text = "Finance Report"
        brnFinanceReport.TextAlign = ContentAlignment.MiddleLeft
        brnFinanceReport.UseVisualStyleBackColor = False
        ' 
        ' btnStock
        ' 
        btnStock.BackColor = Color.Transparent
        btnStock.FlatStyle = FlatStyle.Flat
        btnStock.Font = New Font("Agency FB", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnStock.Location = New Point(24, 362)
        btnStock.Name = "btnStock"
        btnStock.Size = New Size(210, 63)
        btnStock.TabIndex = 4
        btnStock.Text = "Stock"
        btnStock.TextAlign = ContentAlignment.MiddleLeft
        btnStock.UseVisualStyleBackColor = False
        ' 
        ' btnJob
        ' 
        btnJob.BackColor = Color.Transparent
        btnJob.FlatStyle = FlatStyle.Flat
        btnJob.Font = New Font("Agency FB", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnJob.Location = New Point(24, 272)
        btnJob.Name = "btnJob"
        btnJob.Size = New Size(210, 63)
        btnJob.TabIndex = 3
        btnJob.Text = "Job"
        btnJob.TextAlign = ContentAlignment.MiddleLeft
        btnJob.UseVisualStyleBackColor = False
        ' 
        ' btnDashboard
        ' 
        btnDashboard.BackColor = Color.Transparent
        btnDashboard.FlatStyle = FlatStyle.Flat
        btnDashboard.Font = New Font("Agency FB", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnDashboard.Location = New Point(24, 190)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(210, 63)
        btnDashboard.TabIndex = 2
        btnDashboard.Text = "Dashboard"
        btnDashboard.TextAlign = ContentAlignment.MiddleLeft
        btnDashboard.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Agency FB", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(123, 53)
        Label1.Name = "Label1"
        Label1.Size = New Size(124, 52)
        Label1.TabIndex = 1
        Label1.Text = "Tangga Terbang" & vbCrLf & "Workshop" & vbCrLf
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.Yellow
        PictureBox1.Location = New Point(24, 45)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(84, 82)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Bahnschrift Condensed", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(321, 27)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(403, 116)
        lblTitle.TabIndex = 35
        lblTitle.Text = "Finance Report For The " & vbCrLf & "[Month]"
        ' 
        ' Panel2
        ' 
        Panel2.BorderStyle = BorderStyle.FixedSingle
        Panel2.Controls.Add(lblTotalSales)
        Panel2.Controls.Add(Label2)
        Panel2.Location = New Point(317, 178)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(315, 139)
        Panel2.TabIndex = 36
        ' 
        ' lblTotalSales
        ' 
        lblTotalSales.Font = New Font("Bahnschrift Condensed", 28F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblTotalSales.ImageAlign = ContentAlignment.MiddleLeft
        lblTotalSales.Location = New Point(-1, 42)
        lblTotalSales.Name = "lblTotalSales"
        lblTotalSales.Size = New Size(311, 78)
        lblTotalSales.TabIndex = 1
        lblTotalSales.Text = "RM 24000"
        ' 
        ' Label2
        ' 
        Label2.Font = New Font("SimSun", 9F)
        Label2.Location = New Point(14, 13)
        Label2.Name = "Label2"
        Label2.Size = New Size(109, 27)
        Label2.TabIndex = 0
        Label2.Text = "Total Sales"
        ' 
        ' Panel3
        ' 
        Panel3.BorderStyle = BorderStyle.FixedSingle
        Panel3.Controls.Add(lblJobsCompleted)
        Panel3.Controls.Add(Label4)
        Panel3.Location = New Point(663, 178)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(315, 139)
        Panel3.TabIndex = 37
        ' 
        ' lblJobsCompleted
        ' 
        lblJobsCompleted.Font = New Font("Bahnschrift Condensed", 28F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblJobsCompleted.ImageAlign = ContentAlignment.MiddleLeft
        lblJobsCompleted.Location = New Point(14, 42)
        lblJobsCompleted.Name = "lblJobsCompleted"
        lblJobsCompleted.Size = New Size(137, 78)
        lblJobsCompleted.TabIndex = 1
        lblJobsCompleted.Text = "86"
        ' 
        ' Label4
        ' 
        Label4.Font = New Font("SimSun", 9F)
        Label4.Location = New Point(14, 13)
        Label4.Name = "Label4"
        Label4.Size = New Size(151, 27)
        Label4.TabIndex = 0
        Label4.Text = "Jobs Completed"
        ' 
        ' Panel4
        ' 
        Panel4.BorderStyle = BorderStyle.FixedSingle
        Panel4.Controls.Add(lblTotalCostOut)
        Panel4.Controls.Add(lblTotalCost)
        Panel4.Location = New Point(1007, 178)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(315, 139)
        Panel4.TabIndex = 38
        ' 
        ' lblTotalCostOut
        ' 
        lblTotalCostOut.Font = New Font("Bahnschrift Condensed", 28F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblTotalCostOut.ImageAlign = ContentAlignment.MiddleLeft
        lblTotalCostOut.Location = New Point(-1, 42)
        lblTotalCostOut.Name = "lblTotalCostOut"
        lblTotalCostOut.Size = New Size(311, 78)
        lblTotalCostOut.TabIndex = 1
        lblTotalCostOut.Text = "RM 15,294"
        ' 
        ' lblTotalCost
        ' 
        lblTotalCost.Font = New Font("SimSun", 9F)
        lblTotalCost.Location = New Point(14, 13)
        lblTotalCost.Name = "lblTotalCost"
        lblTotalCost.Size = New Size(109, 27)
        lblTotalCost.TabIndex = 0
        lblTotalCost.Text = "Total Cost Of Part"
        ' 
        ' cmbPeriod
        ' 
        cmbPeriod.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPeriod.FormattingEnabled = True
        cmbPeriod.Items.AddRange(New Object() {"This Month", "Last Month", "This Year"})
        cmbPeriod.Location = New Point(787, 53)
        cmbPeriod.Name = "cmbPeriod"
        cmbPeriod.Size = New Size(180, 33)
        cmbPeriod.TabIndex = 39
        ' 
        ' BtnPDF
        ' 
        BtnPDF.Font = New Font("Bahnschrift Condensed", 9F)
        BtnPDF.Location = New Point(983, 53)
        BtnPDF.Name = "BtnPDF"
        BtnPDF.Size = New Size(106, 60)
        BtnPDF.TabIndex = 40
        BtnPDF.Text = "PDF"
        BtnPDF.UseVisualStyleBackColor = True
        ' 
        ' btnExcel
        ' 
        btnExcel.Font = New Font("Bahnschrift Condensed", 9F)
        btnExcel.Location = New Point(1101, 53)
        btnExcel.Name = "btnExcel"
        btnExcel.Size = New Size(106, 60)
        btnExcel.TabIndex = 41
        btnExcel.Text = "Excel"
        btnExcel.UseVisualStyleBackColor = True
        ' 
        ' btnPrint
        ' 
        btnPrint.Font = New Font("Bahnschrift Condensed", 9F)
        btnPrint.Location = New Point(1216, 53)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(106, 60)
        btnPrint.TabIndex = 42
        btnPrint.Text = "Print"
        btnPrint.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.Font = New Font("Agency FB", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(841, 343)
        Label3.Name = "Label3"
        Label3.Size = New Size(343, 43)
        Label3.TabIndex = 44
        Label3.Text = "Latest Completed Job"
        Label3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' dgvLatestJobs
        ' 
        dgvLatestJobs.AllowUserToAddRows = False
        dgvLatestJobs.AllowUserToDeleteRows = False
        dgvLatestJobs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvLatestJobs.BackgroundColor = Color.White
        dgvLatestJobs.BorderStyle = BorderStyle.None
        dgvLatestJobs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvLatestJobs.Columns.AddRange(New DataGridViewColumn() {colNoJob, colCustomer, colRM})
        dgvLatestJobs.Location = New Point(841, 389)
        dgvLatestJobs.Name = "dgvLatestJobs"
        dgvLatestJobs.ReadOnly = True
        dgvLatestJobs.RowHeadersVisible = False
        dgvLatestJobs.RowHeadersWidth = 62
        dgvLatestJobs.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvLatestJobs.Size = New Size(481, 348)
        dgvLatestJobs.TabIndex = 45
        ' 
        ' colNoJob
        ' 
        colNoJob.HeaderText = "No Jobs"
        colNoJob.MinimumWidth = 8
        colNoJob.Name = "colNoJob"
        colNoJob.ReadOnly = True
        ' 
        ' colCustomer
        ' 
        colCustomer.HeaderText = "Customer"
        colCustomer.MinimumWidth = 8
        colCustomer.Name = "colCustomer"
        colCustomer.ReadOnly = True
        ' 
        ' colRM
        ' 
        colRM.HeaderText = "RM"
        colRM.MinimumWidth = 8
        colRM.Name = "colRM"
        colRM.ReadOnly = True
        ' 
        ' chartSales
        ' 
        ChartArea1.Name = "ChartArea1"
        chartSales.ChartAreas.Add(ChartArea1)
        Legend1.Name = "Legend1"
        chartSales.Legends.Add(Legend1)
        chartSales.Location = New Point(353, 343)
        chartSales.Margin = New Padding(4, 5, 4, 5)
        chartSales.Name = "chartSales"
        Series1.ChartArea = "ChartArea1"
        Series1.Legend = "Legend1"
        Series1.Name = "Series1"
        chartSales.Series.Add(Series1)
        chartSales.Size = New Size(436, 403)
        chartSales.TabIndex = 46
        chartSales.Text = "Chart1"
        ' 
        ' FinanceReportPanel
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1369, 767)
        Controls.Add(chartSales)
        Controls.Add(dgvLatestJobs)
        Controls.Add(Label3)
        Controls.Add(btnPrint)
        Controls.Add(btnExcel)
        Controls.Add(BtnPDF)
        Controls.Add(cmbPeriod)
        Controls.Add(Panel4)
        Controls.Add(Panel3)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Controls.Add(lblTitle)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "FinanceReportPanel"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Finance Report"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        Panel3.ResumeLayout(False)
        Panel4.ResumeLayout(False)
        CType(dgvLatestJobs, ComponentModel.ISupportInitialize).EndInit()
        CType(chartSales, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnWorkTracker As Button
    Friend WithEvents brnFinanceReport As Button
    Friend WithEvents btnStock As Button
    Friend WithEvents btnJob As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblTitle As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents lblTotalSales As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents lblJobsCompleted As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel4 As Panel
    Friend WithEvents lblTotalCostOut As Label
    Friend WithEvents lblTotalCost As Label
    Friend WithEvents cmbPeriod As ComboBox
    Friend WithEvents BtnPDF As Button
    Friend WithEvents btnExcel As Button
    Friend WithEvents btnPrint As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents dgvLatestJobs As DataGridView
    Friend WithEvents colNoJob As DataGridViewTextBoxColumn
    Friend WithEvents colCustomer As DataGridViewTextBoxColumn
    Friend WithEvents colRM As DataGridViewTextBoxColumn
    Friend WithEvents chartSales As DataVisualization.Charting.Chart
    Friend WithEvents btnLogout As Button
    Friend WithEvents Button1 As Button
End Class
