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
        Dim dash As New Dashboard()
        dash.Show()
        Me.Hide()
    End Sub

    Private Sub btnJob_Click(sender As Object, e As EventArgs) Handles btnJob.Click
        Dim job As New JobPanel()
        job.Show()
        Me.Hide()
    End Sub

    Private Sub btnStock_Click(sender As Object, e As EventArgs) Handles btnStock.Click
        Dim inv As New InventoryPanel()
        inv.Show()
        Me.Hide()
    End Sub

    Private Sub btnFinance_Click(sender As Object, e As EventArgs) Handles brnFinanceReport.Click
        Dim fin As New FinanceReportPanel()
        fin.Show()
        Me.Hide()
    End Sub

    Private Sub btnWorkTracker_Click(sender As Object, e As EventArgs) Handles btnWorkTracker.Click
        Dim wt As New WorkTrackerPanel()
        wt.Show()
        Me.Hide()
    End Sub

    Private Sub btnEditStaff_Click(sender As Object, e As EventArgs) Handles btnEditStaff.Click

    End Sub

    Private Sub dgvStaff_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvStaff.CellContentClick

    End Sub
End Class