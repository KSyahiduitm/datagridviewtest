Public Class frmAccounting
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

        Dim newEntry As New AccountingLineEntry With {
            .decAmount = amount,
            .strAmount = "RM " & txtAmount.Text,
            .dtDate = Date.Today(),
            .strDate = Date.Today().ToString("yyyyMMdd"),
            .strFolio = folio,
            .strParticulars = txtParticulars.Text
            }

        Dim newDrawable As DrawableALE = New DrawableALE(newEntry)
        newEntry.drawable = newDrawable

        ' insertion to internal state
        'DataManagerCore.newEntryAndVerify(newEntry)

        UpdateFolioLabel()
    End Sub

    Public count As Integer = 0 ' keep it zero because this will update by Loaded()

    Private Sub Loaded() Handles Me.Load
        dgvLedger.AutoGenerateColumns = False
        'loadDataFromCSV()
        dgvLedger.Columns("HeaderAmount").DataPropertyName = NameOf(DrawableALE.strAmount)
        'dgvLedger.DataSource = DataManagerCore.drawableEntry
        UpdateFolioLabel()
    End Sub

    Private Sub UpdateFolioLabel()
        count += 1
        Dim folio As String = Date.Today().ToString("yyyyMMdd") & count.ToString()
        lblFolioOutput.Text = folio
    End Sub

    Public Sub DrawDGVLedger(ByRef drawables As List(Of DrawableALE))

    End Sub

    Dim lastSearchTerm As String
    Dim lastCategory As String
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        ' avoid unnecessary 
        If txtSearch.Text <> lastSearchTerm Or lastCategory <> lstCategory.SelectedItem Then
            lastSearchTerm = txtSearch.Text
            lastCategory = lstCategory.SelectedItem
            'DataManagerCore.updateUserSearchCriteria(lastCategory, lastSearchTerm)
            'DataManagerCore.updateDrawableEntry()
        End If
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        PageControl.GoBack()
    End Sub
End Class
