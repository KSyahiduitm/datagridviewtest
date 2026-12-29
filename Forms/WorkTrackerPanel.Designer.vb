<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class WorkTrackerPanel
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(WorkTrackerPanel))
        btnLogout = New Button()
        btnNewStaff = New Button()
        lbl = New Label()
        btnWorkTracker = New Button()
        brnFinanceReport = New Button()
        btnStock = New Button()
        btnJob = New Button()
        btnDashboard = New Button()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        panelMain = New Panel()
        btnEditStaff = New Button()
        txtSearchStaff = New TextBox()
        dgvStaff = New DataGridView()
        colStaffID = New DataGridViewTextBoxColumn()
        colStaffName = New DataGridViewTextBoxColumn()
        colDepartment = New DataGridViewTextBoxColumn()
        colKPI = New DataGridViewTextBoxColumn()
        colStatus = New DataGridViewTextBoxColumn()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        panelMain.SuspendLayout()
        CType(dgvStaff, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Transparent
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Agency FB", 12.0F)
        btnLogout.Location = New Point(17, 386)
        btnLogout.Margin = New Padding(2)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(59, 29)
        btnLogout.TabIndex = 7
        btnLogout.Text = "Logout"
        btnLogout.TextAlign = ContentAlignment.MiddleLeft
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' btnNewStaff
        ' 
        btnNewStaff.BackColor = Color.Khaki
        btnNewStaff.FlatStyle = FlatStyle.Flat
        btnNewStaff.Font = New Font("Bahnschrift SemiBold", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnNewStaff.Location = New Point(667, 19)
        btnNewStaff.Margin = New Padding(2)
        btnNewStaff.Name = "btnNewStaff"
        btnNewStaff.Size = New Size(139, 32)
        btnNewStaff.TabIndex = 10
        btnNewStaff.Text = "+ New Staff"
        btnNewStaff.UseVisualStyleBackColor = False
        ' 
        ' lbl
        ' 
        lbl.AutoSize = True
        lbl.Font = New Font("Bahnschrift Condensed", 24.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbl.Location = New Point(220, 17)
        lbl.Margin = New Padding(2, 0, 2, 0)
        lbl.Name = "lbl"
        lbl.Size = New Size(213, 39)
        lbl.TabIndex = 9
        lbl.Text = "Staff Work Tracker"
        ' 
        ' btnWorkTracker
        ' 
        btnWorkTracker.BackColor = Color.Khaki
        btnWorkTracker.FlatStyle = FlatStyle.Flat
        btnWorkTracker.Font = New Font("Agency FB", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnWorkTracker.Location = New Point(17, 331)
        btnWorkTracker.Margin = New Padding(2)
        btnWorkTracker.Name = "btnWorkTracker"
        btnWorkTracker.Size = New Size(147, 38)
        btnWorkTracker.TabIndex = 6
        btnWorkTracker.Text = "Work Tracker"
        btnWorkTracker.TextAlign = ContentAlignment.MiddleLeft
        btnWorkTracker.UseVisualStyleBackColor = False
        ' 
        ' brnFinanceReport
        ' 
        brnFinanceReport.BackColor = Color.Transparent
        brnFinanceReport.FlatStyle = FlatStyle.Flat
        brnFinanceReport.Font = New Font("Agency FB", 12.0F)
        brnFinanceReport.Location = New Point(17, 272)
        brnFinanceReport.Margin = New Padding(2)
        brnFinanceReport.Name = "brnFinanceReport"
        brnFinanceReport.Size = New Size(147, 38)
        brnFinanceReport.TabIndex = 5
        brnFinanceReport.Text = "Finance Report"
        brnFinanceReport.TextAlign = ContentAlignment.MiddleLeft
        brnFinanceReport.UseVisualStyleBackColor = False
        ' 
        ' btnStock
        ' 
        btnStock.BackColor = Color.Transparent
        btnStock.FlatStyle = FlatStyle.Flat
        btnStock.Font = New Font("Agency FB", 12.0F)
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
        btnJob.BackColor = Color.Transparent
        btnJob.FlatStyle = FlatStyle.Flat
        btnJob.Font = New Font("Agency FB", 12.0F)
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
        btnDashboard.Font = New Font("Agency FB", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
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
        Label1.Font = New Font("Agency FB", 11.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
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
        ' panelMain
        ' 
        panelMain.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        panelMain.Controls.Add(btnLogout)
        panelMain.Controls.Add(btnWorkTracker)
        panelMain.Controls.Add(brnFinanceReport)
        panelMain.Controls.Add(btnStock)
        panelMain.Controls.Add(btnJob)
        panelMain.Controls.Add(btnDashboard)
        panelMain.Controls.Add(Label1)
        panelMain.Controls.Add(PictureBox1)
        panelMain.Location = New Point(-4, 0)
        panelMain.Margin = New Padding(2)
        panelMain.Name = "panelMain"
        panelMain.Size = New Size(186, 427)
        panelMain.TabIndex = 8
        ' 
        ' btnEditStaff
        ' 
        btnEditStaff.BackColor = Color.Khaki
        btnEditStaff.FlatStyle = FlatStyle.Flat
        btnEditStaff.Font = New Font("Bahnschrift SemiBold", 9.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnEditStaff.Location = New Point(508, 19)
        btnEditStaff.Margin = New Padding(2)
        btnEditStaff.Name = "btnEditStaff"
        btnEditStaff.Size = New Size(139, 32)
        btnEditStaff.TabIndex = 11
        btnEditStaff.Text = "Edit Staff"
        btnEditStaff.UseVisualStyleBackColor = False
        ' 
        ' txtSearchStaff
        ' 
        txtSearchStaff.Location = New Point(220, 88)
        txtSearchStaff.Margin = New Padding(2)
        txtSearchStaff.Name = "txtSearchStaff"
        txtSearchStaff.PlaceholderText = "Find Name / Staff ID"
        txtSearchStaff.Size = New Size(246, 23)
        txtSearchStaff.TabIndex = 13
        ' 
        ' dgvStaff
        ' 
        dgvStaff.AllowUserToAddRows = False
        dgvStaff.AllowUserToDeleteRows = False
        dgvStaff.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvStaff.BackgroundColor = Color.White
        dgvStaff.BorderStyle = BorderStyle.None
        dgvStaff.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvStaff.Columns.AddRange(New DataGridViewColumn() {colStaffID, colStaffName, colDepartment, colKPI, colStatus})
        dgvStaff.Location = New Point(220, 114)
        dgvStaff.Margin = New Padding(2)
        dgvStaff.Name = "dgvStaff"
        dgvStaff.ReadOnly = True
        dgvStaff.RowHeadersVisible = False
        dgvStaff.RowHeadersWidth = 62
        dgvStaff.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvStaff.Size = New Size(587, 283)
        dgvStaff.TabIndex = 46
        ' 
        ' colStaffID
        ' 
        colStaffID.HeaderText = "Staff ID"
        colStaffID.MinimumWidth = 8
        colStaffID.Name = "colStaffID"
        colStaffID.ReadOnly = True
        ' 
        ' colStaffName
        ' 
        colStaffName.HeaderText = "Staff Name"
        colStaffName.MinimumWidth = 8
        colStaffName.Name = "colStaffName"
        colStaffName.ReadOnly = True
        ' 
        ' colDepartment
        ' 
        colDepartment.HeaderText = "Department"
        colDepartment.MinimumWidth = 8
        colDepartment.Name = "colDepartment"
        colDepartment.ReadOnly = True
        ' 
        ' colKPI
        ' 
        colKPI.HeaderText = "KPI"
        colKPI.MinimumWidth = 8
        colKPI.Name = "colKPI"
        colKPI.ReadOnly = True
        ' 
        ' colStatus
        ' 
        colStatus.HeaderText = "Status"
        colStatus.MinimumWidth = 8
        colStatus.Name = "colStatus"
        colStatus.ReadOnly = True
        ' 
        ' WorkTrackerPanel
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(828, 427)
        Controls.Add(dgvStaff)
        Controls.Add(txtSearchStaff)
        Controls.Add(btnEditStaff)
        Controls.Add(btnNewStaff)
        Controls.Add(lbl)
        Controls.Add(panelMain)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "WorkTrackerPanel"
        StartPosition = FormStartPosition.CenterScreen
        Text = " Work Tracker"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        panelMain.ResumeLayout(False)
        panelMain.PerformLayout()
        CType(dgvStaff, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnLogout As Button
    Friend WithEvents colCustomers As DataGridViewTextBoxColumn
    Friend WithEvents colNoJobd As DataGridViewTextBoxColumn
    Friend WithEvents dgvNewJobs As DataGridView
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
    Friend WithEvents Label5 As Label
    Friend WithEvents lblDone As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel4 As Panel
    Friend WithEvents lblInProgress As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents lblTodayJobs As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents btnNewStaff As Button
    Friend WithEvents lbl As Label
    Friend WithEvents btnWorkTracker As Button
    Friend WithEvents brnFinanceReport As Button
    Friend WithEvents btnStock As Button
    Friend WithEvents btnJob As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents panelMain As Panel
    Friend WithEvents btnEditStaff As Button
    Friend WithEvents txtSearchStaff As TextBox
    Friend WithEvents dgvStaff As DataGridView
    Friend WithEvents colStaffID As DataGridViewTextBoxColumn
    Friend WithEvents colStaffName As DataGridViewTextBoxColumn
    Friend WithEvents colDepartment As DataGridViewTextBoxColumn
    Friend WithEvents colKPI As DataGridViewTextBoxColumn
End Class
