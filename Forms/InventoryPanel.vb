Public Class InventoryPanel
    Private Sub InventoryPanel_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        dgvStock.EnableHeadersVisualStyles = False
        dgvStock.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(224, 224, 224)
        dgvStock.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgvStock.ColumnHeadersHeight = 40
        dgvStock.RowTemplate.Height = 38

        dgvStock.Rows.Add("Enjine Oil 1L", "RM 50.00", "3", "10", "Low Stock")
        dgvStock.Rows.Add("Oil Filter", "RM 15.00", "24", "8", "Sufficient Stock")
        dgvStock.Rows.Add("Front Brake Pads", "RM 350.00", "0", "4", "Out Of Stock")

        ApplyStatusColors()
        dgvStock.ClearSelection()
    End Sub

    Private Sub ApplyStatusColors()
        For Each row As DataGridViewRow In dgvStock.Rows
            Dim status As String = If(row.Cells("colStatus").Value?.ToString(), "")
            Dim cell = row.Cells("colStatus").Style

            If status = "Low Stock" Then
                cell.BackColor = Color.FromArgb(255, 226, 122) ' Kuning
                cell.ForeColor = Color.Black
            ElseIf status = "Sufficient Stock" Then
                cell.BackColor = Color.White
                cell.ForeColor = Color.Black
            ElseIf status = "Out Of Stock" Then
                cell.BackColor = Color.Red
                cell.ForeColor = Color.Black
            End If
        Next
    End Sub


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

    Private Sub brnFinanceReport_Click(sender As Object, e As EventArgs) Handles brnFinanceReport.Click
        Dim fin As New FinanceReportPanel()
        fin.Show()
        Me.Hide()
    End Sub

    Private Sub btnWorkTracker_Click(sender As Object, e As EventArgs) Handles btnWorkTracker.Click
        Dim wt As New WorkTrackerPanel()
        wt.Show()
        Me.Hide()
    End Sub
End Class


