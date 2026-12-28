Public Class frmAccountLedger
    Private Sub frmAccountLedger_Load() Handles Me.Load
        Dim accList As List(Of String) = DatabaseManager.GetVectorColumn("AccountName", "AccountLedger", "1=1")

        cmbAccountList.DataSource = accList
        cmbAccountList.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        cmbAccountList.AutoCompleteSource = AutoCompleteSource.ListItems

    End Sub
End Class