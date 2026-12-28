Public Class frmDebugDGV

    Private _searchConfig As SearchConfig

    Private Sub DebugDGV_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _searchConfig = New SearchConfig With {
            .TableName = "Employee",
            .DefaultPlaceholder = txtSearch.PlaceholderText,
            .AllowedHeaders = New List(Of (Id As String, Name As String)) From {
                ("EmployeeRole", "Role"),
                ("EmployeeDepartment", "Department"),
                ("EmployeeDOB", "Date of Birth"),
                ("EmployeeLName", "Last Name"),
                ("EmployeeFName", "First Name"),
                ("EmployeeKPI", "KPI"),
                ("EmployeePhone", "Phone"),
                ("EmployeeEmail", "Email"),
                ("EmployeeAddress", "Address"),
                ("EmployeeID", "ID"),
                ("EmployeeIC", "IC"),
                ("EmployeeStartDate", "Start Date")
            },
            .SearchableColumns = New List(Of (Id As String, Name As String)) From {
                ("EmployeeRole", "Role"),
                ("EmployeeDepartment", "Department"),
                ("EmployeeDOB", "Date of Birth"),
                ("EmployeeLName", "Last Name"),
                ("EmployeeFName", "First Name"),
                ("EmployeePhone", "Phone"),
                ("EmployeeEmail", "Email"),
                ("EmployeeAddress", "Address"),
                ("EmployeeID", "ID"),
                ("EmployeeIC", "IC"),
                ("EmployeeStartDate", "Start Date"),
                ("EmployeeStatus", "Status")
            },
            .DateColumns = New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
                "Start Date",
                "Date of Birth"
            }
        }

        DynamicDGVModule.InitializeSearch(_searchConfig, dgvDebug, cbxParameter, txtSearch)
    End Sub

    Private Sub cbxParameter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxParameter.SelectedIndexChanged
        DynamicDGVModule.UpdateSearchPlaceholder(_searchConfig, cbxParameter, txtSearch)
    End Sub

    Private Sub btnStartSearch_Click(sender As Object, e As EventArgs) Handles btnStartSearch.Click
        DynamicDGVModule.ExecuteSearch(_searchConfig, cbxParameter, txtSearch, dgvDebug)
    End Sub

    Private Sub btnGoToDebugMenu_Click(sender As Object, e As EventArgs) Handles btnGoToDebugMenu.Click
        PageControl.OpenNewPage(frmDebugMenu)
    End Sub

    Private Sub btnGoBack_Click(sender As Object, e As EventArgs) Handles btnGoBack.Click
        PageControl.GoBack()
    End Sub

End Class