Imports System.Globalization
Imports System.Net.Http
Imports Microsoft.Data
Imports Microsoft.Data.SqlClient

Public Class frmDebugDGV
    Private Sub btnGoToDebugMenu_Click(sender As Object, e As EventArgs) Handles btnGoToDebugMenu.Click
        PageControl.OpenNewPage(frmDebugMenu)
    End Sub

    Dim ConnStr As String = DbDebugSetup.ConnStr
    Dim allowedHeader As New List(Of (Id As String, Name As String)) From
        {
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
        }

    Dim allowedSearchColumn As New List(Of (Id As String, Name As String)) From
        {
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
        ("EmployeeStartDate", "Start Date")
        }
    '("EmployeeKPI", "KPI"),
    '"EmployeeKPI",
    Dim STR_DEFAULT_PLACEHOLDER As String = Nothing
    Private Sub DebugDGV_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        STR_DEFAULT_PLACEHOLDER = txtSearch.PlaceholderText
        DatabaseManager.LoadAllowedColumns("Employee", dgvDebug, allowedHeader)
        dgvDebug.AutoResizeColumns()

        ' Populate the combo box with the allowed search columns
        'cbxParameter.Text = String.Join(System.Environment.NewLine, allowedSearchColumn.Select(Function(c) c.Name))
        cbxParameter.Items.AddRange(allowedSearchColumn.Select(Function(c) c.Name).ToArray())
    End Sub
    Private Sub cbxParameter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxParameter.SelectedIndexChanged
        Dim selectedColumn As String = cbxParameter.SelectedItem?.ToString()
        If Not String.IsNullOrEmpty(selectedColumn) AndAlso selectedColumn = "Start Date" Or selectedColumn = "Date of Birth" Then
            txtSearch.Text = String.Empty
            txtSearch.PlaceholderText = "During and After (YYYY-MM-DD)"
        Else
            txtSearch.PlaceholderText = STR_DEFAULT_PLACEHOLDER
        End If
    End Sub

    Private Sub btnStartSearch_Click(sender As Object, e As EventArgs) Handles btnStartSearch.Click
        Dim searchColumn As String = cbxParameter.SelectedItem
        Dim searchValue As String = txtSearch.Text

        If (String.IsNullOrEmpty(searchColumn)) Then
            MessageBox.Show(searchColumn)
            MessageBox.Show("Please select a search column.")
            Return
        End If

        If (String.IsNullOrEmpty(searchValue)) Then
            MessageBox.Show("Please enter a search value.")
            Return
        End If

        ' the only values that need special treatments are start date, dob because we want to search after said date
        Dim passedColumn As String = allowedSearchColumn.FirstOrDefault(Function(c) String.Equals(c.Name, searchColumn, StringComparison.OrdinalIgnoreCase)).Id
        If searchColumn = "Start Date" Or searchColumn = "Date of Birth" Then
            ' Validate the date format
            Dim parsedDate As DateTime
            If Not DateTime.TryParse(searchValue, parsedDate) Then

            End If

            Dim formats As String() = {"yyyy", "yyyy-MM", "yyyy-MM-dd"}

            If Not DateTime.TryParseExact(searchValue, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, parsedDate) Then
                MessageBox.Show("Please enter a valid date in the format YYYY-MM-DD.")
                Return
            End If

            ' Format the date for SQL Server (YYYY-MM-DD)
            searchValue = parsedDate.ToString("yyyy-MM-dd")
            passedColumn = allowedSearchColumn.FirstOrDefault(Function(c) String.Equals(c.Name, searchColumn, StringComparison.OrdinalIgnoreCase)).Id

            DatabaseManager.SearchLoadContents("Employee", $"{passedColumn} >= '{searchValue}'", dgvDebug, allowedHeader)

            Return
        End If

        ' just use like and  %searchValue% for all other columns
        passedColumn = allowedSearchColumn.FirstOrDefault(Function(c) String.Equals(c.Name, searchColumn, StringComparison.OrdinalIgnoreCase)).Id
        DatabaseManager.SearchLoadContents("Employee", $"{passedColumn} LIKE '%{searchValue}%'", dgvDebug, allowedHeader)

    End Sub

    Private Sub btnGoBack_Click(sender As Object, e As EventArgs) Handles btnGoBack.Click
        PageControl.GoBack()
    End Sub
End Class