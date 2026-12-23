Imports System.Runtime.InteropServices.JavaScript.JSType

Public Class frmDebugDashboard
    Private Sub frmDebugDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim calendar As String = DashboardQueryTemplate.LastSevenDay("StartDate")
        Dim query As String = $" {calendar} AND Status = 'Completed' "
        lblWorkCountLastWeek.Text = "Number Of Completed Jobs This Week" & System.Environment.NewLine & DatabaseManager.GetAggregateData("Job", "COUNT", "JobId", query)
    End Sub

    Private Sub lblWorkCountLastWeek_Click(sender As Object, e As EventArgs) Handles lblWorkCountLastWeek.Click

    End Sub
End Class