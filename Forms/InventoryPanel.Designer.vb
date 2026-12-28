<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class InventoryPanel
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
        Panel1 = New Panel()
        btnLogout = New Button()
        btnWorkTracker = New Button()
        brnFinanceReport = New Button()
        btnStock = New Button()
        btnJob = New Button()
        btnDashboard = New Button()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        lblNewJobs = New Label()
        btnNewItems = New Button()
        dgvStock = New DataGridView()
        colItems = New DataGridViewTextBoxColumn()
        colCost = New DataGridViewTextBoxColumn()
        colBalance = New DataGridViewTextBoxColumn()
        colMinimum = New DataGridViewTextBoxColumn()
        colStatus = New DataGridViewTextBoxColumn()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvStock, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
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
        Panel1.Location = New Point(1, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(290, 711)
        Panel1.TabIndex = 30
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Transparent
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Agency FB", 12F)
        btnLogout.Location = New Point(24, 635)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(84, 49)
        btnLogout.TabIndex = 34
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
        btnStock.BackColor = Color.Khaki
        btnStock.FlatStyle = FlatStyle.Flat
        btnStock.Font = New Font("Agency FB", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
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
        btnJob.Font = New Font("Agency FB", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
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
        ' lblNewJobs
        ' 
        lblNewJobs.AutoSize = True
        lblNewJobs.Font = New Font("Bahnschrift Condensed", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblNewJobs.Location = New Point(346, 28)
        lblNewJobs.Name = "lblNewJobs"
        lblNewJobs.Size = New Size(279, 58)
        lblNewJobs.TabIndex = 31
        lblNewJobs.Text = "Inventory/Stock"
        ' 
        ' btnNewItems
        ' 
        btnNewItems.BackColor = Color.Khaki
        btnNewItems.FlatStyle = FlatStyle.Flat
        btnNewItems.Font = New Font("Bahnschrift SemiBold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnNewItems.Location = New Point(934, 32)
        btnNewItems.Name = "btnNewItems"
        btnNewItems.Size = New Size(199, 54)
        btnNewItems.TabIndex = 32
        btnNewItems.Text = "+ New Items"
        btnNewItems.UseMnemonic = False
        btnNewItems.UseVisualStyleBackColor = False
        ' 
        ' dgvStock
        ' 
        dgvStock.AllowUserToAddRows = False
        dgvStock.AllowUserToDeleteRows = False
        dgvStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvStock.BackgroundColor = Color.White
        dgvStock.BorderStyle = BorderStyle.None
        dgvStock.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvStock.Columns.AddRange(New DataGridViewColumn() {colItems, colCost, colBalance, colMinimum, colStatus})
        dgvStock.Location = New Point(359, 113)
        dgvStock.Name = "dgvStock"
        dgvStock.ReadOnly = True
        dgvStock.RowHeadersVisible = False
        dgvStock.RowHeadersWidth = 62
        dgvStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvStock.Size = New Size(774, 541)
        dgvStock.TabIndex = 33
        ' 
        ' colItems
        ' 
        colItems.HeaderText = "Items"
        colItems.MinimumWidth = 10
        colItems.Name = "colItems"
        colItems.ReadOnly = True
        ' 
        ' colCost
        ' 
        colCost.HeaderText = "Cost/unit"
        colCost.MinimumWidth = 8
        colCost.Name = "colCost"
        colCost.ReadOnly = True
        ' 
        ' colBalance
        ' 
        colBalance.HeaderText = "Balance"
        colBalance.MinimumWidth = 8
        colBalance.Name = "colBalance"
        colBalance.ReadOnly = True
        ' 
        ' colMinimum
        ' 
        colMinimum.HeaderText = "Minimun"
        colMinimum.MinimumWidth = 8
        colMinimum.Name = "colMinimum"
        colMinimum.ReadOnly = True
        ' 
        ' colStatus
        ' 
        colStatus.HeaderText = "Status"
        colStatus.MinimumWidth = 8
        colStatus.Name = "colStatus"
        colStatus.ReadOnly = True
        ' 
        ' InventoryPanel
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1183, 711)
        Controls.Add(dgvStock)
        Controls.Add(btnNewItems)
        Controls.Add(Panel1)
        Controls.Add(lblNewJobs)
        Name = "InventoryPanel"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Inventory/Stock"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvStock, ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents lblNewJobs As Label
    Friend WithEvents btnNewItems As Button
    Friend WithEvents dgvJobs As DataGridView
    Friend WithEvents dgvStock As DataGridView
    Friend WithEvents colItems As DataGridViewTextBoxColumn
    Friend WithEvents colCost As DataGridViewTextBoxColumn
    Friend WithEvents colBalance As DataGridViewTextBoxColumn
    Friend WithEvents colMinimum As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
    Friend WithEvents btnLogout As Button
End Class
