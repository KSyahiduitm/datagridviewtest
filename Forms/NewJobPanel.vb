Public Class NewJobPanel
    Private Sub btnSaveJobs_Click(sender As Object, e As EventArgs) Handles btnSaveJobs.Click
        ' Semak jika ruangan utama masih kosong
        If String.IsNullOrWhiteSpace(txtCustomerName.Text) OrElse String.IsNullOrWhiteSpace(txtNoPlat.Text) Then
            MessageBox.Show("Sila isi Customer Name dan No. plat terlebih dahulu.", "Maklumat Tidak Lengkap", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Contoh notifikasi berjaya (boleh sambung ke database kemudian)
        Dim msg As String = "Job berjaya disimpan!" & vbCrLf &
                            "Customer: " & txtCustomerName.Text & vbCrLf &
                            "No. Plat: " & txtNoPlat.Text

        MessageBox.Show(msg, "Berjaya", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Kosongkan semula semua TextBox
        ClearFields()
    End Sub

    Private Sub ClearFields()
        txtCustomerName.Clear()
        txtNoPlat.Clear()
        txtContact.Clear()
        txtVehicleInformation.Clear()
        txtFinalNotes.Clear()
        txtInitialReview.Clear()
        txtWhatHasBeenDone.Clear()
        txtCustomerName.Focus()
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