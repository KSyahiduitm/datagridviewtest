<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class NewItemsPanel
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
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(NewItemsPanel))
        Panel1 = New Panel()
        btnLogout = New Button()
        btnWorkTracker = New Button()
        btnFinanceReport = New Button()
        btnStock = New Button()
        btnJob = New Button()
        btnDashboard = New Button()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        lblNewItems = New Label()
        GroupBox1 = New GroupBox()
        txtPartID = New TextBox()
        txtPartName = New TextBox()
        txtDescription = New TextBox()
        btnSaveJobs = New Button()
        btnCancel = New Button()
        ContextMenuStrip1 = New ContextMenuStrip(components)
        nudQuantity = New NumericUpDown()
        Label2 = New Label()
        txtCostUnit = New TextBox()
        txtPriceUnit = New TextBox()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        CType(nudQuantity, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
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
        Panel1.Location = New Point(-1, -3)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(312, 1048)
        Panel1.TabIndex = 34
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Transparent
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Agency FB", 12F)
        btnLogout.Location = New Point(24, 674)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(84, 48)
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
        btnStock.BackColor = Color.Khaki
        btnStock.FlatStyle = FlatStyle.Flat
        btnStock.Font = New Font("Agency FB", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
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
        ' lblNewItems
        ' 
        lblNewItems.AutoSize = True
        lblNewItems.Font = New Font("Bahnschrift Condensed", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblNewItems.Location = New Point(366, 25)
        lblNewItems.Name = "lblNewItems"
        lblNewItems.Size = New Size(189, 58)
        lblNewItems.TabIndex = 35
        lblNewItems.Text = "New Items"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(txtPriceUnit)
        GroupBox1.Controls.Add(txtCostUnit)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(nudQuantity)
        GroupBox1.Controls.Add(txtPartID)
        GroupBox1.Controls.Add(txtPartName)
        GroupBox1.Controls.Add(txtDescription)
        GroupBox1.Font = New Font("Bahnschrift SemiCondensed", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(366, 86)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(833, 562)
        GroupBox1.TabIndex = 36
        GroupBox1.TabStop = False
        GroupBox1.Text = "New Items Form"
        ' 
        ' txtPartID
        ' 
        txtPartID.Location = New Point(24, 47)
        txtPartID.Multiline = True
        txtPartID.Name = "txtPartID"
        txtPartID.PlaceholderText = "Part ID"
        txtPartID.Size = New Size(778, 32)
        txtPartID.TabIndex = 16
        ' 
        ' txtPartName
        ' 
        txtPartName.Font = New Font("Bahnschrift SemiCondensed", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtPartName.Location = New Point(24, 94)
        txtPartName.Multiline = True
        txtPartName.Name = "txtPartName"
        txtPartName.PlaceholderText = "Part Name"
        txtPartName.Size = New Size(778, 32)
        txtPartName.TabIndex = 18
        ' 
        ' txtDescription
        ' 
        txtDescription.Location = New Point(24, 145)
        txtDescription.Multiline = True
        txtDescription.Name = "txtDescription"
        txtDescription.PlaceholderText = "Description"
        txtDescription.Size = New Size(778, 32)
        txtDescription.TabIndex = 20
        ' 
        ' btnSaveJobs
        ' 
        btnSaveJobs.BackColor = Color.Khaki
        btnSaveJobs.Font = New Font("Bahnschrift SemiBold Condensed", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSaveJobs.Location = New Point(861, 671)
        btnSaveJobs.Name = "btnSaveJobs"
        btnSaveJobs.Size = New Size(166, 48)
        btnSaveJobs.TabIndex = 29
        btnSaveJobs.Text = "Save Jobs"
        btnSaveJobs.UseVisualStyleBackColor = False
        ' 
        ' btnCancel
        ' 
        btnCancel.BackColor = Color.Khaki
        btnCancel.Font = New Font("Bahnschrift SemiBold Condensed", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnCancel.Location = New Point(1033, 671)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(166, 48)
        btnCancel.TabIndex = 37
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' ContextMenuStrip1
        ' 
        ContextMenuStrip1.ImageScalingSize = New Size(24, 24)
        ContextMenuStrip1.Name = "ContextMenuStrip1"
        ContextMenuStrip1.Size = New Size(61, 4)
        ' 
        ' nudQuantity
        ' 
        nudQuantity.Location = New Point(26, 231)
        nudQuantity.Name = "nudQuantity"
        nudQuantity.Size = New Size(180, 32)
        nudQuantity.TabIndex = 21
        ' 
        ' Label2
        ' 
        Label2.Location = New Point(26, 202)
        Label2.Name = "Label2"
        Label2.Size = New Size(92, 26)
        Label2.TabIndex = 22
        Label2.Text = "Quantity"
        ' 
        ' txtCostUnit
        ' 
        txtCostUnit.Location = New Point(26, 292)
        txtCostUnit.Multiline = True
        txtCostUnit.Name = "txtCostUnit"
        txtCostUnit.PlaceholderText = "Cost / Unit (RM)"
        txtCostUnit.Size = New Size(369, 32)
        txtCostUnit.TabIndex = 23
        ' 
        ' txtPriceUnit
        ' 
        txtPriceUnit.Location = New Point(24, 343)
        txtPriceUnit.Multiline = True
        txtPriceUnit.Name = "txtPriceUnit"
        txtPriceUnit.PlaceholderText = "Price / Unit (RM)"
        txtPriceUnit.Size = New Size(369, 32)
        txtPriceUnit.TabIndex = 24
        ' 
        ' NewItemsPanel
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1247, 764)
        Controls.Add(btnCancel)
        Controls.Add(GroupBox1)
        Controls.Add(Panel1)
        Controls.Add(lblNewItems)
        Controls.Add(btnSaveJobs)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "NewItemsPanel"
        StartPosition = FormStartPosition.CenterScreen
        Text = " New Items"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(nudQuantity, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnLogout As Button
    Friend WithEvents btnWorkTracker As Button
    Friend WithEvents btnFinanceReport As Button
    Friend WithEvents btnStock As Button
    Friend WithEvents btnJob As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblNewItems As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtPartID As TextBox
    Friend WithEvents txtPartName As TextBox
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents btnSaveJobs As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents txtPriceUnit As TextBox
    Friend WithEvents txtCostUnit As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents nudQuantity As NumericUpDown
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
End Class
