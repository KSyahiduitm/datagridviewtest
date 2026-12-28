<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAccountLedger
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        cmbAccountList = New ComboBox()
        btnGoBack = New Button()
        SuspendLayout()
        ' 
        ' cmbAccountList
        ' 
        cmbAccountList.AutoCompleteMode = AutoCompleteMode.Suggest
        cmbAccountList.FormattingEnabled = True
        cmbAccountList.Location = New Point(144, 454)
        cmbAccountList.Name = "cmbAccountList"
        cmbAccountList.Size = New Size(164, 23)
        cmbAccountList.TabIndex = 0
        ' 
        ' btnGoBack
        ' 
        btnGoBack.Location = New Point(12, 661)
        btnGoBack.Name = "btnGoBack"
        btnGoBack.Size = New Size(75, 23)
        btnGoBack.TabIndex = 5
        btnGoBack.Text = "Back"
        btnGoBack.UseVisualStyleBackColor = True
        ' 
        ' frmAccountLedger
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1049, 696)
        Controls.Add(btnGoBack)
        Controls.Add(cmbAccountList)
        Name = "frmAccountLedger"
        Text = "frmAccountLedger"
        ResumeLayout(False)
    End Sub

    Friend WithEvents cmbAccountList As ComboBox
    Friend WithEvents btnGoBack As Button
End Class
