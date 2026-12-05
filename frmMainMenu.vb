Public Class frmMainMenu
    Private Sub btnGoToAccounting_Click(sender As Object, e As EventArgs) Handles btnGoToAccounting.Click
        PageControl.OpenNewPage(frmAccounting)
    End Sub

    Private Sub btnEmployee_Click(sender As Object, e As EventArgs) Handles btnEmployee.Click
        PageControl.OpenNewPage(frmEmployee)
    End Sub
End Class