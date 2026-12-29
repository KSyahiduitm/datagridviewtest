Imports MultipageTest.DynamicDGVModule

Public Class WorkTrackerPanel
    Dim _searchConfig As SearchConfig

    Private Sub WorkTrackerPanel_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Gaya header jadual
        dgvStaff.EnableHeadersVisualStyles = False
        dgvStaff.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(224, 224, 224)
        dgvStaff.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgvStaff.ColumnHeadersHeight = 40
        dgvStaff.RowTemplate.Height = 38
#If DEBUG Then
        DatabaseManager.StartDatabase()
#End If

        '(ColumnName, Display Name)
        _searchConfig = New SearchConfig With {
            .TableName = "Employee",
            .DefaultPlaceholder = "Default placeholder goes here",
            .AllowedHeaders = New List(Of (Id As String, Name As String)) From {
                ("EmployeeID", "Employee ID"),
                ("EmployeeFName", "First Name"),
                ("EmployeeLName", "Last Name"),
                ("EmployeeDepartment", "Department"),
                ("EmployeeKPI", "KPI"),
                ("EmployeeStatus", "Status")
            },
            .SearchableColumns = New List(Of (Id As String, Name As String)) From {
                ("StaffLName", "Staff Name")
            },
            .DateColumns = New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
                Nothing
            },
            .BaseWhereCondition = $"1=1"
        }
        DynamicDGVModule.InitializeSearch(_searchConfig, dgvStaff, New ComboBox(), txtSearchStaff)
        ApplyStatusColors()
        dgvStaff.ClearSelection()
    End Sub

    Private Sub ApplyStatusColors()
        For Each row As DataGridViewRow In dgvStaff.Rows
            Dim status As String = If(row.Cells("EmployeeStatus").Value?.ToString(), "")
            Dim cell = row.Cells("EmployeeStatus").Style

            If status = "Intern" Then
                cell.BackColor = Color.FromArgb(255, 226, 122) ' Kuning
                cell.ForeColor = Color.Black
            ElseIf status = "Part-Time" Then
                cell.BackColor = Color.FromArgb(217, 217, 217) ' Kelabu cair
                cell.ForeColor = Color.Black
            ElseIf status = "Full Time" Then
                cell.BackColor = Color.White
                cell.ForeColor = Color.Black
            ElseIf status = "Dismissed" Then
                cell.BackColor = Color.Red
                cell.ForeColor = Color.Black
            End If
        Next
    End Sub

    ' Carian langsung ikut Nama atau Staff ID
    Private Sub txtSearchStaff_TextChanged(sender As Object, e As EventArgs) Handles txtSearchStaff.TextChanged
        Dim keyword As String = txtSearchStaff.Text.Trim().ToLower()

        For Each row As DataGridViewRow In dgvStaff.Rows
            Dim staffId As String = If(row.Cells("EmployeeID").Value?.ToString().ToLower(), "")
            Dim staffFName As String = If(row.Cells("EmployeeFName").Value?.ToString().ToLower(), "")
            Dim staffLName As String = If(row.Cells("EmployeeLName").Value?.ToString().ToLower(), "")


            row.Visible = staffId.Contains(keyword) OrElse staffFName.Contains(keyword) OrElse staffLName.Contains(keyword)
        Next
    End Sub

    ' Navigasi Sidebar
    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        PageControl.OpenNewPage(Dashboard)
    End Sub

    Private Sub btnJob_Click(sender As Object, e As EventArgs) Handles btnJob.Click
        PageControl.OpenNewPage(JobPanel)
    End Sub

    Private Sub btnStock_Click(sender As Object, e As EventArgs) Handles btnStock.Click
        PageControl.OpenNewPage(InventoryPanel)
    End Sub

    Private Sub btnFinance_Click(sender As Object, e As EventArgs) Handles brnFinanceReport.Click
        PageControl.OpenNewPage(FinanceReportPanel)
    End Sub
    ' this is us bro :/
    'Private Sub btnWorkTracker_Click(sender As Object, e As EventArgs) Handles btnWorkTracker.Click
    '    Dim wt As New WorkTrackerPanel()
    '    wt.Show()
    '    Me.Hide()

    'End Sub

    Private Sub btnEditStaff_Click(sender As Object, e As EventArgs) Handles btnEditStaff.Click

    End Sub

    Private Sub btnNewStaff_Click(sender As Object, e As EventArgs) Handles btnNewStaff.Click
        Dim frm As New NewStaffPanel()
        If frm.ShowDialog() = DialogResult.OK Then
            dgvStaff.Rows.Add(frm.NewStaffID, frm.NewStaffName, frm.NewDepartment, frm.NewKPI, frm.NewStatus)
            ApplyStatusColors()
            dgvStaff.ClearSelection()
        End If
    End Sub

    Private Sub btnEditStaff_Click(sender As Object, e As EventArgs) Handles btnEditStaff.Click
        ' Pastikan pengguna sudah pilih satu baris staf
        If dgvStaff.SelectedRows.Count = 0 Then
            MessageBox.Show("Sila pilih staf yang ingin dikemaskini terlebih dahulu.", "Tiada Pilihan", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim selectedRow As DataGridViewRow = dgvStaff.SelectedRows(0)

        Dim frm As New NewStaffPanel()
        frm.IsEditMode = True
        frm.NewStaffID = If(selectedRow.Cells("colStaffID").Value?.ToString(), "")
        frm.NewStaffName = If(selectedRow.Cells("colStaffName").Value?.ToString(), "")
        frm.NewDepartment = If(selectedRow.Cells("colDepartment").Value?.ToString(), "")
        frm.NewKPI = If(selectedRow.Cells("colKPI").Value?.ToString(), "")
        frm.NewStatus = If(selectedRow.Cells("colStatus").Value?.ToString(), "")

        If frm.ShowDialog() = DialogResult.OK Then
            selectedRow.Cells("colStaffID").Value = frm.NewStaffID
            selectedRow.Cells("colStaffName").Value = frm.NewStaffName
            selectedRow.Cells("colDepartment").Value = frm.NewDepartment
            selectedRow.Cells("colKPI").Value = frm.NewKPI
            selectedRow.Cells("colStatus").Value = frm.NewStatus

            ApplyStatusColors()
            dgvStaff.ClearSelection()
        End If
    End Sub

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