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
        SuspendLayout()
        ' 
        ' lblWorkCountLastWeek
        ' 
        lblWorkCountLastWeek.AutoSize = True
        lblWorkCountLastWeek.Font = New Font("Segoe UI", 18F)
        lblWorkCountLastWeek.Location = New Point(319, 65)
        lblWorkCountLastWeek.Name = "lblWorkCountLastWeek"
        lblWorkCountLastWeek.Size = New Size(305, 32)
        lblWorkCountLastWeek.TabIndex = 0
        lblWorkCountLastWeek.Text = "Number Of Jobs This Week"
        lblWorkCountLastWeek.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' frmDebugDashboard
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(lblWorkCountLastWeek)
        Name = "frmDebugDashboard"
        Text = "frmDashboard"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblWorkCountLastWeek As Label
End Class
