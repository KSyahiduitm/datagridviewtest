Imports MultipageTest.DynamicDGVModule

Public Class frmAccountLedger
    Private Sub frmAccountLedger_Load() Handles Me.Load
        Dim accList As List(Of String) = DatabaseManager.GetVectorColumn("AccountName", "AccountLedger", "1=1")

        cmbAccountList.DataSource = accList
        cmbAccountList.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        cmbAccountList.AutoCompleteSource = AutoCompleteSource.ListItems

    End Sub

    Private _searchConfig As SearchConfig

    Private Sub cmbAccountList_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbAccountList.SelectedValueChanged
        Dim accountName As String = cmbAccountList.SelectedValue

        Dim accCode As List(Of String) = DatabaseManager.GetVectorColumn("AccountCode", "AccountLedger", $"AccountName = '{accountName}'")
        MessageBox.Show($"AccountName: {accountName}, AccountCode: {accCode.Capacity}", "Bruh")

        _searchConfig = New SearchConfig With {
            .TableName = "AccountEntry",
            .DefaultPlaceholder = txtSearch.PlaceholderText,
            .AllowedHeaders = New List(Of (Id As String, Name As String)) From {
                ("Folio", "Folio"),
                ("EntryDate", "Date"),
                ("Particular", "Particular"),
                ("Amount", "Amount")
            },
            .SearchableColumns = New List(Of (Id As String, Name As String)) From {
                ("Folio", "Folio"),
                ("EntryDate", "Date"),
                ("Particular", "Particular"),
                ("Amount", "Amount")
            },
            .DateColumns = New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
                Nothing
            },
            .BaseWhereCondition = $"Sides = 'Debit' AND AccountCode = '{accCode.ElementAt(0)}'"
        }
        DynamicDGVModule.InitializeSearch(_searchConfig, dgvDebit, cmbOption, txtSearch)
        dgvDebit.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        dgvDebit.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

        _searchConfig = New SearchConfig With {
            .TableName = "AccountEntry",
            .DefaultPlaceholder = txtSearch.PlaceholderText,
            .AllowedHeaders = New List(Of (Id As String, Name As String)) From {
                ("Folio", "Folio"),
                ("EntryDate", "Date"),
                ("Particular", "Particular"),
                ("Amount", "Amount")
            },
            .SearchableColumns = New List(Of (Id As String, Name As String)) From {
                ("Folio", "Folio"),
                ("EntryDate", "Date"),
                ("Particular", "Particular"),
                ("Amount", "Amount")
            },
            .DateColumns = New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
                Nothing
            },
            .BaseWhereCondition = $"Sides = 'Credit' AND AccountCode = '{accCode.ElementAt(0)}'"
        }
        DynamicDGVModule.InitializeSearch(_searchConfig, dgvCredit, cmbOption, txtSearch)
        dgvCredit.AutoResizeColumns()
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged

    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click

    End Sub

    Private Sub btnGoBack_Click(sender As Object, e As EventArgs) Handles btnGoBack.Click
        PageControl.GoBack()
    End Sub
End Class