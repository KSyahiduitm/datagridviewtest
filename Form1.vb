Public Class Form1
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles LedgerDataGridView.CellContentClick

    End Sub

    Private Sub txtParticulars_TextChanged(sender As Object, e As EventArgs) Handles txtParticulars.TextChanged

    End Sub

    Private Sub btnEnterEntry_Click(sender As Object, e As EventArgs) Handles btnEnterEntry.Click
        Dim amount As Decimal = 0

        If Not Decimal.TryParse(txtAmount.Text, amount) Then
            MessageBox.Show("Unable to read amount as money", "Failure")
            Return
        End If

        If txtParticulars.Text = String.Empty Then
            MessageBox.Show("Conversion failed", "Failure")
            Return
        End If

        Dim folio As String = Date.Today().ToString("yyyyMMdd") & count.ToString()

        ' insertion
        LedgerDataGridView.Rows.Add(count.ToString(), Date.Today().ToString(), folio, txtParticulars.Text, amount.ToString())

        UpdateFolioLabel()
    End Sub

    Public count As Integer = 0 ' keep it zero because this will update by Loaded()

    Private Sub Loaded() Handles Me.Load
        UpdateFolioLabel()
    End Sub

    Private Sub UpdateFolioLabel()
        count += 1
        Dim folio As String = Date.Today().ToString("yyyyMMdd") & count.ToString()
        lblFolioOutput.Text = folio
    End Sub
End Class
