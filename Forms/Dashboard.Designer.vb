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
        panelMain = New Panel()
        btnLogout = New Button()
        btnWorkTracker = New Button()
        btnFinanceReport = New Button()
        btnStock = New Button()
        btnJob = New Button()
        btnDashboard = New Button()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        btnNewJob = New Button()
        lbl = New Label()
        Panel3 = New Panel()
        lblIProgress = New Label()
        Label3 = New Label()
        Panel1 = New Panel()
        lblDone = New Label()
        Label4 = New Label()
        Panel2 = New Panel()
        lblMonthJob = New Label()
        Label6 = New Label()
        Label7 = New Label()
        dgvNewJobs = New DataGridView()
        colNoJobd = New DataGridViewTextBoxColumn()
        colCustomers = New DataGridViewTextBoxColumn()
        colStatus = New DataGridViewTextBoxColumn()
        panelMain.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel3.SuspendLayout()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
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
        panelMain.Location = New Point(-3, 1)
        panelMain.Name = "panelMain"
        panelMain.Size = New Size(281, 869)
        panelMain.TabIndex = 9
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Transparent
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Agency FB", 12F)
        btnLogout.Location = New Point(24, 804)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(84, 48)
        btnLogout.TabIndex = 7
        btnLogout.Text = "Logout"
        btnLogout.TextAlign = ContentAlignment.MiddleLeft
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' btnWorkTracker
        ' 
        btnWorkTracker.BackColor = Color.Transparent
        btnWorkTracker.FlatStyle = FlatStyle.Flat
        btnWorkTracker.Font = New Font("Agency FB", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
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
        btnJob.Font = New Font("Agency FB", 12F)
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
        btnDashboard.ForeColor = SystemColors.ControlText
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
        ' btnNewJob
        ' 
        btnNewJob.BackColor = Color.Khaki
        btnNewJob.FlatStyle = FlatStyle.Flat
        btnNewJob.Font = New Font("Bahnschrift SemiBold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnNewJob.Location = New Point(1036, 54)
        btnNewJob.Name = "btnNewJob"
        btnNewJob.Size = New Size(154, 58)
        btnNewJob.TabIndex = 20
        btnNewJob.Text = "+ New Jobs"
        btnNewJob.UseVisualStyleBackColor = False
        ' 
        ' lbl
        ' 
        lbl.AutoSize = True
        lbl.Font = New Font("Bahnschrift Condensed", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbl.Location = New Point(329, 54)
        lbl.Name = "lbl"
        lbl.Size = New Size(194, 58)
        lbl.TabIndex = 21
        lbl.Text = "Dashboard"
        ' 
        ' Panel3
        ' 
        Panel3.BorderStyle = BorderStyle.FixedSingle
        Panel3.Controls.Add(lblIProgress)
        Panel3.Controls.Add(Label3)
        Panel3.Location = New Point(637, 168)
        Panel3.Margin = New Padding(4, 5, 4, 5)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(254, 145)
        Panel3.TabIndex = 22
        ' 
        ' lblIProgress
        ' 
        lblIProgress.Font = New Font("Bahnschrift Condensed", 28F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblIProgress.ImageAlign = ContentAlignment.MiddleLeft
        lblIProgress.Location = New Point(21, 56)
        lblIProgress.Margin = New Padding(4, 0, 4, 0)
        lblIProgress.Name = "lblIProgress"
        lblIProgress.Size = New Size(94, 87)
        lblIProgress.TabIndex = 2
        lblIProgress.Text = "-"
        lblIProgress.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label3
        ' 
        Label3.Font = New Font("SimSun", 9F)
        Label3.Location = New Point(21, 13)
        Label3.Name = "Label3"
        Label3.Size = New Size(156, 45)
        Label3.TabIndex = 1
        Label3.Text = "In Progress"
        ' 
        ' Panel1
        ' 
        Panel1.BorderStyle = BorderStyle.FixedSingle
        Panel1.Controls.Add(lblDone)
        Panel1.Controls.Add(Label4)
        Panel1.Location = New Point(923, 168)
        Panel1.Margin = New Padding(4, 5, 4, 5)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(254, 145)
        Panel1.TabIndex = 23
        ' 
        ' lblDone
        ' 
        lblDone.Font = New Font("Bahnschrift Condensed", 28F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblDone.ImageAlign = ContentAlignment.MiddleLeft
        lblDone.Location = New Point(21, 56)
        lblDone.Margin = New Padding(4, 0, 4, 0)
        lblDone.Name = "lblDone"
        lblDone.Size = New Size(94, 88)
        lblDone.TabIndex = 2
        lblDone.Text = "-"
        lblDone.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label4
        ' 
        Label4.Font = New Font("SimSun", 9F)
        Label4.Location = New Point(21, 13)
        Label4.Name = "Label4"
        Label4.Size = New Size(156, 45)
        Label4.TabIndex = 1
        Label4.Text = "Done"
        ' 
        ' Panel2
        ' 
        Panel2.BorderStyle = BorderStyle.FixedSingle
        Panel2.Controls.Add(lblMonthJob)
        Panel2.Controls.Add(Label6)
        Panel2.Location = New Point(346, 168)
        Panel2.Margin = New Padding(4, 5, 4, 5)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(254, 145)
        Panel2.TabIndex = 23
        ' 
        ' lblMonthJob
        ' 
        lblMonthJob.Font = New Font("Bahnschrift Condensed", 28F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblMonthJob.ImageAlign = ContentAlignment.MiddleLeft
        lblMonthJob.Location = New Point(21, 56)
        lblMonthJob.Margin = New Padding(4, 0, 4, 0)
        lblMonthJob.Name = "lblMonthJob"
        lblMonthJob.Size = New Size(94, 88)
        lblMonthJob.TabIndex = 2
        lblMonthJob.Text = "-"
        lblMonthJob.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label6
        ' 
        Label6.Font = New Font("SimSun", 9F)
        Label6.Location = New Point(21, 13)
        Label6.Name = "Label6"
        Label6.Size = New Size(156, 45)
        Label6.TabIndex = 1
        Label6.Text = "This Jobs"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Bahnschrift Condensed", 16F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(346, 371)
        Label7.Name = "Label7"
        Label7.Size = New Size(115, 39)
        Label7.TabIndex = 24
        Label7.Text = "New Jobs"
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
        dgvNewJobs.Location = New Point(346, 434)
        dgvNewJobs.Margin = New Padding(4, 5, 4, 5)
        dgvNewJobs.Name = "dgvNewJobs"
        dgvNewJobs.ReadOnly = True
        dgvNewJobs.RowHeadersVisible = False
        dgvNewJobs.RowHeadersWidth = 62
        dgvNewJobs.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvNewJobs.Size = New Size(844, 416)
        dgvNewJobs.TabIndex = 25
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
        ClientSize = New Size(1233, 864)
        Controls.Add(dgvNewJobs)
        Controls.Add(Label7)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Controls.Add(Panel3)
        Controls.Add(lbl)
        Controls.Add(btnNewJob)
        Controls.Add(panelMain)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Margin = New Padding(4, 5, 4, 5)
        Name = "Dashboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = " Dashboard"
        panelMain.ResumeLayout(False)
        panelMain.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel3.ResumeLayout(False)
        Panel1.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        CType(dgvNewJobs, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Panel1 As Panel
    Friend WithEvents panelMain As Panel
    Friend WithEvents btnLogout As Button
    Friend WithEvents btnWorkTracker As Button
    Friend WithEvents btnFinanceReport As Button
    Friend WithEvents btnStock As Button
    Friend WithEvents btnJob As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnNewJob As Button
    Friend WithEvents lbl As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents lblIProgress As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents lblDone As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents lblMonthJob As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents dgvNewJobs As DataGridView
    Friend WithEvents colNoJobd As DataGridViewTextBoxColumn
    Friend WithEvents colCustomers As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn

End Class
