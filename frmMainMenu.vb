Public Class frmMainMenu
    Private Sub btnEmployee_Click(sender As Object, e As EventArgs) Handles btnEmployee.Click
        PageControl.OpenNewPage(frmEmployee)
    End Sub

    Private Sub Loaded() Handles Me.Load
        PageControl.OnLoad(Me)
    End Sub

    Private Sub btnAccountingPage_Click(sender As Object, e As EventArgs) Handles btnAccountingPage.Click
        PageControl.OpenNewPage(frmAccounting)
    End Sub
End Class