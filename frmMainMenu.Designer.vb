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
        btnEmployee = New Button()
        btnAccountingPage = New Button()
        SuspendLayout()
        ' 
        ' btnEmployee
        ' 
        btnEmployee.Location = New Point(587, 205)
        btnEmployee.Name = "btnEmployee"
        btnEmployee.Size = New Size(79, 60)
        btnEmployee.TabIndex = 0
        btnEmployee.Text = "Go To Employee Tab"
        btnEmployee.UseVisualStyleBackColor = True
        ' 
        ' btnAccountingPage
        ' 
        btnAccountingPage.Location = New Point(361, 195)
        btnAccountingPage.Name = "btnAccountingPage"
        btnAccountingPage.Size = New Size(79, 60)
        btnAccountingPage.TabIndex = 1
        btnAccountingPage.Text = "Go To Accounting Ledger"
        btnAccountingPage.UseVisualStyleBackColor = True
        ' 
        ' frmMainMenu
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnAccountingPage)
        Controls.Add(btnEmployee)
        Name = "frmMainMenu"
        Text = "frmMainMenu"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnEmployee As Button
    Friend WithEvents btnAccountingPage As Button
End Class
