Public Class JobPanel
    Private Sub JobPanel_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Style the table header
        dgvJobs.EnableHeadersVisualStyles = False
        dgvJobs.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(224, 224, 224)
        dgvJobs.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgvJobs.ColumnHeadersHeight = 40
        dgvJobs.RowTemplate.Height = 38

        ' Add sample rows
        dgvJobs.Rows.Add("JB-0123", "Customer Name", "Regular Servicing", "In Progress")
        dgvJobs.Rows.Add("JB-0122", "Customer Name", "Change Brakes", "Waiting For The Part")
        dgvJobs.Rows.Add("JB-0121", "Customer Name", "Change Oil", "Done")
        dgvJobs.Rows.Add("JB-0120", "Customer Name", "Repair Engine", "Late")

        ApplyStatusColors()
        dgvJobs.ClearSelection()
    End Sub

    Private Sub ApplyStatusColors()
        For Each row As DataGridViewRow In dgvJobs.Rows
            Dim status As String = If(row.Cells("colStatus").Value?.ToString(), "")
            Dim cell = row.Cells("colStatus").Style

            If status = "In Progress" Then
                cell.BackColor = Color.FromArgb(255, 226, 122) ' Yellow
                cell.ForeColor = Color.Black
            ElseIf status = "Waiting For The Part" Then
                cell.BackColor = Color.FromArgb(217, 217, 217) ' Light Gray
                cell.ForeColor = Color.Black
            ElseIf status = "Done" Then
                cell.BackColor = Color.White
                cell.ForeColor = Color.Black
            ElseIf status = "Late" Then
                cell.BackColor = Color.Red
                cell.ForeColor = Color.Black
            End If
        Next
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Dim keyword As String = txtSearch.Text.Trim().ToLower()

        For Each row As DataGridViewRow In dgvJobs.Rows
            Dim noJob As String = If(row.Cells("colNoJob").Value?.ToString().ToLower(), "")
            Dim customer As String = If(row.Cells("colCustomer").Value?.ToString().ToLower(), "")
            Dim work As String = If(row.Cells("colWorkToDo").Value?.ToString().ToLower(), "")

            row.Visible = noJob.Contains(keyword) OrElse customer.Contains(keyword) OrElse work.Contains(keyword)
        Next
    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        PageControl.OpenNewPage(Dashboard)
        Me.Hide()
    End Sub

    Private Sub btnJob_Click(sender As Object, e As EventArgs) Handles btnJob.Click
        Dim job As New JobPanel()
        job.Show()
        Me.Hide()
    End Sub

    Private Sub btnNewJob_Click_1(sender As Object, e As EventArgs) Handles btnNewJob.Click
        Dim newJob As New NewJobPanel()
        newJob.Show()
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

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim result As DialogResult = MessageBox.Show(
        "Adakah anda pasti mahu log keluar?",
        "Pengesahan Log Keluar",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    )

        If result = DialogResult.Yes Then
            ' Buka semula form login (tukar LoginForm ikut nama sebenar form login anda)
            Dim login As New LoginForm()
            login.Show()

            ' Tutup semua form lain yang masih terbuka/tersembunyi kecuali LoginForm
            For i As Integer = Application.OpenForms.Count - 1 To 0 Step -1
                Dim frm As Form = Application.OpenForms(i)
                If frm IsNot login Then
                    frm.Hide()
                End If
            Next
        End If
    End Sub
End Class
