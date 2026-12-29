<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Dashboard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Dashboard))
        TableLayoutPanel1 = New TableLayoutPanel()
        PanelMain = New Panel()
        TableLayoutPanel3 = New TableLayoutPanel()
        FlowLayoutPanel2 = New FlowLayoutPanel()
        lblDashboard = New Label()
        Panel7 = New Panel()
        btnNewJob = New Button()
        FlowLayoutPanel3 = New FlowLayoutPanel()
        Panel5 = New Panel()
        Panel2 = New Panel()
        lblTodayJobs = New Label()
        Label2 = New Label()
        Panel9 = New Panel()
        Panel8 = New Panel()
        Panel3 = New Panel()
        Panel6 = New Panel()
        lblInProgress = New Label()
        Label3 = New Label()
        Panel10 = New Panel()
        Panel4 = New Panel()
        lblDone = New Label()
        Label4 = New Label()
        FlowLayoutPanel4 = New FlowLayoutPanel()
        Panel11 = New Panel()
        dgvNewJobs = New DataGridView()
        colNoJobd = New DataGridViewTextBoxColumn()
        colCustomers = New DataGridViewTextBoxColumn()
        colStatus = New DataGridViewTextBoxColumn()
        FlowLayoutPanel5 = New FlowLayoutPanel()
        Panel12 = New Panel()
        Label5 = New Label()
        panelSidebar = New Panel()
        TableLayoutPanel2 = New TableLayoutPanel()
        btnLogout = New Button()
        btnWorkTracker = New Button()
        btnFinanceReport = New Button()
        btnStock = New Button()
        btnJob = New Button()
        btnDashboard = New Button()
        headerPanel = New FlowLayoutPanel()
        PictureBox1 = New PictureBox()
        Label1 = New Label()
        TableLayoutPanel1.SuspendLayout()
        PanelMain.SuspendLayout()
        TableLayoutPanel3.SuspendLayout()
        FlowLayoutPanel2.SuspendLayout()
        FlowLayoutPanel3.SuspendLayout()
        Panel2.SuspendLayout()
        Panel3.SuspendLayout()
        Panel4.SuspendLayout()
        FlowLayoutPanel4.SuspendLayout()
        CType(dgvNewJobs, ComponentModel.ISupportInitialize).BeginInit()
        FlowLayoutPanel5.SuspendLayout()
        panelSidebar.SuspendLayout()
        TableLayoutPanel2.SuspendLayout()
        headerPanel.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 2
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 23.4299526F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 76.5700455F))
        TableLayoutPanel1.Controls.Add(PanelMain, 1, 0)
        TableLayoutPanel1.Controls.Add(panelSidebar, 0, 0)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 1
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        TableLayoutPanel1.Size = New Size(1046, 763)
        TableLayoutPanel1.TabIndex = 8
        ' 
        ' PanelMain
        ' 
        PanelMain.Controls.Add(TableLayoutPanel3)
        PanelMain.Dock = DockStyle.Fill
        PanelMain.Location = New Point(248, 3)
        PanelMain.Name = "PanelMain"
        PanelMain.Size = New Size(795, 757)
        PanelMain.TabIndex = 9
        ' 
        ' TableLayoutPanel3
        ' 
        TableLayoutPanel3.ColumnCount = 1
        TableLayoutPanel3.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        TableLayoutPanel3.Controls.Add(FlowLayoutPanel2, 0, 0)
        TableLayoutPanel3.Controls.Add(FlowLayoutPanel3, 0, 1)
        TableLayoutPanel3.Controls.Add(FlowLayoutPanel4, 0, 3)
        TableLayoutPanel3.Controls.Add(FlowLayoutPanel5, 0, 2)
        TableLayoutPanel3.Dock = DockStyle.Fill
        TableLayoutPanel3.Location = New Point(0, 0)
        TableLayoutPanel3.Name = "TableLayoutPanel3"
        TableLayoutPanel3.RowCount = 4
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 42.21453F))
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 42.21453F))
        TableLayoutPanel3.RowStyles.Add(New RowStyle(SizeType.Percent, 15.5709333F))
        TableLayoutPanel3.RowStyles.Add(New RowStyle())
        TableLayoutPanel3.Size = New Size(795, 757)
        TableLayoutPanel3.TabIndex = 10
        ' 
        ' FlowLayoutPanel2
        ' 
        FlowLayoutPanel2.Controls.Add(lblDashboard)
        FlowLayoutPanel2.Controls.Add(Panel7)
        FlowLayoutPanel2.Controls.Add(btnNewJob)
        FlowLayoutPanel2.Dock = DockStyle.Fill
        FlowLayoutPanel2.Location = New Point(3, 3)
        FlowLayoutPanel2.Name = "FlowLayoutPanel2"
        FlowLayoutPanel2.Size = New Size(789, 116)
        FlowLayoutPanel2.TabIndex = 0
        ' 
        ' lblDashboard
        ' 
        lblDashboard.AutoSize = True
        lblDashboard.Font = New Font("Bahnschrift Condensed", 24.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDashboard.Location = New Point(2, 0)
        lblDashboard.Margin = New Padding(2, 0, 2, 0)
        lblDashboard.Name = "lblDashboard"
        lblDashboard.Size = New Size(130, 39)
        lblDashboard.TabIndex = 10
        lblDashboard.Text = "Dashboard"
        ' 
        ' Panel7
        ' 
        Panel7.Location = New Point(137, 3)
        Panel7.Name = "Panel7"
        Panel7.Size = New Size(485, 39)
        Panel7.TabIndex = 12
        ' 
        ' btnNewJob
        ' 
        btnNewJob.BackColor = Color.Khaki
        btnNewJob.FlatStyle = FlatStyle.Flat
        btnNewJob.Font = New Font("Bahnschrift SemiBold", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnNewJob.Location = New Point(627, 2)
        btnNewJob.Margin = New Padding(2)
        btnNewJob.Name = "btnNewJob"
        btnNewJob.Size = New Size(139, 32)
        btnNewJob.TabIndex = 11
        btnNewJob.Text = "+ New Jobs"
        btnNewJob.UseVisualStyleBackColor = False
        ' 
        ' FlowLayoutPanel3
        ' 
        FlowLayoutPanel3.Controls.Add(Panel5)
        FlowLayoutPanel3.Controls.Add(Panel2)
        FlowLayoutPanel3.Controls.Add(Panel8)
        FlowLayoutPanel3.Controls.Add(Panel3)
        FlowLayoutPanel3.Controls.Add(Panel10)
        FlowLayoutPanel3.Controls.Add(Panel4)
        FlowLayoutPanel3.Dock = DockStyle.Fill
        FlowLayoutPanel3.Location = New Point(3, 125)
        FlowLayoutPanel3.Name = "FlowLayoutPanel3"
        FlowLayoutPanel3.Size = New Size(789, 116)
        FlowLayoutPanel3.TabIndex = 1
        ' 
        ' Panel5
        ' 
        Panel5.Location = New Point(3, 3)
        Panel5.Name = "Panel5"
        Panel5.Size = New Size(32, 100)
        Panel5.TabIndex = 13
        ' 
        ' Panel2
        ' 
        Panel2.BorderStyle = BorderStyle.FixedSingle
        Panel2.Controls.Add(lblTodayJobs)
        Panel2.Controls.Add(Label2)
        Panel2.Controls.Add(Panel9)
        Panel2.Location = New Point(40, 2)
        Panel2.Margin = New Padding(2)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(176, 84)
        Panel2.TabIndex = 10
        ' 
        ' lblTodayJobs
        ' 
        lblTodayJobs.Font = New Font("Bahnschrift Condensed", 28.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblTodayJobs.ImageAlign = ContentAlignment.MiddleLeft
        lblTodayJobs.Location = New Point(10, 25)
        lblTodayJobs.Margin = New Padding(2, 0, 2, 0)
        lblTodayJobs.Name = "lblTodayJobs"
        lblTodayJobs.Size = New Size(46, 47)
        lblTodayJobs.TabIndex = 1
        lblTodayJobs.Text = "-"
        ' 
        ' Label2
        ' 
        Label2.Font = New Font("SimSun", 9.0F)
        Label2.Location = New Point(10, 8)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(76, 16)
        Label2.TabIndex = 0
        Label2.Text = "Today Jobs"
        ' 
        ' Panel9
        ' 
        Panel9.Location = New Point(10, 24)
        Panel9.Name = "Panel9"
        Panel9.Size = New Size(18, 100)
        Panel9.TabIndex = 15
        ' 
        ' Panel8
        ' 
        Panel8.Location = New Point(221, 3)
        Panel8.Name = "Panel8"
        Panel8.Size = New Size(34, 100)
        Panel8.TabIndex = 14
        ' 
        ' Panel3
        ' 
        Panel3.BorderStyle = BorderStyle.FixedSingle
        Panel3.Controls.Add(Panel6)
        Panel3.Controls.Add(lblInProgress)
        Panel3.Controls.Add(Label3)
        Panel3.Location = New Point(260, 2)
        Panel3.Margin = New Padding(2)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(176, 84)
        Panel3.TabIndex = 11
        ' 
        ' Panel6
        ' 
        Panel6.Location = New Point(170, 8)
        Panel6.Name = "Panel6"
        Panel6.Size = New Size(18, 100)
        Panel6.TabIndex = 14
        ' 
        ' lblInProgress
        ' 
        lblInProgress.Font = New Font("Bahnschrift Condensed", 28.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblInProgress.ImageAlign = ContentAlignment.MiddleLeft
        lblInProgress.Location = New Point(15, 24)
        lblInProgress.Margin = New Padding(2, 0, 2, 0)
        lblInProgress.Name = "lblInProgress"
        lblInProgress.Size = New Size(46, 47)
        lblInProgress.TabIndex = 2
        lblInProgress.Text = "-"
        lblInProgress.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label3
        ' 
        Label3.Font = New Font("SimSun", 9.0F)
        Label3.Location = New Point(15, 8)
        Label3.Margin = New Padding(2, 0, 2, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(76, 16)
        Label3.TabIndex = 1
        Label3.Text = "In Progress"
        ' 
        ' Panel10
        ' 
        Panel10.Location = New Point(441, 3)
        Panel10.Name = "Panel10"
        Panel10.Size = New Size(32, 100)
        Panel10.TabIndex = 15
        ' 
        ' Panel4
        ' 
        Panel4.BorderStyle = BorderStyle.FixedSingle
        Panel4.Controls.Add(lblDone)
        Panel4.Controls.Add(Label4)
        Panel4.Location = New Point(478, 2)
        Panel4.Margin = New Padding(2)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(176, 84)
        Panel4.TabIndex = 12
        ' 
        ' lblDone
        ' 
        lblDone.Font = New Font("Bahnschrift Condensed", 28.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblDone.ImageAlign = ContentAlignment.MiddleLeft
        lblDone.Location = New Point(13, 24)
        lblDone.Margin = New Padding(2, 0, 2, 0)
        lblDone.Name = "lblDone"
        lblDone.Size = New Size(46, 47)
        lblDone.TabIndex = 3
        lblDone.Text = "-"
        lblDone.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label4
        ' 
        Label4.Font = New Font("SimSun", 9.0F)
        Label4.Location = New Point(13, 8)
        Label4.Margin = New Padding(2, 0, 2, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(76, 16)
        Label4.TabIndex = 2
        Label4.Text = "Done"
        ' 
        ' FlowLayoutPanel4
        ' 
        FlowLayoutPanel4.Controls.Add(Panel11)
        FlowLayoutPanel4.Controls.Add(dgvNewJobs)
        FlowLayoutPanel4.Dock = DockStyle.Fill
        FlowLayoutPanel4.Location = New Point(3, 292)
        FlowLayoutPanel4.Name = "FlowLayoutPanel4"
        FlowLayoutPanel4.Size = New Size(789, 462)
        FlowLayoutPanel4.TabIndex = 15
        ' 
        ' Panel11
        ' 
        Panel11.Location = New Point(3, 3)
        Panel11.Name = "Panel11"
        Panel11.Size = New Size(32, 100)
        Panel11.TabIndex = 14
        ' 
        ' dgvNewJobs
        ' 
        dgvNewJobs.AllowUserToAddRows = False
        dgvNewJobs.AllowUserToDeleteRows = False
        dgvNewJobs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvNewJobs.BackgroundColor = Color.White
        dgvNewJobs.BorderStyle = BorderStyle.None
        dgvNewJobs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvNewJobs.Columns.AddRange(New DataGridViewColumn() {colNoJobd, colCustomers, colStatus})
        dgvNewJobs.Location = New Point(40, 2)
        dgvNewJobs.Margin = New Padding(2)
        dgvNewJobs.Name = "dgvNewJobs"
        dgvNewJobs.ReadOnly = True
        dgvNewJobs.RowHeadersVisible = False
        dgvNewJobs.RowHeadersWidth = 62
        dgvNewJobs.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvNewJobs.Size = New Size(582, 247)
        dgvNewJobs.TabIndex = 15
        ' 
        ' colNoJobd
        ' 
        colNoJobd.HeaderText = "No Jobs"
        colNoJobd.MinimumWidth = 10
        colNoJobd.Name = "colNoJobd"
        colNoJobd.ReadOnly = True
        ' 
        ' colCustomers
        ' 
        colCustomers.HeaderText = "Customers"
        colCustomers.MinimumWidth = 8
        colCustomers.Name = "colCustomers"
        colCustomers.ReadOnly = True
        ' 
        ' colStatus
        ' 
        colStatus.HeaderText = "Status"
        colStatus.MinimumWidth = 8
        colStatus.Name = "colStatus"
        colStatus.ReadOnly = True
        ' 
        ' FlowLayoutPanel5
        ' 
        FlowLayoutPanel5.Controls.Add(Panel12)
        FlowLayoutPanel5.Controls.Add(Label5)
        FlowLayoutPanel5.Dock = DockStyle.Fill
        FlowLayoutPanel5.Location = New Point(3, 247)
        FlowLayoutPanel5.Name = "FlowLayoutPanel5"
        FlowLayoutPanel5.Size = New Size(789, 39)
        FlowLayoutPanel5.TabIndex = 16
        ' 
        ' Panel12
        ' 
        Panel12.Location = New Point(3, 3)
        Panel12.Name = "Panel12"
        Panel12.Size = New Size(32, 24)
        Panel12.TabIndex = 17
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Bahnschrift Condensed", 16.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(40, 0)
        Label5.Margin = New Padding(2, 0, 2, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(81, 27)
        Label5.TabIndex = 7
        Label5.Text = "New Jobs"
        ' 
        ' panelSidebar
        ' 
        panelSidebar.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        panelSidebar.Controls.Add(TableLayoutPanel2)
        panelSidebar.Dock = DockStyle.Fill
        panelSidebar.Location = New Point(2, 2)
        panelSidebar.Margin = New Padding(2)
        panelSidebar.Name = "panelSidebar"
        panelSidebar.Size = New Size(241, 759)
        panelSidebar.TabIndex = 1
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.ColumnCount = 1
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 20.0F))
        TableLayoutPanel2.Controls.Add(btnLogout, 0, 6)
        TableLayoutPanel2.Controls.Add(btnWorkTracker, 0, 5)
        TableLayoutPanel2.Controls.Add(btnFinanceReport, 0, 4)
        TableLayoutPanel2.Controls.Add(btnStock, 0, 3)
        TableLayoutPanel2.Controls.Add(btnJob, 0, 2)
        TableLayoutPanel2.Controls.Add(btnDashboard, 0, 1)
        TableLayoutPanel2.Controls.Add(headerPanel, 0, 0)
        TableLayoutPanel2.Dock = DockStyle.Fill
        TableLayoutPanel2.Location = New Point(0, 0)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 7
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 21.343874F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 7.1146245F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 6.85112F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 7.246377F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 7.5098815F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 25.559948F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 24.242424F))
        TableLayoutPanel2.Size = New Size(241, 759)
        TableLayoutPanel2.TabIndex = 8
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Transparent
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Agency FB", 12.0F)
        btnLogout.Location = New Point(2, 576)
        btnLogout.Margin = New Padding(2)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(59, 29)
        btnLogout.TabIndex = 8
        btnLogout.Text = "Logout"
        btnLogout.TextAlign = ContentAlignment.MiddleLeft
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' btnWorkTracker
        ' 
        btnWorkTracker.BackColor = Color.Transparent
        btnWorkTracker.FlatStyle = FlatStyle.Flat
        btnWorkTracker.Font = New Font("Agency FB", 12.0F)
        btnWorkTracker.Location = New Point(2, 382)
        btnWorkTracker.Margin = New Padding(2)
        btnWorkTracker.Name = "btnWorkTracker"
        btnWorkTracker.Size = New Size(147, 38)
        btnWorkTracker.TabIndex = 7
        btnWorkTracker.Text = "Work Tracker"
        btnWorkTracker.TextAlign = ContentAlignment.MiddleLeft
        btnWorkTracker.UseVisualStyleBackColor = False
        ' 
        ' btnFinanceReport
        ' 
        btnFinanceReport.BackColor = Color.Transparent
        btnFinanceReport.FlatStyle = FlatStyle.Flat
        btnFinanceReport.Font = New Font("Agency FB", 12.0F)
        btnFinanceReport.Location = New Point(2, 325)
        btnFinanceReport.Margin = New Padding(2)
        btnFinanceReport.Name = "btnFinanceReport"
        btnFinanceReport.Size = New Size(147, 38)
        btnFinanceReport.TabIndex = 6
        btnFinanceReport.Text = "Finance Report"
        btnFinanceReport.TextAlign = ContentAlignment.MiddleLeft
        btnFinanceReport.UseVisualStyleBackColor = False
        ' 
        ' btnStock
        ' 
        btnStock.BackColor = Color.Transparent
        btnStock.FlatStyle = FlatStyle.Flat
        btnStock.Font = New Font("Agency FB", 12.0F)
        btnStock.Location = New Point(2, 270)
        btnStock.Margin = New Padding(2)
        btnStock.Name = "btnStock"
        btnStock.Size = New Size(147, 38)
        btnStock.TabIndex = 5
        btnStock.Text = "Stock"
        btnStock.TextAlign = ContentAlignment.MiddleLeft
        btnStock.UseVisualStyleBackColor = False
        ' 
        ' btnJob
        ' 
        btnJob.BackColor = Color.Transparent
        btnJob.FlatStyle = FlatStyle.Flat
        btnJob.Font = New Font("Agency FB", 12.0F)
        btnJob.Location = New Point(2, 218)
        btnJob.Margin = New Padding(2)
        btnJob.Name = "btnJob"
        btnJob.Size = New Size(147, 38)
        btnJob.TabIndex = 4
        btnJob.Text = "Job"
        btnJob.TextAlign = ContentAlignment.MiddleLeft
        btnJob.UseVisualStyleBackColor = False
        ' 
        ' btnDashboard
        ' 
        btnDashboard.BackColor = Color.Khaki
        btnDashboard.FlatStyle = FlatStyle.Flat
        btnDashboard.Font = New Font("Agency FB", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDashboard.Location = New Point(2, 164)
        btnDashboard.Margin = New Padding(2)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(147, 38)
        btnDashboard.TabIndex = 3
        btnDashboard.Text = "Dashboard"
        btnDashboard.TextAlign = ContentAlignment.MiddleLeft
        btnDashboard.UseVisualStyleBackColor = False
        ' 
        ' headerPanel
        ' 
        headerPanel.Controls.Add(PictureBox1)
        headerPanel.Controls.Add(Label1)
        headerPanel.Dock = DockStyle.Fill
        headerPanel.Location = New Point(3, 3)
        headerPanel.Name = "headerPanel"
        headerPanel.Size = New Size(235, 156)
        headerPanel.TabIndex = 0
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.Yellow
        PictureBox1.Location = New Point(2, 2)
        PictureBox1.Margin = New Padding(2)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(86, 87)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 4
        PictureBox1.TabStop = False
        ' 
        ' Label1
        ' 
        Label1.Font = New Font("Agency FB", 17.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(92, 0)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(132, 89)
        Label1.TabIndex = 5
        Label1.Text = "Tangga Terbang" & vbCrLf & "Workshop" & vbCrLf
        ' 
        ' Dashboard
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        AutoSize = True
        BackColor = Color.White
        ClientSize = New Size(1046, 763)
        Controls.Add(TableLayoutPanel1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Margin = New Padding(2)
        Name = "Dashboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = " Dashboard"
        TableLayoutPanel1.ResumeLayout(False)
        PanelMain.ResumeLayout(False)
        TableLayoutPanel3.ResumeLayout(False)
        FlowLayoutPanel2.ResumeLayout(False)
        FlowLayoutPanel2.PerformLayout()
        FlowLayoutPanel3.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        Panel3.ResumeLayout(False)
        Panel4.ResumeLayout(False)
        FlowLayoutPanel4.ResumeLayout(False)
        CType(dgvNewJobs, ComponentModel.ISupportInitialize).EndInit()
        FlowLayoutPanel5.ResumeLayout(False)
        FlowLayoutPanel5.PerformLayout()
        panelSidebar.ResumeLayout(False)
        TableLayoutPanel2.ResumeLayout(False)
        headerPanel.ResumeLayout(False)
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Private PanelMain As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents panelSidebar As Panel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents btnLogout As Button
    Friend WithEvents btnWorkTracker As Button
    Friend WithEvents btnFinanceReport As Button
    Friend WithEvents btnStock As Button
    Friend WithEvents btnJob As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents headerPanel As FlowLayoutPanel
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents Label5 As Label
    Friend WithEvents FlowLayoutPanel2 As FlowLayoutPanel
    Friend WithEvents Panel7 As Panel
    Friend WithEvents btnNewJob As Button
    Friend WithEvents lblDashboard As Label
    Friend WithEvents FlowLayoutPanel3 As FlowLayoutPanel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents lblTodayJobs As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel6 As Panel
    Friend WithEvents lblInProgress As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Panel4 As Panel
    Friend WithEvents lblDone As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel9 As Panel
    Friend WithEvents Panel8 As Panel
    Friend WithEvents Panel10 As Panel
    Friend WithEvents FlowLayoutPanel4 As FlowLayoutPanel
    Friend WithEvents Panel11 As Panel
    Friend WithEvents dgvNewJobs As DataGridView
    Friend WithEvents colNoJobd As DataGridViewTextBoxColumn
    Friend WithEvents colCustomers As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
    Friend WithEvents FlowLayoutPanel5 As FlowLayoutPanel
    Friend WithEvents Panel12 As Panel
End Class
