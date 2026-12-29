<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class NewStaffPanel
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(NewStaffPanel))
        panelMain = New Panel()
        btnLogout = New Button()
        btnWorkTracker = New Button()
        brnFinanceReport = New Button()
        btnStock = New Button()
        btnJob = New Button()
        btnDashboard = New Button()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        lbl = New Label()
        txtEmployeeID = New TextBox()
        GroupBox1 = New GroupBox()
        txtKPI = New TextBox()
        txtAddress = New TextBox()
        txtEmail = New TextBox()
        txtPhone = New TextBox()
        Label5 = New Label()
        cmbStatus = New ComboBox()
        Label4 = New Label()
        txtRole = New TextBox()
        Label3 = New Label()
        dtpStartDate = New DateTimePicker()
        Label2 = New Label()
        dtpDOB = New DateTimePicker()
        cmbDepartment = New ComboBox()
        txtIC = New TextBox()
        txtLName = New TextBox()
        txtFName = New TextBox()
        GroupBox2 = New GroupBox()
        txtPassword = New TextBox()
        txtUsername = New TextBox()
        GroupBox3 = New GroupBox()
        txtoutNormalLength = New TextBox()
        txtOvertimeRate = New TextBox()
        txtNormalRate = New TextBox()
        dtpEndHour = New DateTimePicker()
        Label8 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        dtpStartHour = New DateTimePicker()
        btnSave = New Button()
        btnCancel = New Button()
        panelMain.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox3.SuspendLayout()
        SuspendLayout()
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
        panelMain.Location = New Point(0, 0)
        panelMain.Margin = New Padding(2)
        panelMain.Name = "panelMain"
        panelMain.Size = New Size(195, 691)
        panelMain.TabIndex = 47
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Transparent
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Agency FB", 12F)
        btnLogout.Location = New Point(17, 628)
        btnLogout.Margin = New Padding(2)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(59, 29)
        btnLogout.TabIndex = 7
        btnLogout.Text = "Logout"
        btnLogout.TextAlign = ContentAlignment.MiddleLeft
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' btnWorkTracker
        ' 
        btnWorkTracker.BackColor = Color.Khaki
        btnWorkTracker.FlatStyle = FlatStyle.Flat
        btnWorkTracker.Font = New Font("Agency FB", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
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
        btnJob.BackColor = Color.Transparent
        btnJob.FlatStyle = FlatStyle.Flat
        btnJob.Font = New Font("Agency FB", 12F)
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
        ' lbl
        ' 
        lbl.AutoSize = True
        lbl.Font = New Font("Bahnschrift Condensed", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbl.Location = New Point(232, 17)
        lbl.Margin = New Padding(2, 0, 2, 0)
        lbl.Name = "lbl"
        lbl.Size = New Size(164, 39)
        lbl.TabIndex = 48
        lbl.Text = "Add New Staff"
        ' 
        ' txtEmployeeID
        ' 
        txtEmployeeID.ForeColor = SystemColors.InactiveCaption
        txtEmployeeID.Location = New Point(9, 21)
        txtEmployeeID.Margin = New Padding(2)
        txtEmployeeID.Name = "txtEmployeeID"
        txtEmployeeID.PlaceholderText = "Employee ID"
        txtEmployeeID.ReadOnly = True
        txtEmployeeID.Size = New Size(277, 24)
        txtEmployeeID.TabIndex = 49
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(txtKPI)
        GroupBox1.Controls.Add(txtAddress)
        GroupBox1.Controls.Add(txtEmail)
        GroupBox1.Controls.Add(txtPhone)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(cmbStatus)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(txtRole)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(dtpStartDate)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(dtpDOB)
        GroupBox1.Controls.Add(cmbDepartment)
        GroupBox1.Controls.Add(txtIC)
        GroupBox1.Controls.Add(txtLName)
        GroupBox1.Controls.Add(txtFName)
        GroupBox1.Controls.Add(txtEmployeeID)
        GroupBox1.Font = New Font("Bahnschrift SemiCondensed", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(240, 60)
        GroupBox1.Margin = New Padding(2)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(2)
        GroupBox1.Size = New Size(643, 275)
        GroupBox1.TabIndex = 50
        GroupBox1.TabStop = False
        GroupBox1.Text = "Staff Informatiion"
        ' 
        ' txtKPI
        ' 
        txtKPI.Location = New Point(345, 142)
        txtKPI.Margin = New Padding(2)
        txtKPI.Name = "txtKPI"
        txtKPI.PlaceholderText = "KPI"
        txtKPI.Size = New Size(277, 24)
        txtKPI.TabIndex = 67
        ' 
        ' txtAddress
        ' 
        txtAddress.Location = New Point(345, 109)
        txtAddress.Margin = New Padding(2)
        txtAddress.Multiline = True
        txtAddress.Name = "txtAddress"
        txtAddress.PlaceholderText = "Address"
        txtAddress.Size = New Size(277, 21)
        txtAddress.TabIndex = 66
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(345, 80)
        txtEmail.Margin = New Padding(2)
        txtEmail.Name = "txtEmail"
        txtEmail.PlaceholderText = "Email"
        txtEmail.Size = New Size(277, 24)
        txtEmail.TabIndex = 65
        ' 
        ' txtPhone
        ' 
        txtPhone.Location = New Point(345, 49)
        txtPhone.Margin = New Padding(2)
        txtPhone.Name = "txtPhone"
        txtPhone.PlaceholderText = "Phone"
        txtPhone.Size = New Size(277, 24)
        txtPhone.TabIndex = 64
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(345, 217)
        Label5.Margin = New Padding(2, 0, 2, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(43, 17)
        Label5.TabIndex = 63
        Label5.Text = "Status"
        ' 
        ' cmbStatus
        ' 
        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatus.FormattingEnabled = True
        cmbStatus.Items.AddRange(New Object() {"Full Time", "Part-Time", "Intern"})
        cmbStatus.Location = New Point(345, 237)
        cmbStatus.Margin = New Padding(2)
        cmbStatus.Name = "cmbStatus"
        cmbStatus.Size = New Size(277, 24)
        cmbStatus.TabIndex = 62
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(345, 170)
        Label4.Margin = New Padding(2, 0, 2, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(72, 17)
        Label4.TabIndex = 61
        Label4.Text = "Department"
        ' 
        ' txtRole
        ' 
        txtRole.Location = New Point(345, 21)
        txtRole.Margin = New Padding(2)
        txtRole.Name = "txtRole"
        txtRole.PlaceholderText = "Role"
        txtRole.Size = New Size(277, 24)
        txtRole.TabIndex = 60
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(9, 200)
        Label3.Margin = New Padding(2, 0, 2, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(63, 17)
        Label3.TabIndex = 59
        Label3.Text = "Start Date"
        ' 
        ' dtpStartDate
        ' 
        dtpStartDate.Format = DateTimePickerFormat.Short
        dtpStartDate.Location = New Point(9, 221)
        dtpStartDate.Margin = New Padding(2)
        dtpStartDate.Name = "dtpStartDate"
        dtpStartDate.Size = New Size(277, 24)
        dtpStartDate.TabIndex = 58
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(9, 147)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(77, 17)
        Label2.TabIndex = 57
        Label2.Text = "Date Of Birth"
        ' 
        ' dtpDOB
        ' 
        dtpDOB.Format = DateTimePickerFormat.Short
        dtpDOB.Location = New Point(9, 169)
        dtpDOB.Margin = New Padding(2)
        dtpDOB.Name = "dtpDOB"
        dtpDOB.Size = New Size(277, 24)
        dtpDOB.TabIndex = 56
        ' 
        ' cmbDepartment
        ' 
        cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList
        cmbDepartment.FormattingEnabled = True
        cmbDepartment.Items.AddRange(New Object() {"Finance ", "Workshop", "Inventory"})
        cmbDepartment.Location = New Point(345, 190)
        cmbDepartment.Margin = New Padding(2)
        cmbDepartment.Name = "cmbDepartment"
        cmbDepartment.Size = New Size(277, 24)
        cmbDepartment.TabIndex = 55
        ' 
        ' txtIC
        ' 
        txtIC.Location = New Point(9, 109)
        txtIC.Margin = New Padding(2)
        txtIC.Name = "txtIC"
        txtIC.PlaceholderText = "IC Number"
        txtIC.Size = New Size(277, 24)
        txtIC.TabIndex = 53
        ' 
        ' txtLName
        ' 
        txtLName.Location = New Point(9, 80)
        txtLName.Margin = New Padding(2)
        txtLName.Name = "txtLName"
        txtLName.PlaceholderText = "Last Name"
        txtLName.Size = New Size(277, 24)
        txtLName.TabIndex = 52
        ' 
        ' txtFName
        ' 
        txtFName.Location = New Point(9, 49)
        txtFName.Margin = New Padding(2)
        txtFName.Name = "txtFName"
        txtFName.PlaceholderText = "First Name"
        txtFName.Size = New Size(277, 24)
        txtFName.TabIndex = 51
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(txtPassword)
        GroupBox2.Controls.Add(txtUsername)
        GroupBox2.Font = New Font("Bahnschrift SemiCondensed", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox2.Location = New Point(240, 344)
        GroupBox2.Margin = New Padding(2)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Padding = New Padding(2)
        GroupBox2.Size = New Size(643, 58)
        GroupBox2.TabIndex = 68
        GroupBox2.TabStop = False
        GroupBox2.Text = "Staff Authentification"
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(345, 21)
        txtPassword.Margin = New Padding(2)
        txtPassword.Name = "txtPassword"
        txtPassword.PlaceholderText = "Password"
        txtPassword.Size = New Size(277, 24)
        txtPassword.TabIndex = 51
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(9, 21)
        txtUsername.Margin = New Padding(2)
        txtUsername.Name = "txtUsername"
        txtUsername.PlaceholderText = "Username"
        txtUsername.Size = New Size(277, 24)
        txtUsername.TabIndex = 49
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(txtoutNormalLength)
        GroupBox3.Controls.Add(txtOvertimeRate)
        GroupBox3.Controls.Add(txtNormalRate)
        GroupBox3.Controls.Add(dtpEndHour)
        GroupBox3.Controls.Add(Label8)
        GroupBox3.Controls.Add(Label6)
        GroupBox3.Controls.Add(Label7)
        GroupBox3.Controls.Add(dtpStartHour)
        GroupBox3.Font = New Font("Bahnschrift SemiCondensed", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox3.Location = New Point(240, 413)
        GroupBox3.Margin = New Padding(2)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Padding = New Padding(2)
        GroupBox3.Size = New Size(643, 196)
        GroupBox3.TabIndex = 69
        GroupBox3.TabStop = False
        GroupBox3.Text = "Staff Wage"
        ' 
        ' txtoutNormalLength
        ' 
        txtoutNormalLength.BackColor = SystemColors.InactiveCaption
        txtoutNormalLength.ForeColor = SystemColors.InfoText
        txtoutNormalLength.Location = New Point(9, 155)
        txtoutNormalLength.Margin = New Padding(2)
        txtoutNormalLength.Name = "txtoutNormalLength"
        txtoutNormalLength.PlaceholderText = "Normal Shift Length"
        txtoutNormalLength.ReadOnly = True
        txtoutNormalLength.Size = New Size(277, 24)
        txtoutNormalLength.TabIndex = 77
        ' 
        ' txtOvertimeRate
        ' 
        txtOvertimeRate.Location = New Point(345, 85)
        txtOvertimeRate.Margin = New Padding(2)
        txtOvertimeRate.Name = "txtOvertimeRate"
        txtOvertimeRate.PlaceholderText = "Overtime Rate (RM)"
        txtOvertimeRate.Size = New Size(277, 24)
        txtOvertimeRate.TabIndex = 76
        txtOvertimeRate.UseSystemPasswordChar = True
        ' 
        ' txtNormalRate
        ' 
        txtNormalRate.Location = New Point(345, 48)
        txtNormalRate.Margin = New Padding(2)
        txtNormalRate.Name = "txtNormalRate"
        txtNormalRate.PlaceholderText = "Normal Rate (RM)"
        txtNormalRate.Size = New Size(277, 24)
        txtNormalRate.TabIndex = 52
        txtNormalRate.UseSystemPasswordChar = True
        ' 
        ' dtpEndHour
        ' 
        dtpEndHour.Format = DateTimePickerFormat.Time
        dtpEndHour.Location = New Point(9, 102)
        dtpEndHour.Margin = New Padding(2)
        dtpEndHour.Name = "dtpEndHour"
        dtpEndHour.ShowUpDown = True
        dtpEndHour.Size = New Size(277, 24)
        dtpEndHour.TabIndex = 74
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(9, 136)
        Label8.Margin = New Padding(2, 0, 2, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(89, 17)
        Label8.TabIndex = 73
        Label8.Text = "Normal Length"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(9, 79)
        Label6.Margin = New Padding(2, 0, 2, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(58, 17)
        Label6.TabIndex = 71
        Label6.Text = "End Hour"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(9, 26)
        Label7.Margin = New Padding(2, 0, 2, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(64, 17)
        Label7.TabIndex = 69
        Label7.Text = "Start Hour"
        ' 
        ' dtpStartHour
        ' 
        dtpStartHour.Format = DateTimePickerFormat.Time
        dtpStartHour.Location = New Point(9, 48)
        dtpStartHour.Margin = New Padding(2)
        dtpStartHour.Name = "dtpStartHour"
        dtpStartHour.ShowUpDown = True
        dtpStartHour.Size = New Size(277, 24)
        dtpStartHour.TabIndex = 68
        ' 
        ' btnSave
        ' 
        btnSave.BackColor = Color.Khaki
        btnSave.FlatStyle = FlatStyle.Flat
        btnSave.Font = New Font("Bahnschrift SemiLight Condensed", 9F)
        btnSave.Location = New Point(585, 625)
        btnSave.Margin = New Padding(2)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(139, 32)
        btnSave.TabIndex = 71
        btnSave.Text = "Save Staff"
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' btnCancel
        ' 
        btnCancel.BackColor = Color.Khaki
        btnCancel.FlatStyle = FlatStyle.Flat
        btnCancel.Font = New Font("Bahnschrift SemiLight Condensed", 9F)
        btnCancel.Location = New Point(743, 625)
        btnCancel.Margin = New Padding(2)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(139, 32)
        btnCancel.TabIndex = 70
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' NewStaffPanel
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        AutoScroll = True
        BackColor = Color.White
        ClientSize = New Size(911, 699)
        Controls.Add(btnSave)
        Controls.Add(btnCancel)
        Controls.Add(GroupBox3)
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox1)
        Controls.Add(panelMain)
        Controls.Add(lbl)
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Margin = New Padding(2)
        Name = "NewStaffPanel"
        StartPosition = FormStartPosition.CenterScreen
        Text = " New Staff"
        panelMain.ResumeLayout(False)
        panelMain.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents panelMain As Panel
    Friend WithEvents btnLogout As Button
    Friend WithEvents btnWorkTracker As Button
    Friend WithEvents brnFinanceReport As Button
    Friend WithEvents btnStock As Button
    Friend WithEvents btnJob As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lbl As Label
    Friend WithEvents txtEmployeeID As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtIC As TextBox
    Friend WithEvents txtLName As TextBox
    Friend WithEvents txtFName As TextBox
    Friend WithEvents cmbDepartment As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents dtpDOB As DateTimePicker
    Friend WithEvents Label3 As Label
    Friend WithEvents dtpStartDate As DateTimePicker
    Friend WithEvents Label4 As Label
    Friend WithEvents txtRole As TextBox
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtPhone As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents cmbStatus As ComboBox
    Friend WithEvents txtKPI As TextBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents dtpStartHour As DateTimePicker
    Friend WithEvents Label8 As Label
    Friend WithEvents txtOvertimeRate As TextBox
    Friend WithEvents txtNormalRate As TextBox
    Friend WithEvents dtpEndHour As DateTimePicker
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents txtoutNormalLength As TextBox
End Class
