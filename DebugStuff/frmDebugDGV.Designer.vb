<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDebugDGV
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
        components = New ComponentModel.Container()
        dgvDebug = New DataGridView()
        EmployeeBindingSource1 = New BindingSource(components)
        EmployeeBindingSource = New BindingSource(components)
        TableLayoutPanel1 = New TableLayoutPanel()
        btnGoToDebugMenu = New Button()
        CType(dgvDebug, ComponentModel.ISupportInitialize).BeginInit()
        CType(EmployeeBindingSource1, ComponentModel.ISupportInitialize).BeginInit()
        CType(EmployeeBindingSource, ComponentModel.ISupportInitialize).BeginInit()
        TableLayoutPanel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' dgvDebug
        ' 
        dgvDebug.AllowUserToAddRows = False
        dgvDebug.AllowUserToDeleteRows = False
        dgvDebug.AutoGenerateColumns = False
        dgvDebug.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvDebug.DataSource = EmployeeBindingSource1
        dgvDebug.Dock = DockStyle.Fill
        dgvDebug.Location = New Point(112, 143)
        dgvDebug.Name = "dgvDebug"
        dgvDebug.ReadOnly = True
        dgvDebug.Size = New Size(1054, 541)
        dgvDebug.TabIndex = 0
        ' 
        ' EmployeeBindingSource1
        ' 
        EmployeeBindingSource1.DataSource = GetType(Employee)
        ' 
        ' EmployeeBindingSource
        ' 
        EmployeeBindingSource.DataSource = GetType(Employee)
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 3
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 9.324208F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 90.67579F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 96F))
        TableLayoutPanel1.Controls.Add(btnGoToDebugMenu, 0, 2)
        TableLayoutPanel1.Controls.Add(dgvDebug, 1, 1)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 3
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 20.3784561F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 79.6215439F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 44F))
        TableLayoutPanel1.Size = New Size(1266, 732)
        TableLayoutPanel1.TabIndex = 1
        ' 
        ' btnGoToDebugMenu
        ' 
        btnGoToDebugMenu.Location = New Point(3, 690)
        btnGoToDebugMenu.Name = "btnGoToDebugMenu"
        btnGoToDebugMenu.Size = New Size(94, 23)
        btnGoToDebugMenu.TabIndex = 0
        btnGoToDebugMenu.Text = "Go to debug"
        btnGoToDebugMenu.UseVisualStyleBackColor = True
        ' 
        ' frmDebugDGV
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1266, 732)
        Controls.Add(TableLayoutPanel1)
        Name = "frmDebugDGV"
        Text = "DebugDGV"
        CType(dgvDebug, ComponentModel.ISupportInitialize).EndInit()
        CType(EmployeeBindingSource1, ComponentModel.ISupportInitialize).EndInit()
        CType(EmployeeBindingSource, ComponentModel.ISupportInitialize).EndInit()
        TableLayoutPanel1.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgvDebug As DataGridView
    Friend WithEvents EmployeeBindingSource As BindingSource
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents btnGoToDebugMenu As Button
    Friend WithEvents EmployeeBindingSource1 As BindingSource
End Class
