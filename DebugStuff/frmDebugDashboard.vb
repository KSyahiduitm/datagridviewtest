Imports System.Runtime.InteropServices.JavaScript.JSType

Public Class frmDebugDashboard
    Private Sub frmDebugDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim calendar As String = DashboardQueryTemplate.LastSevenDay("StartDate")
        Dim condition As String = $" {calendar} AND Status = 'Completed' "

        lblWorkCountLastWeek.Text = "Number Of Completed Jobs This Week" & System.Environment.NewLine & DatabaseManager.GetAggregateData("Job", "COUNT", "JobId", condition)

        lblDistinctAccLedgerCount.Text = "Number Of Accounts" & System.Environment.NewLine & DatabaseManager.GetAggregateData("AccountLedger", "COUNT", "AccountName", "1=1")

    End Sub

    Private Sub lblWorkCountLastWeek_Click(sender As Object, e As EventArgs) Handles lblWorkCountLastWeek.Click

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblDistinctAccLedgerCount.Click

    End Sub

    Private Sub btnGoBack_Click(sender As Object, e As EventArgs) Handles btnGoBack.Click
        PageControl.GoBack()
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub
End Class