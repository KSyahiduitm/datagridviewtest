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
        TableLayoutPanel1 = New TableLayoutPanel()
        FlowLayoutPanel1 = New FlowLayoutPanel()
        txtSearch = New TextBox()
        cmbOption = New ComboBox()
        btnSearch = New Button()
        Panel1 = New Panel()
        dgvCredit = New DataGridView()
        dgvDebit = New DataGridView()
        TableLayoutPanel1.SuspendLayout()
        FlowLayoutPanel1.SuspendLayout()
        Panel1.SuspendLayout()
        CType(dgvCredit, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvDebit, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' cmbAccountList
        ' 
        cmbAccountList.AutoCompleteMode = AutoCompleteMode.Suggest
        cmbAccountList.FormattingEnabled = True
        cmbAccountList.Location = New Point(96, 3)
        cmbAccountList.Name = "cmbAccountList"
        cmbAccountList.Size = New Size(231, 23)
        cmbAccountList.TabIndex = 0
        ' 
        ' btnGoBack
        ' 
        btnGoBack.Location = New Point(3, 557)
        btnGoBack.Name = "btnGoBack"
        btnGoBack.Size = New Size(75, 23)
        btnGoBack.TabIndex = 5
        btnGoBack.Text = "Back"
        btnGoBack.UseVisualStyleBackColor = True
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 3
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 8.865586F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 84.55672F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 6.577693F))
        TableLayoutPanel1.Controls.Add(btnGoBack, 0, 2)
        TableLayoutPanel1.Controls.Add(FlowLayoutPanel1, 1, 2)
        TableLayoutPanel1.Controls.Add(Panel1, 1, 1)
        TableLayoutPanel1.Controls.Add(cmbAccountList, 1, 0)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 3
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 13.21839F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 66.37931F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 20.2586212F))
        TableLayoutPanel1.Size = New Size(1049, 696)
        TableLayoutPanel1.TabIndex = 6
        ' 
        ' FlowLayoutPanel1
        ' 
        FlowLayoutPanel1.Controls.Add(txtSearch)
        FlowLayoutPanel1.Controls.Add(cmbOption)
        FlowLayoutPanel1.Controls.Add(btnSearch)
        FlowLayoutPanel1.Dock = DockStyle.Fill
        FlowLayoutPanel1.FlowDirection = FlowDirection.TopDown
        FlowLayoutPanel1.Location = New Point(96, 557)
        FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        FlowLayoutPanel1.Size = New Size(881, 136)
        FlowLayoutPanel1.TabIndex = 6
        ' 
        ' txtSearch
        ' 
        txtSearch.Location = New Point(3, 3)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(228, 23)
        txtSearch.TabIndex = 1
        ' 
        ' cmbOption
        ' 
        cmbOption.FormattingEnabled = True
        cmbOption.Location = New Point(3, 32)
        cmbOption.Name = "cmbOption"
        cmbOption.Size = New Size(228, 23)
        cmbOption.TabIndex = 3
        ' 
        ' btnSearch
        ' 
        btnSearch.Location = New Point(3, 61)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(75, 23)
        btnSearch.TabIndex = 2
        btnSearch.Text = "Search"
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(dgvCredit)
        Panel1.Controls.Add(dgvDebit)
        Panel1.Dock = DockStyle.Fill
        Panel1.Location = New Point(96, 95)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(881, 456)
        Panel1.TabIndex = 13
        ' 
        ' dgvCredit
        ' 
        dgvCredit.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvCredit.Dock = DockStyle.Right
        dgvCredit.Location = New Point(424, 0)
        dgvCredit.Name = "dgvCredit"
        dgvCredit.Size = New Size(457, 456)
        dgvCredit.TabIndex = 12
        ' 
        ' dgvDebit
        ' 
        dgvDebit.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvDebit.Dock = DockStyle.Left
        dgvDebit.Location = New Point(0, 0)
        dgvDebit.Name = "dgvDebit"
        dgvDebit.Size = New Size(418, 456)
        dgvDebit.TabIndex = 11
        ' 
        ' frmAccountLedger
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1049, 696)
        Controls.Add(TableLayoutPanel1)
        Name = "frmAccountLedger"
        Text = "frmAccountLedger"
        TableLayoutPanel1.ResumeLayout(False)
        FlowLayoutPanel1.ResumeLayout(False)
        FlowLayoutPanel1.PerformLayout()
        Panel1.ResumeLayout(False)
        CType(dgvCredit, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvDebit, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents cmbAccountList As ComboBox
    Friend WithEvents btnGoBack As Button
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents dgvCredit As DataGridView
    Friend WithEvents dgvDebit As DataGridView
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents cmbOption As ComboBox
End Class
