<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Dashboard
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Dashboard))
        btnRefresh = New Button()
        Panel4 = New Panel()
        lblDone = New Label()
        Label6 = New Label()
        Panel3 = New Panel()
        lblInProgress = New Label()
        Label4 = New Label()
        Panel2 = New Panel()
        lblMonthJob = New Label()
        Label5 = New Label()
        btnNewJobs = New Button()
        dgvNewJobs = New DataGridView()
        colNoJobd = New DataGridViewTextBoxColumn()
        colCustomers = New DataGridViewTextBoxColumn()
        colStatus = New DataGridViewTextBoxColumn()
        lblDashboard = New Label()
        Panel1 = New Panel()
        btnLogout = New Button()
        btnWorkTracker = New Button()
        btnFinanceReport = New Button()
        btnStock = New Button()
        btnJob = New Button()
        btnDashboard = New Button()
        Label7 = New Label()
        PictureBox2 = New PictureBox()
        Panel4.SuspendLayout()
        Panel3.SuspendLayout()
        Panel2.SuspendLayout()
        CType(dgvNewJobs, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnRefresh
        ' 
        btnRefresh.BackColor = Color.NavajoWhite
        btnRefresh.Font = New Font("Bahnschrift SemiCondensed", 9F)
        btnRefresh.Location = New Point(1184, 311)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(85, 35)
        btnRefresh.TabIndex = 36
        btnRefresh.Text = "Refresh"
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' Panel4
        ' 
        Panel4.BorderStyle = BorderStyle.FixedSingle
        Panel4.Controls.Add(lblDone)
        Panel4.Controls.Add(Label6)
        Panel4.Location = New Point(961, 116)
        Panel4.Margin = New Padding(4, 5, 4, 5)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(308, 172)
        Panel4.TabIndex = 33
        ' 
        ' lblDone
        ' 
        lblDone.Font = New Font("Bahnschrift Condensed", 28F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblDone.ImageAlign = ContentAlignment.MiddleLeft
        lblDone.Location = New Point(14, 72)
        lblDone.Name = "lblDone"
        lblDone.Size = New Size(260, 78)
        lblDone.TabIndex = 1
        lblDone.Text = "000000"
        ' 
        ' Label6
        ' 
        Label6.Font = New Font("SimSun", 9F)
        Label6.Location = New Point(14, 13)
        Label6.Name = "Label6"
        Label6.Size = New Size(192, 27)
        Label6.TabIndex = 0
        Label6.Text = "Done"
        ' 
        ' Panel3
        ' 
        Panel3.BorderStyle = BorderStyle.FixedSingle
        Panel3.Controls.Add(lblInProgress)
        Panel3.Controls.Add(Label4)
        Panel3.Location = New Point(645, 116)
        Panel3.Margin = New Padding(4, 5, 4, 5)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(308, 172)
        Panel3.TabIndex = 34
        ' 
        ' lblInProgress
        ' 
        lblInProgress.Font = New Font("Bahnschrift Condensed", 28F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblInProgress.ImageAlign = ContentAlignment.MiddleLeft
        lblInProgress.Location = New Point(14, 72)
        lblInProgress.Name = "lblInProgress"
        lblInProgress.Size = New Size(260, 78)
        lblInProgress.TabIndex = 1
        lblInProgress.Text = "000000"
        ' 
        ' Label4
        ' 
        Label4.Font = New Font("SimSun", 9F)
        Label4.Location = New Point(14, 13)
        Label4.Name = "Label4"
        Label4.Size = New Size(192, 27)
        Label4.TabIndex = 0
        Label4.Text = "In Progress"
        ' 
        ' Panel2
        ' 
        Panel2.BorderStyle = BorderStyle.FixedSingle
        Panel2.Controls.Add(lblMonthJob)
        Panel2.Controls.Add(Label5)
        Panel2.Location = New Point(329, 116)
        Panel2.Margin = New Padding(4, 5, 4, 5)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(308, 172)
        Panel2.TabIndex = 32
        ' 
        ' lblMonthJob
        ' 
        lblMonthJob.Font = New Font("Bahnschrift Condensed", 28F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblMonthJob.ImageAlign = ContentAlignment.MiddleLeft
        lblMonthJob.Location = New Point(14, 72)
        lblMonthJob.Name = "lblMonthJob"
        lblMonthJob.Size = New Size(260, 78)
        lblMonthJob.TabIndex = 1
        lblMonthJob.Text = "000000"
        ' 
        ' Label5
        ' 
        Label5.Font = New Font("SimSun", 9F)
        Label5.Location = New Point(14, 13)
        Label5.Name = "Label5"
        Label5.Size = New Size(192, 27)
        Label5.TabIndex = 0
        Label5.Text = "Jobs This Month"
        ' 
        ' btnNewJobs
        ' 
        btnNewJobs.BackColor = Color.Khaki
        btnNewJobs.Font = New Font("Bahnschrift SemiCondensed", 9F)
        btnNewJobs.Location = New Point(1144, 44)
        btnNewJobs.Name = "btnNewJobs"
        btnNewJobs.Size = New Size(125, 53)
        btnNewJobs.TabIndex = 35
        btnNewJobs.Text = "+ New Jobs"
        btnNewJobs.UseVisualStyleBackColor = False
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
        dgvNewJobs.Location = New Point(329, 354)
        dgvNewJobs.Margin = New Padding(4, 5, 4, 5)
        dgvNewJobs.Name = "dgvNewJobs"
        dgvNewJobs.ReadOnly = True
        dgvNewJobs.RowHeadersVisible = False
        dgvNewJobs.RowHeadersWidth = 62
        dgvNewJobs.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvNewJobs.Size = New Size(940, 362)
        dgvNewJobs.TabIndex = 31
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
        ' lblDashboard
        ' 
        lblDashboard.AutoSize = True
        lblDashboard.Font = New Font("Bahnschrift Condensed", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDashboard.Location = New Point(329, 44)
        lblDashboard.Name = "lblDashboard"
        lblDashboard.Size = New Size(194, 58)
        lblDashboard.TabIndex = 30
        lblDashboard.Text = "Dashboard"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        Panel1.Controls.Add(btnLogout)
        Panel1.Controls.Add(btnWorkTracker)
        Panel1.Controls.Add(btnFinanceReport)
        Panel1.Controls.Add(btnStock)
        Panel1.Controls.Add(btnJob)
        Panel1.Controls.Add(btnDashboard)
        Panel1.Controls.Add(Label7)
        Panel1.Controls.Add(PictureBox2)
        Panel1.Location = New Point(-1, -1)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(287, 800)
        Panel1.TabIndex = 29
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Transparent
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Agency FB", 12F)
        btnLogout.Location = New Point(24, 642)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(84, 48)
        btnLogout.TabIndex = 13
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
        ' btnFinanceReport
        ' 
        btnFinanceReport.BackColor = Color.Transparent
        btnFinanceReport.FlatStyle = FlatStyle.Flat
        btnFinanceReport.Font = New Font("Agency FB", 12F)
        btnFinanceReport.Location = New Point(24, 453)
        btnFinanceReport.Name = "btnFinanceReport"
        btnFinanceReport.Size = New Size(210, 63)
        btnFinanceReport.TabIndex = 5
        btnFinanceReport.Text = "Finance Report"
        btnFinanceReport.TextAlign = ContentAlignment.MiddleLeft
        btnFinanceReport.UseVisualStyleBackColor = False
        ' 
        ' btnStock
        ' 
        btnStock.BackColor = Color.Transparent
        btnStock.FlatStyle = FlatStyle.Flat
        btnStock.Font = New Font("Agency FB", 12F)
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
        btnDashboard.BackColor = Color.Khaki
        btnDashboard.FlatStyle = FlatStyle.Flat
        btnDashboard.Font = New Font("Agency FB", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDashboard.Location = New Point(24, 190)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(210, 63)
        btnDashboard.TabIndex = 2
        btnDashboard.Text = "Dashboard"
        btnDashboard.TextAlign = ContentAlignment.MiddleLeft
        btnDashboard.UseVisualStyleBackColor = False
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Agency FB", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(123, 53)
        Label7.Name = "Label7"
        Label7.Size = New Size(124, 52)
        Label7.TabIndex = 1
        Label7.Text = "Tangga Terbang" & vbCrLf & "Workshop" & vbCrLf
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(24, 45)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(84, 82)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 0
        PictureBox2.TabStop = False
        ' 
        ' Dashboard
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        AutoSize = True
        BackColor = Color.White
        ClientSize = New Size(1321, 789)
        Controls.Add(btnRefresh)
        Controls.Add(Panel4)
        Controls.Add(Panel3)
        Controls.Add(Panel2)
        Controls.Add(btnNewJobs)
        Controls.Add(dgvNewJobs)
        Controls.Add(lblDashboard)
        Controls.Add(Panel1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Margin = New Padding(4, 5, 4, 5)
        Name = "Dashboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = " Dashboard"
        Panel4.ResumeLayout(False)
        Panel3.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        CType(dgvNewJobs, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnRefresh As Button
    Friend WithEvents Panel4 As Panel
    Friend WithEvents lblDone As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents lblInProgress As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents lblMonthJob As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents btnNewJobs As Button
    Friend WithEvents dgvNewJobs As DataGridView
    Friend WithEvents colNoJobd As DataGridViewTextBoxColumn
    Friend WithEvents colCustomers As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
    Friend WithEvents lblDashboard As Label
    Friend WithEvents btnLogout As Button
    Friend WithEvents btnWorkTracker As Button
    Friend WithEvents btnFinanceReport As Button
    Friend WithEvents btnStock As Button
    Friend WithEvents btnJob As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents Label7 As Label
    Friend WithEvents PictureBox2 As PictureBox
End Class
