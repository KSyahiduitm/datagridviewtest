Imports System.Security.Cryptography
Imports System.Text
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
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

    Dim empColumn As String() = {
        "EmployeeID",
        "EmployeeRole",
        "EmployeeDepartment",
        "EmployeeIC",
        "EmployeeDOB",
        "EmployeeLName",
        "EmployeeFName",
        "EmployeeStartDate",
        "EmployeeKPI",
        "EmployeeAddress",
        "EmployeeStatus",
        "EmployeePhone",
        "EmployeeEmail"
    }

    Dim empComp As String() = {
        "StartHour",
        "EndHour",
        "NormalRate",
        "NormalLength",
        "OvertimeRate"
    }

    Private Sub NewStaffPanel_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If IsEditMode Then
            ' Mod Edit: isi data sedia ada & kunci Employee ID
            Me.Text = "Edit Staff"
            btnSave.Text = "Update Staff"

            Dim rawData As List(Of (column As String, value As String)) = DatabaseManager.GetSingularRowData("Employee", empColumn, $"EmployeeId = '{NewStaffID}'")

            ' Convert list of tuples to a case-insensitive Dictionary for safe lookup
            Dim data As Dictionary(Of String, String) = rawData.ToDictionary(
    Function(x) x.column,
    Function(x) x.value,
    StringComparer.OrdinalIgnoreCase
)

            txtEmployeeID.Text = data("EmployeeID")
            txtRole.Text = data("EmployeeRole")
            NewDepartment = data("EmployeeDepartment")
            txtIC.Text = data("EmployeeIC")
            dtpDOB.Text = data("EmployeeDOB")
            txtLName.Text = data("EmployeeLName")
            txtFName.Text = data("EmployeeFName")
            dtpStartDate.Value = Date.Parse(data("EmployeeStartDate"))
            txtKPI.Text = data("EmployeeKPI")
            txtAddress.Text = data("EmployeeAddress")
            cmbStatus.Text = data("EmployeeStatus")
            txtPhone.Text = data("EmployeePhone")
            txtEmail.Text = data("EmployeeEmail")
            txtEmployeeID.Text = NewStaffID
            txtEmployeeID.ReadOnly = True

            txtKPI.Text = NewKPI

            rawData = DatabaseManager.GetSingularRowData("EmployeeCompensation", empComp, $"EmployeeId = '{NewStaffID}'")

            ' Convert list of tuples to a case-insensitive Dictionary for safe lookup
            data = rawData.ToDictionary(
    Function(x) x.column,
    Function(x) x.value,
 StringComparer.OrdinalIgnoreCase)

            dtpStartHour.Value = DateTime.Parse(data("StartHour"))
            dtpEndHour.Value = Date.Parse(data("EndHour"))
            txtNormalRate.Text = data("NormalRate")
            txtoutNormalLength.Text = data("NormalLength")
            txtOvertimeRate.Text = data("OvertimeRate")

            cmbStatus.Items.Add("Dismissed")
        Else
            ' Mod Tambah Baharu
            Me.Text = "Add New Staff"
            btnSave.Text = "Save Staff"
            txtEmployeeID.ReadOnly = True
            txtEmployeeID.Text = DatabaseManager.GenerateNextPK("Employee", "EmployeeID", "EMP", 2)

            If cmbDepartment.Items.Count > 0 Then cmbDepartment.SelectedIndex = 0
            If cmbStatus.Items.Count > 0 Then cmbStatus.SelectedIndex = 0
            cmbStatus.Items.Remove("Dismissed")
        End If

        If cmbDepartment.Items.Count > 0 Then cmbDepartment.SelectedIndex = 0
        If cmbStatus.Items.Count > 0 Then cmbStatus.SelectedIndex = 0

        ' Redo department list
        Dim depts As List(Of String) = DatabaseManager.GetVectorColumn("EmployeeDepartment", "Employee", "1=1")
        depts = depts.Where(Function(d) Not String.IsNullOrWhiteSpace(d)).Distinct(StringComparer.OrdinalIgnoreCase).ToList()

        cmbDepartment.Items.Clear()
        cmbDepartment.Items.AddRange(depts.ToArray())

        cmbDepartment.SelectedIndex = cmbDepartment.FindStringExact(NewDepartment.Trim())
        cmbStatus.SelectedIndex = cmbStatus.FindStringExact(NewStatus.Trim())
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
            MessageBox.Show("Please fill Username and Password for new staff", "Incomplete Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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
            DatabaseManager.UpdateData("Employee", values, "EmployeeID", NewStaffID)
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