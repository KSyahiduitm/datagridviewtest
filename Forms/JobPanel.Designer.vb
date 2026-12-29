<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class JobPanel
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(JobPanel))
        btnNewJob = New Button()
        lblDashboard = New Label()
        btnWorkTracker = New Button()
        brnFinanceReport = New Button()
        btnStock = New Button()
        btnJob = New Button()
        btnDashboard = New Button()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        Panel1 = New Panel()
        btnLogout = New Button()
        dgvJobs = New DataGridView()
        colNoJobs = New DataGridViewTextBoxColumn()
        colCustomers = New DataGridViewTextBoxColumn()
        colWorkToDo = New DataGridViewTextBoxColumn()
        colStatus = New DataGridViewTextBoxColumn()
        txtSearch = New TextBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        CType(dgvJobs, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnNewJob
        ' 
        btnNewJob.BackColor = Color.Khaki
        btnNewJob.FlatStyle = FlatStyle.Flat
        btnNewJob.Font = New Font("Bahnschrift SemiBold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnNewJob.Location = New Point(953, 32)
        btnNewJob.Name = "btnNewJob"
        btnNewJob.Size = New Size(199, 54)
        btnNewJob.TabIndex = 10
        btnNewJob.Text = "+ New Jobs"
        btnNewJob.UseMnemonic = False
        btnNewJob.UseVisualStyleBackColor = False
        ' 
        ' lblDashboard
        ' 
        lblDashboard.AutoSize = True
        lblDashboard.Font = New Font("Bahnschrift Condensed", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDashboard.Location = New Point(314, 28)
        lblDashboard.Name = "lblDashboard"
        lblDashboard.Size = New Size(208, 58)
        lblDashboard.TabIndex = 9
        lblDashboard.Text = "List Of Jobs"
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
        ' brnFinanceReport
        ' 
        brnFinanceReport.BackColor = Color.Transparent
        brnFinanceReport.FlatStyle = FlatStyle.Flat
        brnFinanceReport.Font = New Font("Agency FB", 12F)
        brnFinanceReport.Location = New Point(24, 454)
        brnFinanceReport.Name = "brnFinanceReport"
        brnFinanceReport.Size = New Size(210, 64)
        brnFinanceReport.TabIndex = 5
        brnFinanceReport.Text = "Finance Report"
        brnFinanceReport.TextAlign = ContentAlignment.MiddleLeft
        brnFinanceReport.UseVisualStyleBackColor = False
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
        btnJob.BackColor = Color.Khaki
        btnJob.FlatStyle = FlatStyle.Flat
        btnJob.Font = New Font("Agency FB", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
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
        btnDashboard.BackColor = Color.Transparent
        btnDashboard.FlatStyle = FlatStyle.Flat
        btnDashboard.Font = New Font("Agency FB", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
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
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        Panel1.Controls.Add(btnLogout)
        Panel1.Controls.Add(btnWorkTracker)
        Panel1.Controls.Add(brnFinanceReport)
        Panel1.Controls.Add(btnStock)
        Panel1.Controls.Add(btnJob)
        Panel1.Controls.Add(btnDashboard)
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(PictureBox1)
        Panel1.Location = New Point(-2, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(283, 711)
        Panel1.TabIndex = 8
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Transparent
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Agency FB", 12F)
        btnLogout.Location = New Point(24, 641)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(84, 49)
        btnLogout.TabIndex = 13
        btnLogout.Text = "Logout"
        btnLogout.TextAlign = ContentAlignment.MiddleLeft
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' dgvJobs
        ' 
        dgvJobs.AllowUserToAddRows = False
        dgvJobs.AllowUserToDeleteRows = False
        dgvJobs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvJobs.BackgroundColor = Color.White
        dgvJobs.BorderStyle = BorderStyle.None
        dgvJobs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvJobs.Columns.AddRange(New DataGridViewColumn() {colNoJobs, colCustomers, colWorkToDo, colStatus})
        dgvJobs.Location = New Point(314, 235)
        dgvJobs.Name = "dgvJobs"
        dgvJobs.ReadOnly = True
        dgvJobs.RowHeadersVisible = False
        dgvJobs.RowHeadersWidth = 62
        dgvJobs.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvJobs.Size = New Size(838, 464)
        dgvJobs.TabIndex = 11
        ' 
        ' colNoJobs
        ' 
        colNoJobs.HeaderText = "No Jobs"
        colNoJobs.MinimumWidth = 10
        colNoJobs.Name = "colNoJobs"
        colNoJobs.ReadOnly = True
        ' 
        ' colCustomers
        ' 
        colCustomers.HeaderText = "Customers"
        colCustomers.MinimumWidth = 8
        colCustomers.Name = "colCustomers"
        colCustomers.ReadOnly = True
        ' 
        ' colWorkToDo
        ' 
        colWorkToDo.HeaderText = "Work To Do"
        colWorkToDo.MinimumWidth = 8
        colWorkToDo.Name = "colWorkToDo"
        colWorkToDo.ReadOnly = True
        ' 
        ' colStatus
        ' 
        colStatus.HeaderText = "Status"
        colStatus.MinimumWidth = 8
        colStatus.Name = "colStatus"
        colStatus.ReadOnly = True
        ' 
        ' txtSearch
        ' 
        txtSearch.Location = New Point(314, 161)
        txtSearch.Name = "txtSearch"
        txtSearch.PlaceholderText = "Find no. job / plat"
        txtSearch.Size = New Size(350, 31)
        txtSearch.TabIndex = 12
        ' 
        ' JobPanel
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1183, 711)
        Controls.Add(txtSearch)
        Controls.Add(dgvJobs)
        Controls.Add(btnNewJob)
        Controls.Add(lblDashboard)
        Controls.Add(Panel1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "JobPanel"
        StartPosition = FormStartPosition.CenterScreen
        Text = " Job List"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(dgvJobs, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents btnNewJob As Button
    Friend WithEvents lblDashboard As Label
    Friend WithEvents btnWorkTracker As Button
    Friend WithEvents brnFinanceReport As Button
    Friend WithEvents btnStock As Button
    Friend WithEvents btnJob As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents dgvJobs As DataGridView
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents colNoJobs As DataGridViewTextBoxColumn
    Friend WithEvents colCustomers As DataGridViewTextBoxColumn
    Friend WithEvents colWorkToDo As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
    Friend WithEvents btnLogout As Button
End Class
