<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDebugDashboard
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
        lblWorkCountLastWeek = New Label()
        lblDistinctAccLedgerCount = New Label()
        btnGoToDebugMenu = New Button()
        SuspendLayout()
        ' 
        ' lblWorkCountLastWeek
        ' 
        lblWorkCountLastWeek.AutoSize = True
        lblWorkCountLastWeek.Font = New Font("Segoe UI", 18F)
        lblWorkCountLastWeek.Location = New Point(12, 9)
        lblWorkCountLastWeek.Name = "lblWorkCountLastWeek"
        lblWorkCountLastWeek.Size = New Size(305, 32)
        lblWorkCountLastWeek.TabIndex = 0
        lblWorkCountLastWeek.Text = "Number Of Jobs This Week"
        lblWorkCountLastWeek.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblDistinctAccLedgerCount
        ' 
        lblDistinctAccLedgerCount.AutoSize = True
        lblDistinctAccLedgerCount.Font = New Font("Segoe UI", 18F)
        lblDistinctAccLedgerCount.Location = New Point(323, 9)
        lblDistinctAccLedgerCount.Name = "lblDistinctAccLedgerCount"
        lblDistinctAccLedgerCount.Size = New Size(278, 32)
        lblDistinctAccLedgerCount.TabIndex = 1
        lblDistinctAccLedgerCount.Text = "Distinct Account Ledgers"
        lblDistinctAccLedgerCount.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnGoToDebugMenu
        ' 
        btnGoToDebugMenu.Location = New Point(12, 415)
        btnGoToDebugMenu.Name = "btnGoToDebugMenu"
        btnGoToDebugMenu.Size = New Size(94, 23)
        btnGoToDebugMenu.TabIndex = 2
        btnGoToDebugMenu.Text = "Go to debug"
        btnGoToDebugMenu.UseVisualStyleBackColor = True
        ' 
        ' frmDebugDashboard
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnGoToDebugMenu)
        Controls.Add(lblDistinctAccLedgerCount)
        Controls.Add(lblWorkCountLastWeek)
        Name = "frmDebugDashboard"
        Text = "frmDashboard"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblWorkCountLastWeek As Label
    Friend WithEvents lblDistinctAccLedgerCount As Label
    Friend WithEvents btnGoToDebugMenu As Button
End Class
