Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Dashboard
    Private Sub Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Style the table header
        dgvNewJobs.EnableHeadersVisualStyles = False
        dgvNewJobs.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(224, 224, 224)
        dgvNewJobs.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgvNewJobs.ColumnHeadersHeight = 40
        dgvNewJobs.RowTemplate.Height = 38

        ' Add sample rows
        dgvNewJobs.Rows.Add("JB-0123", "Customer Name", "In Progress")
        dgvNewJobs.Rows.Add("JB-0122", "Customer Name", "Waiting For The Part")
        dgvNewJobs.Rows.Add("JB-0121", "Customer Name", "Done")

        ' Color-code the Status column
        For Each row As DataGridViewRow In dgvNewJobs.Rows
            Dim status As String = If(row.Cells("colStatus").Value?.ToString(), "")
            If status = "In Progress" Then
                row.Cells("colStatus").Style.BackColor = Color.FromArgb(255, 226, 122)
            ElseIf status = "Waiting For The Part" Then
                row.Cells("colStatus").Style.BackColor = Color.FromArgb(217, 217, 217)
            ElseIf status = "Done" Then
                row.Cells("colStatus").Style.BackColor = Color.White
            End If
        Next

        dgvNewJobs.ClearSelection()
    End Sub

    Private Sub btnJob_Click(sender As Object, e As EventArgs) Handles btnJob.Click
        Dim job As New JobPanel()
        job.Show()
        Me.Hide()
    End Sub

    Private Sub btnNewJob_Click(sender As Object, e As EventArgs) Handles btnNewJob.Click
        Dim newJob As New NewJobPanel()
        newJob.Show()
        Me.Hide()
    End Sub

    Private Sub btnStock_Click(sender As Object, e As EventArgs) Handles btnStock.Click
        Dim inv As New InventoryPanel()
        inv.Show()
        Me.Hide()
    End Sub

    Private Sub btnFinanceReport_Click(sender As Object, e As EventArgs) Handles btnFinanceReport.Click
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