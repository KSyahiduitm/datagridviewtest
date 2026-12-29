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
        lblNewJobs = New Label()
        btnWorkTracker = New Button()
        brnFinanceReport = New Button()
        btnStock = New Button()
        btnJob = New Button()
        btnDashboard = New Button()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        Panel1 = New Panel()
        btnLogout = New Button()
        Label2 = New Label()
        txtCustomerName = New TextBox()
        txtNoPlat = New TextBox()
        Label3 = New Label()
        txtContact = New TextBox()
        Label4 = New Label()
        txtVehicleInformation = New TextBox()
        Label5 = New Label()
        txtFinalNotes = New TextBox()
        Label6 = New Label()
        txtInitialReview = New TextBox()
        Label7 = New Label()
        txtWhatHasBeenDone = New TextBox()
        Label8 = New Label()
        btnSaveJobs = New Button()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblNewJobs
        ' 
        lblNewJobs.AutoSize = True
        lblNewJobs.Font = New Font("Bahnschrift Condensed", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblNewJobs.Location = New Point(330, 28)
        lblNewJobs.Name = "lblNewJobs"
        lblNewJobs.Size = New Size(172, 58)
        lblNewJobs.TabIndex = 14
        lblNewJobs.Text = "New Jobs"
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
        Panel1.Location = New Point(1, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(284, 711)
        Panel1.TabIndex = 13
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Transparent
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Agency FB", 12F)
        btnLogout.Location = New Point(24, 634)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(84, 49)
        btnLogout.TabIndex = 8
        btnLogout.Text = "Logout"
        btnLogout.TextAlign = ContentAlignment.MiddleLeft
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' Label2
        ' 
        Label2.Font = New Font("Agency FB", 14F)
        Label2.Location = New Point(351, 146)
        Label2.Name = "Label2"
        Label2.Size = New Size(195, 41)
        Label2.TabIndex = 15
        Label2.Text = "Customer Name"
        ' 
        ' txtCustomerName
        ' 
        txtCustomerName.Location = New Point(351, 183)
        txtCustomerName.Multiline = True
        txtCustomerName.Name = "txtCustomerName"
        txtCustomerName.Size = New Size(351, 47)
        txtCustomerName.TabIndex = 16
        ' 
        ' txtNoPlat
        ' 
        txtNoPlat.Location = New Point(759, 183)
        txtNoPlat.Multiline = True
        txtNoPlat.Name = "txtNoPlat"
        txtNoPlat.Size = New Size(378, 47)
        txtNoPlat.TabIndex = 18
        ' 
        ' Label3
        ' 
        Label3.Font = New Font("Agency FB", 14F)
        Label3.Location = New Point(759, 146)
        Label3.Name = "Label3"
        Label3.Size = New Size(195, 41)
        Label3.TabIndex = 17
        Label3.Text = "No. Plat"
        ' 
        ' txtContact
        ' 
        txtContact.Location = New Point(351, 318)
        txtContact.Multiline = True
        txtContact.Name = "txtContact"
        txtContact.Size = New Size(351, 47)
        txtContact.TabIndex = 20
        ' 
        ' Label4
        ' 
        Label4.Font = New Font("Agency FB", 14F)
        Label4.Location = New Point(351, 271)
        Label4.Name = "Label4"
        Label4.Size = New Size(223, 41)
        Label4.TabIndex = 19
        Label4.Text = "Contact Information"
        ' 
        ' txtVehicleInformation
        ' 
        txtVehicleInformation.Location = New Point(759, 318)
        txtVehicleInformation.Multiline = True
        txtVehicleInformation.Name = "txtVehicleInformation"
        txtVehicleInformation.Size = New Size(378, 47)
        txtVehicleInformation.TabIndex = 22
        ' 
        ' Label5
        ' 
        Label5.Font = New Font("Agency FB", 14F)
        Label5.Location = New Point(759, 271)
        Label5.Name = "Label5"
        Label5.Size = New Size(223, 41)
        Label5.TabIndex = 21
        Label5.Text = "Vehicle Information"
        ' 
        ' txtFinalNotes
        ' 
        txtFinalNotes.Location = New Point(351, 461)
        txtFinalNotes.Multiline = True
        txtFinalNotes.Name = "txtFinalNotes"
        txtFinalNotes.Size = New Size(195, 47)
        txtFinalNotes.TabIndex = 24
        ' 
        ' Label6
        ' 
        Label6.Font = New Font("Agency FB", 14F)
        Label6.Location = New Point(351, 414)
        Label6.Name = "Label6"
        Label6.Size = New Size(223, 41)
        Label6.TabIndex = 23
        Label6.Text = "Final Notes"
        ' 
        ' txtInitialReview
        ' 
        txtInitialReview.Location = New Point(616, 461)
        txtInitialReview.Multiline = True
        txtInitialReview.Name = "txtInitialReview"
        txtInitialReview.Size = New Size(195, 47)
        txtInitialReview.TabIndex = 26
        ' 
        ' Label7
        ' 
        Label7.Font = New Font("Agency FB", 14F)
        Label7.Location = New Point(616, 414)
        Label7.Name = "Label7"
        Label7.Size = New Size(223, 41)
        Label7.TabIndex = 25
        Label7.Text = "Initial Review"
        ' 
        ' txtWhatHasBeenDone
        ' 
        txtWhatHasBeenDone.Location = New Point(890, 461)
        txtWhatHasBeenDone.Multiline = True
        txtWhatHasBeenDone.Name = "txtWhatHasBeenDone"
        txtWhatHasBeenDone.Size = New Size(247, 47)
        txtWhatHasBeenDone.TabIndex = 28
        ' 
        ' Label8
        ' 
        Label8.Font = New Font("Agency FB", 14F)
        Label8.Location = New Point(890, 414)
        Label8.Name = "Label8"
        Label8.Size = New Size(223, 41)
        Label8.TabIndex = 27
        Label8.Text = "What Has Been Done"
        ' 
        ' btnSaveJobs
        ' 
        btnSaveJobs.BackColor = Color.Khaki
        btnSaveJobs.Font = New Font("Agency FB", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSaveJobs.Location = New Point(939, 586)
        btnSaveJobs.Name = "btnSaveJobs"
        btnSaveJobs.Size = New Size(198, 68)
        btnSaveJobs.TabIndex = 29
        btnSaveJobs.Text = "Save Jobs"
        btnSaveJobs.UseVisualStyleBackColor = False
        ' 
        ' NewJobPanel
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1183, 711)
        Controls.Add(btnSaveJobs)
        Controls.Add(txtWhatHasBeenDone)
        Controls.Add(Label8)
        Controls.Add(txtInitialReview)
        Controls.Add(Label7)
        Controls.Add(txtFinalNotes)
        Controls.Add(Label6)
        Controls.Add(txtVehicleInformation)
        Controls.Add(Label5)
        Controls.Add(txtContact)
        Controls.Add(Label4)
        Controls.Add(txtNoPlat)
        Controls.Add(Label3)
        Controls.Add(txtCustomerName)
        Controls.Add(Label2)
        Controls.Add(lblNewJobs)
        Controls.Add(Panel1)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "NewJobPanel"
        StartPosition = FormStartPosition.CenterScreen
        Text = " New Job"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblNewJobs As Label
    Friend WithEvents btnWorkTracker As Button
    Friend WithEvents brnFinanceReport As Button
    Friend WithEvents btnStock As Button
    Friend WithEvents btnJob As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents txtCustomerName As TextBox
    Friend WithEvents txtNoPlat As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtContact As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtVehicleInformation As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtFinalNotes As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtInitialReview As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtWhatHasBeenDone As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents btnSaveJobs As Button
    Friend WithEvents btnLogout As Button
End Class
