<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDebugMenu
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
        Button1 = New Button()
        lblDebug = New Label()
        Panel1 = New Panel()
        lstEntities = New ListBox()
        btnDeleteEverything = New Button()
        btnLoadData = New Button()
        btnGoToDebugMenu = New Button()
        btnGoToDebugDashboard = New Button()
        btnGoToAccountingProto = New Button()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(32, 59)
        Button1.Name = "Button1"
        Button1.Size = New Size(75, 23)
        Button1.TabIndex = 2
        Button1.Text = "See data"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' lblDebug
        ' 
        lblDebug.AutoSize = True
        lblDebug.Location = New Point(3, 8)
        lblDebug.Name = "lblDebug"
        lblDebug.Size = New Size(41, 15)
        lblDebug.TabIndex = 4
        lblDebug.Text = "Label1"
        ' 
        ' Panel1
        ' 
        Panel1.AutoScroll = True
        Panel1.Controls.Add(lblDebug)
        Panel1.Location = New Point(138, 30)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(650, 408)
        Panel1.TabIndex = 5
        ' 
        ' lstEntities
        ' 
        lstEntities.FormattingEnabled = True
        lstEntities.Items.AddRange(New Object() {"Bruh"})
        lstEntities.Location = New Point(12, 88)
        lstEntities.Name = "lstEntities"
        lstEntities.Size = New Size(120, 94)
        lstEntities.TabIndex = 6
        ' 
        ' btnDeleteEverything
        ' 
        btnDeleteEverything.BackColor = Color.LightCoral
        btnDeleteEverything.ForeColor = Color.Navy
        btnDeleteEverything.Location = New Point(12, 335)
        btnDeleteEverything.Name = "btnDeleteEverything"
        btnDeleteEverything.Size = New Size(100, 47)
        btnDeleteEverything.TabIndex = 7
        btnDeleteEverything.Text = "DELETE EVERYTHING"
        btnDeleteEverything.UseVisualStyleBackColor = False
        ' 
        ' btnLoadData
        ' 
        btnLoadData.Location = New Point(32, 30)
        btnLoadData.Name = "btnLoadData"
        btnLoadData.Size = New Size(75, 23)
        btnLoadData.TabIndex = 8
        btnLoadData.Text = "Load Data"
        btnLoadData.UseVisualStyleBackColor = True
        ' 
        ' btnGoToDebugMenu
        ' 
        btnGoToDebugMenu.Location = New Point(12, 188)
        btnGoToDebugMenu.Name = "btnGoToDebugMenu"
        btnGoToDebugMenu.Size = New Size(94, 43)
        btnGoToDebugMenu.TabIndex = 9
        btnGoToDebugMenu.Text = "Go to debug dgv"
        btnGoToDebugMenu.UseVisualStyleBackColor = True
        ' 
        ' btnGoToDebugDashboard
        ' 
        btnGoToDebugDashboard.Location = New Point(12, 237)
        btnGoToDebugDashboard.Name = "btnGoToDebugDashboard"
        btnGoToDebugDashboard.Size = New Size(94, 43)
        btnGoToDebugDashboard.TabIndex = 10
        btnGoToDebugDashboard.Text = "Go to debug dashboard"
        btnGoToDebugDashboard.UseVisualStyleBackColor = True
        ' 
        ' btnGoToAccountingProto
        ' 
        btnGoToAccountingProto.Location = New Point(12, 286)
        btnGoToAccountingProto.Name = "btnGoToAccountingProto"
        btnGoToAccountingProto.Size = New Size(94, 43)
        btnGoToAccountingProto.TabIndex = 11
        btnGoToAccountingProto.Text = "Go to debug accounting"
        btnGoToAccountingProto.UseVisualStyleBackColor = True
        ' 
        ' frmDebugMenu
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnGoToAccountingProto)
        Controls.Add(btnGoToDebugDashboard)
        Controls.Add(btnGoToDebugMenu)
        Controls.Add(btnLoadData)
        Controls.Add(btnDeleteEverything)
        Controls.Add(lstEntities)
        Controls.Add(Panel1)
        Controls.Add(Button1)
        Name = "frmDebugMenu"
        Text = "DebugMenu"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Button1 As Button
    Friend WithEvents lblDebug As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents lstEntities As ListBox
    Friend WithEvents btnDeleteEverything As Button
    Friend WithEvents btnLoadData As Button
    Friend WithEvents btnGoToDebugMenu As Button
    Friend WithEvents btnGoToDebugDashboard As Button
    Friend WithEvents btnGoToAccountingProto As Button
End Class
