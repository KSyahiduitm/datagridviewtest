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

    Private Sub btnNewStaff_Click(sender As Object, e As EventArgs) Handles btnNewStaff.Click
        Dim frm As New NewStaffPanel()
        If frm.ShowDialog() = DialogResult.OK Then
            dgvStaff.Rows.Add(frm.NewStaffID, frm.NewStaffName, frm.NewDepartment, frm.NewKPI, frm.NewStatus)
            ApplyStatusColors()
            dgvStaff.ClearSelection()
        End If
    End Sub

    Private Sub btnEditStaff_Click(sender As Object, e As EventArgs) Handles btnEditStaff.Click
        ' Pastikan pengguna sudah pilih satu baris staf
        If dgvStaff.SelectedRows.Count = 0 Then
            MessageBox.Show("Sila pilih staf yang ingin dikemaskini terlebih dahulu.", "Tiada Pilihan", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim selectedRow As DataGridViewRow = dgvStaff.SelectedRows(0)

        Dim frm As New NewStaffPanel()
        frm.IsEditMode = True
        frm.NewStaffID = If(selectedRow.Cells("colStaffID").Value?.ToString(), "")
        frm.NewStaffName = If(selectedRow.Cells("colStaffName").Value?.ToString(), "")
        frm.NewDepartment = If(selectedRow.Cells("colDepartment").Value?.ToString(), "")
        frm.NewKPI = If(selectedRow.Cells("colKPI").Value?.ToString(), "")
        frm.NewStatus = If(selectedRow.Cells("colStatus").Value?.ToString(), "")

        If frm.ShowDialog() = DialogResult.OK Then
            selectedRow.Cells("colStaffID").Value = frm.NewStaffID
            selectedRow.Cells("colStaffName").Value = frm.NewStaffName
            selectedRow.Cells("colDepartment").Value = frm.NewDepartment
            selectedRow.Cells("colKPI").Value = frm.NewKPI
            selectedRow.Cells("colStatus").Value = frm.NewStatus

            ApplyStatusColors()
            dgvStaff.ClearSelection()
        End If
    End Sub
End Class