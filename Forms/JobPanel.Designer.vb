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
        btnFinanceReport = New Button()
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
        btnEditJob = New Button()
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
        btnNewJob.Location = New Point(667, 19)
        btnNewJob.Margin = New Padding(2)
        btnNewJob.Name = "btnNewJob"
        btnNewJob.Size = New Size(139, 32)
        btnNewJob.TabIndex = 10
        btnNewJob.Text = "+ New Jobs"
        btnNewJob.UseMnemonic = False
        btnNewJob.UseVisualStyleBackColor = False
        ' 
        ' lblDashboard
        ' 
        lblDashboard.AutoSize = True
        lblDashboard.Font = New Font("Bahnschrift Condensed", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDashboard.Location = New Point(220, 17)
        lblDashboard.Margin = New Padding(2, 0, 2, 0)
        lblDashboard.Name = "lblDashboard"
        lblDashboard.Size = New Size(137, 39)
        lblDashboard.TabIndex = 9
        lblDashboard.Text = "List Of Jobs"
        ' 
        ' btnWorkTracker
        ' 
        btnWorkTracker.BackColor = Color.Transparent
        btnWorkTracker.FlatStyle = FlatStyle.Flat
        btnWorkTracker.Font = New Font("Agency FB", 12F)
        btnWorkTracker.Location = New Point(17, 331)
        btnWorkTracker.Margin = New Padding(2)
        btnWorkTracker.Name = "btnWorkTracker"
        btnWorkTracker.Size = New Size(147, 38)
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
        btnFinanceReport.Location = New Point(17, 272)
        btnFinanceReport.Margin = New Padding(2)
        btnFinanceReport.Name = "btnFinanceReport"
        btnFinanceReport.Size = New Size(147, 38)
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
        btnStock.Location = New Point(17, 217)
        btnStock.Margin = New Padding(2)
        btnStock.Name = "btnStock"
        btnStock.Size = New Size(147, 38)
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
        btnJob.Location = New Point(17, 163)
        btnJob.Margin = New Padding(2)
        btnJob.Name = "btnJob"
        btnJob.Size = New Size(147, 38)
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
        btnDashboard.Location = New Point(17, 114)
        btnDashboard.Margin = New Padding(2)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(147, 38)
        btnDashboard.TabIndex = 2
        btnDashboard.Text = "Dashboard"
        btnDashboard.TextAlign = ContentAlignment.MiddleLeft
        btnDashboard.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Agency FB", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(86, 32)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(90, 36)
        Label1.TabIndex = 1
        Label1.Text = "Tangga Terbang" & vbCrLf & "Workshop" & vbCrLf
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.Yellow
        PictureBox1.Location = New Point(17, 27)
        PictureBox1.Margin = New Padding(2)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(59, 49)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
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
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(PictureBox1)
        Panel1.Location = New Point(-1, 0)
        Panel1.Margin = New Padding(2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(198, 427)
        Panel1.TabIndex = 8
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Transparent
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Agency FB", 12F)
        btnLogout.Location = New Point(17, 385)
        btnLogout.Margin = New Padding(2)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(59, 29)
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
        dgvJobs.Location = New Point(220, 141)
        dgvJobs.Margin = New Padding(2)
        dgvJobs.Name = "dgvJobs"
        dgvJobs.ReadOnly = True
        dgvJobs.RowHeadersVisible = False
        dgvJobs.RowHeadersWidth = 62
        dgvJobs.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvJobs.Size = New Size(587, 278)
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
        txtSearch.Location = New Point(220, 97)
        txtSearch.Margin = New Padding(2)
        txtSearch.Name = "txtSearch"
        txtSearch.PlaceholderText = "Find no. job / plat"
        txtSearch.Size = New Size(246, 23)
        txtSearch.TabIndex = 12
        ' 
        ' btnEditJob
        ' 
        btnEditJob.BackColor = Color.Khaki
        btnEditJob.FlatStyle = FlatStyle.Flat
        btnEditJob.Font = New Font("Bahnschrift SemiBold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnEditJob.Location = New Point(524, 19)
        btnEditJob.Margin = New Padding(2)
        btnEditJob.Name = "btnEditJob"
        btnEditJob.Size = New Size(139, 32)
        btnEditJob.TabIndex = 13
        btnEditJob.Text = "Edit Jobs"
        btnEditJob.UseMnemonic = False
        btnEditJob.UseVisualStyleBackColor = False
        ' 
        ' JobPanel
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(828, 427)
        Controls.Add(btnEditJob)
        Controls.Add(txtSearch)
        Controls.Add(dgvJobs)
        Controls.Add(btnNewJob)
        Controls.Add(lblDashboard)
        Controls.Add(Panel1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Margin = New Padding(2)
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
    Friend WithEvents btnFinanceReport As Button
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
    Friend WithEvents btnEditJob As Button
End Class
