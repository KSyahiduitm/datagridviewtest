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
        lblNewJobs = New Label()
        Label2 = New Label()
        txtCustomerName = New TextBox()
        Label3 = New Label()
        txtNoPlat = New TextBox()
        Label4 = New Label()
        txtContact = New TextBox()
        Label5 = New Label()
        txtVehicleInformation = New TextBox()
        Label6 = New Label()
        txtFinalNotes = New TextBox()
        Label7 = New Label()
        txtInitialReview = New TextBox()
        Label8 = New Label()
        txtWhatHasBeenDone = New TextBox()
        btnSaveJobs = New Button()
        Panel2 = New Panel()
        Panel1 = New Panel()
        btnLogout = New Button()
        btnWorkTracker = New Button()
        brnFinanceReport = New Button()
        btnStock = New Button()
        btnJob = New Button()
        btnDashboard = New Button()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        TableLayoutPanel1.SuspendLayout()
        Panel2.SuspendLayout()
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
        TableLayoutPanel1.Size = New Size(1047, 631)
        TableLayoutPanel1.TabIndex = 30
        ' 
        ' lblNewJobs
        ' 
        lblNewJobs.AutoSize = True
        lblNewJobs.Font = New Font("Bahnschrift Condensed", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblNewJobs.Location = New Point(66, 22)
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
        Label2.Text = "Customer Name"
        ' 
        ' txtCustomerName
        ' 
        txtCustomerName.Location = New Point(81, 115)
        txtCustomerName.Margin = New Padding(2)
        txtCustomerName.Multiline = True
        txtCustomerName.Name = "txtCustomerName"
        txtCustomerName.Size = New Size(247, 30)
        txtCustomerName.TabIndex = 16
        ' 
        ' Label3
        ' 
        Label3.Font = New Font("Agency FB", 14F)
        Label3.Location = New Point(366, 93)
        Label3.Margin = New Padding(2, 0, 2, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(136, 25)
        Label3.TabIndex = 17
        Label3.Text = "No. Plat"
        ' 
        ' txtNoPlat
        ' 
        txtNoPlat.Location = New Point(366, 115)
        txtNoPlat.Margin = New Padding(2)
        txtNoPlat.Multiline = True
        txtNoPlat.Name = "txtNoPlat"
        txtNoPlat.Size = New Size(266, 30)
        txtNoPlat.TabIndex = 18
        ' 
        ' Label4
        ' 
        Label4.Font = New Font("Agency FB", 14F)
        Label4.Location = New Point(81, 168)
        Label4.Margin = New Padding(2, 0, 2, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(156, 25)
        Label4.TabIndex = 19
        Label4.Text = "Contact Information"
        ' 
        ' txtContact
        ' 
        txtContact.Location = New Point(81, 196)
        txtContact.Margin = New Padding(2)
        txtContact.Multiline = True
        txtContact.Name = "txtContact"
        txtContact.Size = New Size(247, 30)
        txtContact.TabIndex = 20
        ' 
        ' Label5
        ' 
        Label5.Font = New Font("Agency FB", 14F)
        Label5.Location = New Point(366, 168)
        Label5.Margin = New Padding(2, 0, 2, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(156, 25)
        Label5.TabIndex = 21
        Label5.Text = "Vehicle Information"
        ' 
        ' txtVehicleInformation
        ' 
        txtVehicleInformation.Location = New Point(366, 196)
        txtVehicleInformation.Margin = New Padding(2)
        txtVehicleInformation.Multiline = True
        txtVehicleInformation.Name = "txtVehicleInformation"
        txtVehicleInformation.Size = New Size(266, 30)
        txtVehicleInformation.TabIndex = 22
        ' 
        ' Label6
        ' 
        Label6.Font = New Font("Agency FB", 14F)
        Label6.Location = New Point(81, 253)
        Label6.Margin = New Padding(2, 0, 2, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(156, 25)
        Label6.TabIndex = 23
        Label6.Text = "Final Notes"
        ' 
        ' txtFinalNotes
        ' 
        txtFinalNotes.Location = New Point(81, 282)
        txtFinalNotes.Margin = New Padding(2)
        txtFinalNotes.Multiline = True
        txtFinalNotes.Name = "txtFinalNotes"
        txtFinalNotes.Size = New Size(138, 30)
        txtFinalNotes.TabIndex = 24
        ' 
        ' Label7
        ' 
        Label7.Font = New Font("Agency FB", 14F)
        Label7.Location = New Point(266, 253)
        Label7.Margin = New Padding(2, 0, 2, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(156, 25)
        Label7.TabIndex = 25
        Label7.Text = "Initial Review"
        ' 
        ' txtInitialReview
        ' 
        txtInitialReview.Location = New Point(266, 282)
        txtInitialReview.Margin = New Padding(2)
        txtInitialReview.Multiline = True
        txtInitialReview.Name = "txtInitialReview"
        txtInitialReview.Size = New Size(138, 30)
        txtInitialReview.TabIndex = 26
        ' 
        ' Label8
        ' 
        Label8.Font = New Font("Agency FB", 14F)
        Label8.Location = New Point(458, 253)
        Label8.Margin = New Padding(2, 0, 2, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(156, 25)
        Label8.TabIndex = 27
        Label8.Text = "What Has Been Done"
        ' 
        ' txtWhatHasBeenDone
        ' 
        txtWhatHasBeenDone.Location = New Point(458, 282)
        txtWhatHasBeenDone.Margin = New Padding(2)
        txtWhatHasBeenDone.Multiline = True
        txtWhatHasBeenDone.Name = "txtWhatHasBeenDone"
        txtWhatHasBeenDone.Size = New Size(174, 30)
        txtWhatHasBeenDone.TabIndex = 28
        ' 
        ' btnSaveJobs
        ' 
        btnSaveJobs.BackColor = Color.Khaki
        btnSaveJobs.Font = New Font("Agency FB", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSaveJobs.Location = New Point(492, 357)
        btnSaveJobs.Margin = New Padding(2)
        btnSaveJobs.Name = "btnSaveJobs"
        btnSaveJobs.Size = New Size(139, 41)
        btnSaveJobs.TabIndex = 29
        btnSaveJobs.Text = "Save Jobs"
        btnSaveJobs.UseVisualStyleBackColor = False
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(lblNewJobs)
        Panel2.Controls.Add(Label2)
        Panel2.Controls.Add(btnSaveJobs)
        Panel2.Controls.Add(txtCustomerName)
        Panel2.Controls.Add(txtWhatHasBeenDone)
        Panel2.Controls.Add(Label3)
        Panel2.Controls.Add(Label8)
        Panel2.Controls.Add(txtNoPlat)
        Panel2.Controls.Add(txtInitialReview)
        Panel2.Controls.Add(Label4)
        Panel2.Controls.Add(Label7)
        Panel2.Controls.Add(txtContact)
        Panel2.Controls.Add(txtFinalNotes)
        Panel2.Controls.Add(Label5)
        Panel2.Controls.Add(Label6)
        Panel2.Controls.Add(txtVehicleInformation)
        Panel2.Dock = DockStyle.Fill
        Panel2.Location = New Point(287, 3)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(757, 625)
        Panel2.TabIndex = 31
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
        Panel1.Margin = New Padding(2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(280, 627)
        Panel1.TabIndex = 14
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Transparent
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Agency FB", 12F)
        btnLogout.Location = New Point(17, 380)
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
        ' brnFinanceReport
        ' 
        brnFinanceReport.BackColor = Color.Transparent
        brnFinanceReport.FlatStyle = FlatStyle.Flat
        brnFinanceReport.Font = New Font("Agency FB", 12F)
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
        ' NewJobPanel
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1047, 631)
        Controls.Add(TableLayoutPanel1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Margin = New Padding(2, 2, 2, 2)
        Name = "NewJobPanel"
        StartPosition = FormStartPosition.CenterScreen
        Text = " New Job"
        TableLayoutPanel1.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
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
    Friend WithEvents Label3 As Label
    Friend WithEvents txtNoPlat As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtContact As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtVehicleInformation As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtFinalNotes As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtInitialReview As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtWhatHasBeenDone As TextBox
    Friend WithEvents btnSaveJobs As Button
    Friend WithEvents Panel2 As Panel
End Class
