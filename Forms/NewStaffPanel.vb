Imports System.Security.Cryptography
Imports System.Text
Public Class NewStaffPanel
    Public IsEditMode As Boolean = False
    Public NewStaffID As String
    Public NewStaffName As String
    Public NewDepartment As String
    Public NewKPI As String
    Public NewStatus As String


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
        Else
            ' Mod Tambah Baharu
            Me.Text = "Add New Staff"
            btnSave.Text = "Save Staff"
            txtEmployeeID.ReadOnly = False

            If cmbDepartment.Items.Count > 0 Then cmbDepartment.SelectedIndex = 0
            If cmbStatus.Items.Count > 0 Then cmbStatus.SelectedIndex = 0
        End If

        If cmbDepartment.Items.Count > 0 Then cmbDepartment.SelectedIndex = 0
        If cmbStatus.Items.Count > 0 Then cmbStatus.SelectedIndex = 0
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If String.IsNullOrWhiteSpace(txtEmployeeID.Text) OrElse
           String.IsNullOrWhiteSpace(txtFName.Text) Then
            MessageBox.Show("Sila isi Employee ID dan First Name.", "Maklumat Tidak Lengkap", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Password hanya wajib jika tambah staf baharu
        If Not IsEditMode AndAlso (String.IsNullOrWhiteSpace(txtUsername.Text) OrElse String.IsNullOrWhiteSpace(txtPassword.Text)) Then
            MessageBox.Show("Sila isi Username dan Password untuk staf baharu.", "Maklumat Tidak Lengkap", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Hash password hanya jika ada perubahan / diisi
        If Not String.IsNullOrWhiteSpace(txtPassword.Text) Then
            Dim hashedPassword As String = HashPasswordSHA256(txtPassword.Text)
            ' TODO: Simpan hashedPassword ke kolum EmployeeAuth.Password
        End If

        NewStaffID = txtEmployeeID.Text.Trim()
        NewStaffName = (txtFName.Text.Trim() & " " & txtLName.Text.Trim()).Trim()
        NewDepartment = cmbDepartment.SelectedItem.ToString()
        NewKPI = If(String.IsNullOrWhiteSpace(txtKPI.Text), "-", txtKPI.Text.Trim())
        NewStatus = cmbStatus.SelectedItem.ToString()

        Dim msg As String = If(IsEditMode, "Maklumat staf berjaya dikemaskini!", "Staff berjaya ditambah!")
        MessageBox.Show(msg, "Berjaya", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Function HashPasswordSHA256(password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = sha256.ComputeHash(Encoding.UTF8.GetBytes(password))
            Dim sb As New StringBuilder()
            For Each b As Byte In bytes
                sb.Append(b.ToString("x2"))
            Next
            Return sb.ToString()
        End Using
    End Function

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim result As DialogResult = MessageBox.Show(
        "Adakah anda pasti mahu log keluar?",
        "Pengesahan Log Keluar",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    )

        If result = DialogResult.Yes Then
            ' Buka semula form login (tukar LoginForm ikut nama sebenar form login anda)
            Dim login As New LoginForm()
            login.Show()

            ' Tutup semua form lain yang masih terbuka/tersembunyi kecuali LoginForm
            For i As Integer = Application.OpenForms.Count - 1 To 0 Step -1
                Dim frm As Form = Application.OpenForms(i)
                If frm IsNot login Then
                    frm.Hide()
                End If
            Next
        End If
    End Sub
End Class