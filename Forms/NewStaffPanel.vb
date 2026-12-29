Imports System.Security.Cryptography
Imports System.Text
Public Class NewStaffPanel
    Public IsEditMode As Boolean = False
    Public NewStaffID As String
    Public NewStaffName As String
    Public NewDepartment As String
    Public NewKPI As String
    Public NewStatus As String
    Public NewDOB As Date
    Public NewStart As Date
    Public NewFName As String
    Public NewLName As String
    Public NewRole As String
    Public NewIC As String
    Public NewPhone As String
    Public NewAddress As String
    Public NewEmail As String


    Private Sub NewStaffPanel_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If IsEditMode Then
            ' Mod Edit: isi data sedia ada & kunci Employee ID
            Me.Text = "Edit Staff"
            btnSave.Text = "Update Staff"

            txtEmployeeID.Text = NewStaffID
            txtEmployeeID.ReadOnly = True

            ' Pecahkan nama penuh kepada First Name & Last Name
            Dim parts As String() = NewStaffName.Split(" "c, 2)
            txtFName.Text = parts(0)
            txtLName.Text = If(parts.Length > 1, parts(1), "")

            cmbDepartment.SelectedItem = NewDepartment
            txtKPI.Text = NewKPI
            cmbStatus.SelectedItem = NewStatus
            cmbStatus.Items.Add("Dismissed")
        Else
            ' Mod Tambah Baharu
            Me.Text = "Add New Staff"
            btnSave.Text = "Save Staff"
            txtEmployeeID.ReadOnly = False


            txtEmployeeID.Text = DatabaseManager.GenerateNextPK("Employee", "EmployeeID", "EMP", 2)

            If cmbDepartment.Items.Count > 0 Then cmbDepartment.SelectedIndex = 0
            If cmbStatus.Items.Count > 0 Then cmbStatus.SelectedIndex = 0
            cmbStatus.Items.Remove("Dismissed")
        End If

        If cmbDepartment.Items.Count > 0 Then cmbDepartment.SelectedIndex = 0
        If cmbStatus.Items.Count > 0 Then cmbStatus.SelectedIndex = 0

        ' redo department list
        Dim depts As List(Of String) = DatabaseManager.GetVectorColumn("EmployeeDepartment", "Employee", "1=1")
        depts = depts.Distinct().ToList()
        cmbDepartment.Items.Clear()
        cmbDepartment.Items.AddRange(depts)
    End Sub

    Dim values As List(Of (column As String, value As String))

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If String.IsNullOrWhiteSpace(txtEmployeeID.Text) OrElse
           String.IsNullOrWhiteSpace(txtFName.Text) Then
            MessageBox.Show("Please fill Employee ID and First Name.", "Incomplete Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Password hanya wajib jika tambah staf baharu
        If Not IsEditMode AndAlso (String.IsNullOrWhiteSpace(txtUsername.Text) OrElse String.IsNullOrWhiteSpace(txtPassword.Text)) Then
            MessageBox.Show("Please fill Username and Password untuk staf baharu.", "Incomplete Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        NewStaffID = txtEmployeeID.Text.Trim()
        NewFName = txtFName.Text.Trim()
        NewLName = txtLName.Text.Trim()
        NewStaffName = (txtFName.Text.Trim() & " " & txtLName.Text.Trim()).Trim()
        NewDepartment = cmbDepartment.SelectedItem.ToString()
        NewKPI = If(String.IsNullOrWhiteSpace(txtKPI.Text), "-", txtKPI.Text.Trim())
        NewStatus = cmbStatus.SelectedItem.ToString()
        NewStart = dtpStartDate.Value
        NewDOB = dtpStartDate.Value
        NewPhone = txtPhone.Text
        NewEmail = txtEmail.Text
        NewAddress = txtAddress.Text
        NewIC = txtIC.Text
        NewRole = txtRole.Text

        If IsEditMode Then
            values = New List(Of (column As String, value As String)) From {
            ("EmployeeID", NewStaffID),
            ("EmployeeRole", NewRole),
            ("EmployeeDepartment", NewDepartment),
            ("EmployeeIC", NewIC),
            ("EmployeeDOB", NewDOB.ToString("yyyy-MM-dd")),
            ("EmployeeLName", NewLName),
            ("EmployeeFName", NewFName),
            ("EmployeeStartDate", NewStart.ToString("yyyy-MM-dd")),
            ("EmployeeKPI", NewKPI),
            ("EmployeeAddress", NewAddress),
            ("EmployeeStatus", NewStatus),
            ("EmployeePhone", NewPhone),
            ("EmployeeEmail", NewEmail)
            }
            DatabaseManager.InsertData("Employee", values)
        Else

        End If


        'Fll this AFTER inserting employee
        If Not String.IsNullOrWhiteSpace(txtPassword.Text) Then
            Dim hashedPassword As String = HashPasswordSHA256(txtPassword.Text)
            ' TODO: Simpan hashedPassword ke kolum EmployeeAuth.Password
            DatabaseManager.InsertData("EmployeeAuth",
                New List(Of (column As String, value As String)) From {
    ("EmployeeID", NewStaffID),
    ("Username", txtUsername.Text),
    ("Password", HashPasswordSHA256(txtPassword.Text.Trim()))}
    )
        End If





        Dim msg As String = If(IsEditMode, "Staff information updated successfully!", "Staff added successfully!")
        MessageBox.Show(msg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Me.DialogResult = DialogResult.OK
        IsEditMode = False
        Me.Close()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = DialogResult.Cancel
        IsEditMode = False
        Me.Close()
    End Sub

    Private Function HashPasswordSHA256(password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = sha256.ComputeHash(Encoding.UTF8.GetBytes(password))
            Dim sb As New StringBuilder()
            For Each b As Byte In bytes
                sb.Append(b.ToString("x2"))
            Next
            Return sb.ToString().ToUpper().Trim()
        End Using
    End Function
End Class