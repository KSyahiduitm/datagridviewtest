<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class NewJobPanel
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(NewJobPanel))
        TableLayoutPanel1 = New TableLayoutPanel()
        Panel2 = New Panel()
        GroupBox1 = New GroupBox()
        txtCustomerName = New TextBox()
        txtNoPlat = New TextBox()
        txtContact = New TextBox()
        btnSaveJobs = New Button()
        txtVehicleInformation = New TextBox()
        txtWhatHasBeenDone = New TextBox()
        txtFinalNotes = New TextBox()
        txtInitialReview = New TextBox()
        lblNewJobs = New Label()
        Label2 = New Label()
        Panel1 = New Panel()
        btnLogout = New Button()
        btnWorkTracker = New Button()
        brnFinanceReport = New Button()
        btnStock = New Button()
        btnJob = New Button()
        btnDashboard = New Button()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        txtPrice = New TextBox()
        TextBox1 = New TextBox()
        TableLayoutPanel1.SuspendLayout()
        Panel2.SuspendLayout()
        GroupBox1.SuspendLayout()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 2
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 27.173914F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 72.82609F))
        TableLayoutPanel1.Controls.Add(Panel2, 1, 0)
        TableLayoutPanel1.Controls.Add(Panel1, 0, 0)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 1
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 50F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        TableLayoutPanel1.Size = New Size(918, 625)
        TableLayoutPanel1.TabIndex = 30
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(GroupBox1)
        Panel2.Controls.Add(lblNewJobs)
        Panel2.Controls.Add(Label2)
        Panel2.Dock = DockStyle.Fill
        Panel2.Location = New Point(252, 3)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(663, 619)
        Panel2.TabIndex = 31
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(TextBox1)
        GroupBox1.Controls.Add(txtPrice)
        GroupBox1.Controls.Add(txtCustomerName)
        GroupBox1.Controls.Add(txtNoPlat)
        GroupBox1.Controls.Add(txtContact)
        GroupBox1.Controls.Add(btnSaveJobs)
        GroupBox1.Controls.Add(txtVehicleInformation)
        GroupBox1.Controls.Add(txtWhatHasBeenDone)
        GroupBox1.Controls.Add(txtFinalNotes)
        GroupBox1.Controls.Add(txtInitialReview)
        GroupBox1.Font = New Font("Bahnschrift SemiCondensed", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(39, 58)
        GroupBox1.Margin = New Padding(2, 2, 2, 2)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(2, 2, 2, 2)
        GroupBox1.Size = New Size(583, 553)
        GroupBox1.TabIndex = 30
        GroupBox1.TabStop = False
        GroupBox1.Text = "New Jobs Form"
        ' 
        ' txtCustomerName
        ' 
        txtCustomerName.Location = New Point(17, 28)
        txtCustomerName.Margin = New Padding(2, 2, 2, 2)
        txtCustomerName.Multiline = True
        txtCustomerName.Name = "txtCustomerName"
        txtCustomerName.PlaceholderText = "Customers Name"
        txtCustomerName.Size = New Size(546, 21)
        txtCustomerName.TabIndex = 16
        ' 
        ' txtNoPlat
        ' 
        txtNoPlat.Font = New Font("Bahnschrift SemiCondensed", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtNoPlat.Location = New Point(17, 56)
        txtNoPlat.Margin = New Padding(2, 2, 2, 2)
        txtNoPlat.Multiline = True
        txtNoPlat.Name = "txtNoPlat"
        txtNoPlat.PlaceholderText = "No.Plat"
        txtNoPlat.Size = New Size(546, 21)
        txtNoPlat.TabIndex = 18
        ' 
        ' txtContact
        ' 
        txtContact.Location = New Point(17, 87)
        txtContact.Margin = New Padding(2, 2, 2, 2)
        txtContact.Multiline = True
        txtContact.Name = "txtContact"
        txtContact.PlaceholderText = "Contact Information"
        txtContact.Size = New Size(546, 21)
        txtContact.TabIndex = 20
        ' 
        ' btnSaveJobs
        ' 
        btnSaveJobs.BackColor = Color.Khaki
        btnSaveJobs.Font = New Font("Agency FB", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSaveJobs.Location = New Point(445, 508)
        btnSaveJobs.Margin = New Padding(2, 2, 2, 2)
        btnSaveJobs.Name = "btnSaveJobs"
        btnSaveJobs.Size = New Size(116, 29)
        btnSaveJobs.TabIndex = 29
        btnSaveJobs.Text = "Save Jobs"
        btnSaveJobs.UseVisualStyleBackColor = False
        ' 
        ' txtVehicleInformation
        ' 
        txtVehicleInformation.Location = New Point(17, 119)
        txtVehicleInformation.Margin = New Padding(2, 2, 2, 2)
        txtVehicleInformation.Multiline = True
        txtVehicleInformation.Name = "txtVehicleInformation"
        txtVehicleInformation.PlaceholderText = "Vehicle Information"
        txtVehicleInformation.Size = New Size(546, 77)
        txtVehicleInformation.TabIndex = 22
        ' 
        ' txtWhatHasBeenDone
        ' 
        txtWhatHasBeenDone.Location = New Point(15, 291)
        txtWhatHasBeenDone.Margin = New Padding(2, 2, 2, 2)
        txtWhatHasBeenDone.Multiline = True
        txtWhatHasBeenDone.Name = "txtWhatHasBeenDone"
        txtWhatHasBeenDone.PlaceholderText = "What Has Been Done"
        txtWhatHasBeenDone.Size = New Size(546, 87)
        txtWhatHasBeenDone.TabIndex = 28
        ' 
        ' txtFinalNotes
        ' 
        txtFinalNotes.Location = New Point(15, 382)
        txtFinalNotes.Margin = New Padding(2, 2, 2, 2)
        txtFinalNotes.Multiline = True
        txtFinalNotes.Name = "txtFinalNotes"
        txtFinalNotes.PlaceholderText = "Final Notes"
        txtFinalNotes.Size = New Size(546, 87)
        txtFinalNotes.TabIndex = 24
        ' 
        ' txtInitialReview
        ' 
        txtInitialReview.Location = New Point(17, 200)
        txtInitialReview.Margin = New Padding(2, 2, 2, 2)
        txtInitialReview.Multiline = True
        txtInitialReview.Name = "txtInitialReview"
        txtInitialReview.PlaceholderText = "Initial Review"
        txtInitialReview.Size = New Size(546, 87)
        txtInitialReview.TabIndex = 26
        ' 
        ' lblNewJobs
        ' 
        lblNewJobs.AutoSize = True
        lblNewJobs.Font = New Font("Bahnschrift Condensed", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblNewJobs.Location = New Point(39, 15)
        lblNewJobs.Margin = New Padding(2, 0, 2, 0)
        lblNewJobs.Name = "lblNewJobs"
        lblNewJobs.Size = New Size(115, 39)
        lblNewJobs.TabIndex = 14
        lblNewJobs.Text = "New Jobs"
        ' 
        ' Label2
        ' 
        Label2.Font = New Font("Agency FB", 14F)
        Label2.Location = New Point(81, 93)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(136, 25)
        Label2.TabIndex = 15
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
        Panel1.Dock = DockStyle.Fill
        Panel1.Location = New Point(2, 2)
        Panel1.Margin = New Padding(2, 2, 2, 2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(245, 621)
        Panel1.TabIndex = 14
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Transparent
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Agency FB", 12F)
        btnLogout.Location = New Point(17, 574)
        btnLogout.Margin = New Padding(2, 2, 2, 2)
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
        btnWorkTracker.Font = New Font("Agency FB", 12F)
        btnWorkTracker.Location = New Point(17, 331)
        btnWorkTracker.Margin = New Padding(2, 2, 2, 2)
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
        brnFinanceReport.Font = New Font("Agency FB", 12F)
        brnFinanceReport.Location = New Point(17, 272)
        brnFinanceReport.Margin = New Padding(2, 2, 2, 2)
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
        btnStock.Font = New Font("Agency FB", 12F)
        btnStock.Location = New Point(17, 217)
        btnStock.Margin = New Padding(2, 2, 2, 2)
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
        btnJob.Margin = New Padding(2, 2, 2, 2)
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
        btnDashboard.Margin = New Padding(2, 2, 2, 2)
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
        PictureBox1.Margin = New Padding(2, 2, 2, 2)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(59, 49)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' txtPrice
        ' 
        txtPrice.Location = New Point(17, 508)
        txtPrice.Margin = New Padding(2)
        txtPrice.Multiline = True
        txtPrice.Name = "txtPrice"
        txtPrice.PlaceholderText = "Cost (RM)"
        txtPrice.Size = New Size(98, 29)
        txtPrice.TabIndex = 30
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(119, 508)
        TextBox1.Margin = New Padding(2)
        TextBox1.Multiline = True
        TextBox1.Name = "TextBox1"
        TextBox1.PlaceholderText = "Price (RM)"
        TextBox1.Size = New Size(98, 29)
        TextBox1.TabIndex = 31
        ' 
        ' NewJobPanel
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(918, 625)
        Controls.Add(TableLayoutPanel1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Margin = New Padding(2, 2, 2, 2)
        Name = "NewJobPanel"
        StartPosition = FormStartPosition.CenterScreen
        Text = " New Job"
        TableLayoutPanel1.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnLogout As Button
    Friend WithEvents btnWorkTracker As Button
    Friend WithEvents brnFinanceReport As Button
    Friend WithEvents btnStock As Button
    Friend WithEvents btnJob As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblNewJobs As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtCustomerName As TextBox
    Friend WithEvents txtNoPlat As TextBox
    Friend WithEvents txtContact As TextBox
    Friend WithEvents txtVehicleInformation As TextBox
    Friend WithEvents txtFinalNotes As TextBox
    Friend WithEvents txtInitialReview As TextBox
    Friend WithEvents txtWhatHasBeenDone As TextBox
    Friend WithEvents btnSaveJobs As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents TextBox1 As TextBox
End Class
