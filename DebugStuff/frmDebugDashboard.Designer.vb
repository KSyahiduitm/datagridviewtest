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
        Panel1 = New Panel()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblWorkCountLastWeek
        ' 
        lblWorkCountLastWeek.AutoSize = True
        lblWorkCountLastWeek.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblWorkCountLastWeek.Location = New Point(3, 19)
        lblWorkCountLastWeek.Name = "lblWorkCountLastWeek"
        lblWorkCountLastWeek.Size = New Size(177, 17)
        lblWorkCountLastWeek.TabIndex = 0
        lblWorkCountLastWeek.Text = "Number Of Jobs This Week"
        lblWorkCountLastWeek.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblDistinctAccLedgerCount
        ' 
        lblDistinctAccLedgerCount.AutoSize = True
        lblDistinctAccLedgerCount.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblDistinctAccLedgerCount.Location = New Point(186, 19)
        lblDistinctAccLedgerCount.Name = "lblDistinctAccLedgerCount"
        lblDistinctAccLedgerCount.Size = New Size(162, 17)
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
        ' Panel1
        ' 
        Panel1.Controls.Add(lblWorkCountLastWeek)
        Panel1.Controls.Add(lblDistinctAccLedgerCount)
        Panel1.Location = New Point(130, 71)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(530, 259)
        Panel1.TabIndex = 3
        ' 
        ' frmDebugDashboard
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Panel1)
        Controls.Add(btnGoToDebugMenu)
        Name = "frmDebugDashboard"
        Text = "frmDashboard"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblWorkCountLastWeek As Label
    Friend WithEvents lblDistinctAccLedgerCount As Label
    Friend WithEvents btnGoToDebugMenu As Button
    Friend WithEvents Panel1 As Panel
End Class
