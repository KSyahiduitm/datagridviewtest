<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMainMenu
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
        btnGoToAccounting = New Button()
        btnEmployee = New Button()
        SuspendLayout()
        ' 
        ' btnGoToAccounting
        ' 
        btnGoToAccounting.Location = New Point(456, 200)
        btnGoToAccounting.Name = "btnGoToAccounting"
        btnGoToAccounting.Size = New Size(128, 48)
        btnGoToAccounting.TabIndex = 0
        btnGoToAccounting.Text = "Accounting Ledger"
        btnGoToAccounting.UseVisualStyleBackColor = True
        ' 
        ' btnEmployee
        ' 
        btnEmployee.Location = New Point(248, 200)
        btnEmployee.Name = "btnEmployee"
        btnEmployee.Size = New Size(128, 48)
        btnEmployee.TabIndex = 1
        btnEmployee.Text = "Employee Tab"
        btnEmployee.UseVisualStyleBackColor = True
        ' 
        ' frmMainMenu
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnEmployee)
        Controls.Add(btnGoToAccounting)
        Name = "frmMainMenu"
        Text = "frmMainMenu"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnGoToAccounting As Button
    Friend WithEvents btnEmployee As Button
End Class
