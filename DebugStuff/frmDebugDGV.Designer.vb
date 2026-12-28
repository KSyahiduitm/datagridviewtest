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
        dgvDebug = New DataGridView()
        TableLayoutPanel1 = New TableLayoutPanel()
        TableLayoutPanel2 = New TableLayoutPanel()
        btnStartSearch = New Button()
        txtSearch = New TextBox()
        cbxParameter = New ComboBox()
        FlowLayoutPanel1 = New FlowLayoutPanel()
        btnGoToDebugMenu = New Button()
        btnGoBack = New Button()
        CType(dgvDebug, ComponentModel.ISupportInitialize).BeginInit()
        TableLayoutPanel1.SuspendLayout()
        TableLayoutPanel2.SuspendLayout()
        FlowLayoutPanel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' dgvDebug
        ' 
        dgvDebug.AllowUserToAddRows = False
        dgvDebug.AllowUserToDeleteRows = False
        dgvDebug.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvDebug.Dock = DockStyle.Fill
        dgvDebug.Location = New Point(112, 61)
        dgvDebug.Name = "dgvDebug"
        dgvDebug.ReadOnly = True
        dgvDebug.Size = New Size(1054, 489)
        dgvDebug.TabIndex = 0
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 3
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 9.324208F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 90.67579F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 96F))
        TableLayoutPanel1.Controls.Add(dgvDebug, 1, 1)
        TableLayoutPanel1.Controls.Add(TableLayoutPanel2, 1, 2)
        TableLayoutPanel1.Controls.Add(FlowLayoutPanel1, 0, 2)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 3
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 10.488246F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 89.51176F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 178F))
        TableLayoutPanel1.Size = New Size(1266, 732)
        TableLayoutPanel1.TabIndex = 1
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.ColumnCount = 1
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 20F))
        TableLayoutPanel2.Controls.Add(btnStartSearch, 0, 2)
        TableLayoutPanel2.Controls.Add(txtSearch, 0, 1)
        TableLayoutPanel2.Controls.Add(cbxParameter, 0, 0)
        TableLayoutPanel2.Location = New Point(112, 556)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 3
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 31.5436249F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 24.1610737F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 44.9664421F))
        TableLayoutPanel2.Size = New Size(258, 149)
        TableLayoutPanel2.TabIndex = 4
        ' 
        ' btnStartSearch
        ' 
        btnStartSearch.Location = New Point(3, 84)
        btnStartSearch.Name = "btnStartSearch"
        btnStartSearch.Size = New Size(75, 23)
        btnStartSearch.TabIndex = 3
        btnStartSearch.Text = "Search"
        btnStartSearch.UseVisualStyleBackColor = True
        ' 
        ' txtSearch
        ' 
        txtSearch.Location = New Point(3, 49)
        txtSearch.Name = "txtSearch"
        txtSearch.PlaceholderText = "Search"
        txtSearch.Size = New Size(194, 23)
        txtSearch.TabIndex = 1
        ' 
        ' cbxParameter
        ' 
        cbxParameter.FormattingEnabled = True
        cbxParameter.Location = New Point(3, 3)
        cbxParameter.Name = "cbxParameter"
        cbxParameter.Size = New Size(194, 23)
        cbxParameter.TabIndex = 4
        ' 
        ' FlowLayoutPanel1
        ' 
        FlowLayoutPanel1.Controls.Add(btnGoToDebugMenu)
        FlowLayoutPanel1.Controls.Add(btnGoBack)
        FlowLayoutPanel1.Location = New Point(3, 556)
        FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        FlowLayoutPanel1.Size = New Size(103, 100)
        FlowLayoutPanel1.TabIndex = 5
        ' 
        ' btnGoToDebugMenu
        ' 
        btnGoToDebugMenu.Location = New Point(3, 3)
        btnGoToDebugMenu.Name = "btnGoToDebugMenu"
        btnGoToDebugMenu.Size = New Size(94, 23)
        btnGoToDebugMenu.TabIndex = 0
        btnGoToDebugMenu.Text = "Go to debug"
        btnGoToDebugMenu.UseVisualStyleBackColor = True
        ' 
        ' btnGoBack
        ' 
        btnGoBack.Location = New Point(3, 32)
        btnGoBack.Name = "btnGoBack"
        btnGoBack.Size = New Size(75, 23)
        btnGoBack.TabIndex = 1
        btnGoBack.Text = "Back"
        btnGoBack.UseVisualStyleBackColor = True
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
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel2.ResumeLayout(False)
        TableLayoutPanel2.PerformLayout()
        FlowLayoutPanel1.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgvDebug As DataGridView
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents btnGoToDebugMenu As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents ListBox1 As ListBox
    Friend WithEvents btnStartSearch As Button
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents cbxParameter As ComboBox
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents btnGoBack As Button
End Class
