Public Class WorkTrackerPanel
    Private Sub WorkTrackerPanel_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Gaya header jadual
        dgvStaff.EnableHeadersVisualStyles = False
        dgvStaff.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(224, 224, 224)
        dgvStaff.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        dgvStaff.ColumnHeadersHeight = 40
        dgvStaff.RowTemplate.Height = 38

        ' Tambah data contoh
        dgvStaff.Rows.Add("IT-0090", "John Doe", "Finance", "20% Error Rate", "Intern")
        dgvStaff.Rows.Add("PT-0023", "Jane Doe", "Workshop", "20 Job/week", "Part-Time")
        dgvStaff.Rows.Add("FT-0300", "Fulan", "Workshop", "16 job/week", "Full Time")
        dgvStaff.Rows.Add("FT-3612", "Fulanah", "Inventory", "3% Error Rate", "Full Time")

        ApplyStatusColors()
        dgvStaff.ClearSelection()
    End Sub

    Private Sub ApplyStatusColors()
        For Each row As DataGridViewRow In dgvStaff.Rows
            Dim status As String = If(row.Cells("colStatus").Value?.ToString(), "")
            Dim cell = row.Cells("colStatus").Style

            If status = "Intern" Then
                cell.BackColor = Color.FromArgb(255, 226, 122) ' Kuning
                cell.ForeColor = Color.Black
            ElseIf status = "Part-Time" Then
                cell.BackColor = Color.FromArgb(217, 217, 217) ' Kelabu cair
                cell.ForeColor = Color.Black
            ElseIf status = "Full Time" Then
                cell.BackColor = Color.White
                cell.ForeColor = Color.Black
            End If
        Next
    End Sub

    ' Carian langsung ikut Nama atau Staff ID
    Private Sub txtSearchStaff_TextChanged(sender As Object, e As EventArgs) Handles txtSearchStaff.TextChanged
        Dim keyword As String = txtSearchStaff.Text.Trim().ToLower()

        For Each row As DataGridViewRow In dgvStaff.Rows
            Dim staffId As String = If(row.Cells("colStaffID").Value?.ToString().ToLower(), "")
            Dim staffName As String = If(row.Cells("colStaffName").Value?.ToString().ToLower(), "")

            row.Visible = staffId.Contains(keyword) OrElse staffName.Contains(keyword)
        Next
    End Sub

    ' Navigasi Sidebar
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

    Private Sub btnFinance_Click(sender As Object, e As EventArgs) Handles brnFinanceReport.Click
        Dim fin As New FinanceReportPanel()
        fin.Show()
        Me.Hide()
    End Sub

    Private Sub btnWorkTracker_Click(sender As Object, e As EventArgs) Handles btnWorkTracker.Click
        Dim wt As New WorkTrackerPanel()
        wt.Show()
        Me.Hide()
    End Sub

    Private Sub btnEditStaff_Click(sender As Object, e As EventArgs) Handles btnEditStaff.Click

    End Sub
End Class