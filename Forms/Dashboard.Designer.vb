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
        panelMain = New Panel()
        btnLogout = New Button()
        btnWorkTracker = New Button()
        btnFinanceReport = New Button()
        btnStock = New Button()
        btnJob = New Button()
        btnDashboard = New Button()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        lblDashboard = New Label()
        btnNewJob = New Button()
        Panel2 = New Panel()
        lblTodayJobs = New Label()
        Label2 = New Label()
        Panel3 = New Panel()
        lblInProgress = New Label()
        Label3 = New Label()
        Panel4 = New Panel()
        lblDone = New Label()
        Label4 = New Label()
        Label5 = New Label()
        dgvNewJobs = New DataGridView()
        colNoJobd = New DataGridViewTextBoxColumn()
        colCustomers = New DataGridViewTextBoxColumn()
        colStatus = New DataGridViewTextBoxColumn()
        panelMain.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        Panel3.SuspendLayout()
        Panel4.SuspendLayout()
        CType(dgvNewJobs, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' panelMain
        ' 
        panelMain.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        panelMain.Controls.Add(btnLogout)
        panelMain.Controls.Add(btnWorkTracker)
        panelMain.Controls.Add(btnFinanceReport)
        panelMain.Controls.Add(btnStock)
        panelMain.Controls.Add(btnJob)
        panelMain.Controls.Add(btnDashboard)
        panelMain.Controls.Add(Label1)
        panelMain.Controls.Add(PictureBox1)
        panelMain.Location = New Point(0, 0)
        panelMain.Name = "panelMain"
        panelMain.Size = New Size(267, 711)
        panelMain.TabIndex = 0
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Transparent
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Agency FB", 12F)
        btnLogout.Location = New Point(24, 644)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(84, 49)
        btnLogout.TabIndex = 7
        btnLogout.Text = "Logout"
        btnLogout.TextAlign = ContentAlignment.MiddleLeft
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' btnWorkTracker
        ' 
        btnWorkTracker.BackColor = Color.Transparent
        btnWorkTracker.FlatStyle = FlatStyle.Flat
        btnWorkTracker.Font = New Font("Agency FB", 12F)
        btnWorkTracker.Location = New Point(24, 551)
        btnWorkTracker.Name = "btnWorkTracker"
        btnWorkTracker.Size = New Size(210, 64)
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
        btnFinanceReport.Location = New Point(24, 454)
        btnFinanceReport.Name = "btnFinanceReport"
        btnFinanceReport.Size = New Size(210, 64)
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
        btnStock.Size = New Size(210, 64)
        btnStock.TabIndex = 4
        btnStock.Text = "Stock"
        btnStock.TextAlign = ContentAlignment.MiddleLeft
        btnStock.UseVisualStyleBackColor = False
        ' 
        ' btnJob
        ' 
        btnJob.BackColor = Color.Transparent
        btnJob.FlatStyle = FlatStyle.Flat
        btnJob.Font = New Font("Agency FB", 12F)
        btnJob.Location = New Point(24, 271)
        btnJob.Name = "btnJob"
        btnJob.Size = New Size(210, 64)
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
        btnDashboard.Size = New Size(210, 64)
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
        ' lblDashboard
        ' 
        lblDashboard.AutoSize = True
        lblDashboard.Font = New Font("Bahnschrift Condensed", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDashboard.Location = New Point(300, 28)
        lblDashboard.Name = "lblDashboard"
        lblDashboard.Size = New Size(194, 58)
        lblDashboard.TabIndex = 2
        lblDashboard.Text = "Dashboard"
        ' 
        ' btnNewJob
        ' 
        btnNewJob.BackColor = Color.Khaki
        btnNewJob.FlatStyle = FlatStyle.Flat
        btnNewJob.Font = New Font("Bahnschrift SemiBold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnNewJob.Location = New Point(939, 32)
        btnNewJob.Name = "btnNewJob"
        btnNewJob.Size = New Size(199, 54)
        btnNewJob.TabIndex = 3
        btnNewJob.Text = "+ New Jobs"
        btnNewJob.UseVisualStyleBackColor = False
        ' 
        ' Panel2
        ' 
        Panel2.BorderStyle = BorderStyle.FixedSingle
        Panel2.Controls.Add(lblTodayJobs)
        Panel2.Controls.Add(Label2)
        Panel2.Location = New Point(323, 134)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(251, 138)
        Panel2.TabIndex = 4
        ' 
        ' lblTodayJobs
        ' 
        lblTodayJobs.Font = New Font("Bahnschrift Condensed", 28F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblTodayJobs.ImageAlign = ContentAlignment.MiddleLeft
        lblTodayJobs.Location = New Point(14, 42)
        lblTodayJobs.Name = "lblTodayJobs"
        lblTodayJobs.Size = New Size(66, 79)
        lblTodayJobs.TabIndex = 1
        lblTodayJobs.Text = "-"
        ' 
        ' Label2
        ' 
        Label2.Font = New Font("SimSun", 9F)
        Label2.Location = New Point(14, 13)
        Label2.Name = "Label2"
        Label2.Size = New Size(108, 27)
        Label2.TabIndex = 0
        Label2.Text = "Today Jobs"
        ' 
        ' Panel3
        ' 
        Panel3.BorderStyle = BorderStyle.FixedSingle
        Panel3.Controls.Add(lblInProgress)
        Panel3.Controls.Add(Label3)
        Panel3.Location = New Point(615, 134)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(251, 138)
        Panel3.TabIndex = 5
        ' 
        ' lblInProgress
        ' 
        lblInProgress.Font = New Font("Bahnschrift Condensed", 28F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblInProgress.ImageAlign = ContentAlignment.MiddleLeft
        lblInProgress.Location = New Point(22, 40)
        lblInProgress.Name = "lblInProgress"
        lblInProgress.Size = New Size(66, 79)
        lblInProgress.TabIndex = 2
        lblInProgress.Text = "-"
        lblInProgress.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label3
        ' 
        Label3.Font = New Font("SimSun", 9F)
        Label3.Location = New Point(22, 13)
        Label3.Name = "Label3"
        Label3.Size = New Size(108, 27)
        Label3.TabIndex = 1
        Label3.Text = "In Progress"
        ' 
        ' Panel4
        ' 
        Panel4.BorderStyle = BorderStyle.FixedSingle
        Panel4.Controls.Add(lblDone)
        Panel4.Controls.Add(Label4)
        Panel4.Location = New Point(904, 134)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(251, 138)
        Panel4.TabIndex = 5
        ' 
        ' lblDone
        ' 
        lblDone.Font = New Font("Bahnschrift Condensed", 28F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblDone.ImageAlign = ContentAlignment.MiddleLeft
        lblDone.Location = New Point(18, 40)
        lblDone.Name = "lblDone"
        lblDone.Size = New Size(66, 79)
        lblDone.TabIndex = 3
        lblDone.Text = "-"
        lblDone.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label4
        ' 
        Label4.Font = New Font("SimSun", 9F)
        Label4.Location = New Point(18, 13)
        Label4.Name = "Label4"
        Label4.Size = New Size(108, 27)
        Label4.TabIndex = 2
        Label4.Text = "Done"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Bahnschrift Condensed", 16F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(300, 323)
        Label5.Name = "Label5"
        Label5.Size = New Size(115, 39)
        Label5.TabIndex = 6
        Label5.Text = "New Jobs"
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
        dgvNewJobs.Location = New Point(323, 383)
        dgvNewJobs.Name = "dgvNewJobs"
        dgvNewJobs.ReadOnly = True
        dgvNewJobs.RowHeadersVisible = False
        dgvNewJobs.RowHeadersWidth = 62
        dgvNewJobs.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvNewJobs.Size = New Size(832, 285)
        dgvNewJobs.TabIndex = 7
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
        ' Dashboard
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        AutoSize = True
        BackColor = Color.White
        ClientSize = New Size(1183, 711)
        Controls.Add(dgvNewJobs)
        Controls.Add(Label5)
        Controls.Add(Panel4)
        Controls.Add(Panel3)
        Controls.Add(Panel2)
        Controls.Add(btnNewJob)
        Controls.Add(lblDashboard)
        Controls.Add(panelMain)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Dashboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = " Dashboard"
        panelMain.ResumeLayout(False)
        panelMain.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        Panel3.ResumeLayout(False)
        Panel4.ResumeLayout(False)
        CType(dgvNewJobs, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents panelMain As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblDashboard As Label
    Friend WithEvents btnWorkTracker As Button
    Friend WithEvents btnFinanceReport As Button
    Friend WithEvents btnStock As Button
    Friend WithEvents btnJob As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnNewJob As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents lblTodayJobs As Label
    Friend WithEvents lblInProgress As Label
    Friend WithEvents lblDone As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents dgvNewJobs As DataGridView
    Friend WithEvents colNoJobd As DataGridViewTextBoxColumn
    Friend WithEvents colCustomers As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
    Friend WithEvents btnLogout As Button
End Class
