Imports Microsoft.Data.SqlClient

Public Class NewItemsPanel
    Public IsEditMode As Boolean = False
    Public ItemID As String

    Private Sub NewItemsPanel_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        nudQuantity.Maximum = Integer.MaxValue
        txtPartID.ReadOnly = True

        If IsEditMode Then
            Text = "Edit Item"
            lblNewItems.Text = "Edit Item"
            GroupBox1.Text = "Edit Item Form"
            btnSaveJobs.Text = "Update Item"

            Dim columns As String() = {"PartId", "PartName", "PartDescription", "PartQuantity", "PartCostUnit", "PartPriceUnit"}
            Dim row = DatabaseManager.GetSingularRowData("Inventory", columns, $"PartId = '{ItemID.Replace("'", "''")}'")
            If row Is Nothing OrElse row.Count = 0 Then
                MessageBox.Show("The selected item could not be found.", "Item Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error)
                DialogResult = DialogResult.Cancel
                Close()
                Return
            End If

            Dim data As Dictionary(Of String, String) = row.ToDictionary(Function(item) item.column, Function(item) item.value, StringComparer.OrdinalIgnoreCase)
            txtPartID.Text = data("PartId")
            txtPartName.Text = data("PartName")
            txtDescription.Text = data("PartDescription")
            nudQuantity.Value = Decimal.Parse(data("PartQuantity"), Globalization.CultureInfo.InvariantCulture)
            txtCostUnit.Text = data("PartCostUnit")
            txtPriceUnit.Text = data("PartPriceUnit")
        Else
            Text = "New Item"
            lblNewItems.Text = "New Item"
            btnSaveJobs.Text = "Save Item"
            ItemID = DatabaseManager.GenerateNextPK("Inventory", "PartId", "PRT", 3)
            txtPartID.Text = ItemID
        End If
    End Sub

    Private Sub btnSaveJobs_Click(sender As Object, e As EventArgs) Handles btnSaveJobs.Click
        Dim cost As Decimal
        Dim price As Decimal
        If String.IsNullOrWhiteSpace(txtPartName.Text) OrElse
           Not Decimal.TryParse(txtCostUnit.Text.Trim(), Globalization.NumberStyles.Number, Globalization.CultureInfo.CurrentCulture, cost) OrElse
           Not Decimal.TryParse(txtPriceUnit.Text.Trim(), Globalization.NumberStyles.Number, Globalization.CultureInfo.CurrentCulture, price) OrElse
           cost < 0 OrElse price < 0 Then
            MessageBox.Show("Enter an item name and valid non-negative cost and selling price.", "Incomplete Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ItemID = txtPartID.Text.Trim()
        Dim itemValues As New List(Of (column As String, value As String)) From {
            ("PartName", txtPartName.Text.Trim()),
            ("PartDescription", If(String.IsNullOrWhiteSpace(txtDescription.Text), Nothing, txtDescription.Text.Trim())),
            ("PartQuantity", Decimal.ToInt32(nudQuantity.Value).ToString(Globalization.CultureInfo.InvariantCulture)),
            ("PartCostUnit", cost.ToString(Globalization.CultureInfo.InvariantCulture)),
            ("PartPriceUnit", price.ToString(Globalization.CultureInfo.InvariantCulture))
        }

        Try
            If IsEditMode Then
                DatabaseManager.UpdateData("Inventory", itemValues, "PartId", ItemID)
            Else
                itemValues.Insert(0, ("PartId", ItemID))
                DatabaseManager.InsertData("Inventory", itemValues)
            End If
        Catch ex As SqlException
            MessageBox.Show("Unable to save item information: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        Catch ex As InvalidOperationException
            MessageBox.Show("Unable to save item information: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

        MessageBox.Show(If(IsEditMode, "Item information updated successfully!", "Item added successfully!"), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        DialogResult = DialogResult.OK
        Close()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub
End Class
