<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmEmployee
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
        btnBack = New Button()
        DataGridView1 = New DataGridView()
        TableLayoutPanel1 = New TableLayoutPanel()
        StaffIDHeader = New DataGridViewTextBoxColumn()
        StaffNameHeader = New DataGridViewTextBoxColumn()
        DepartmentHeader = New DataGridViewTextBoxColumn()
        KPIHeader = New DataGridViewTextBoxColumn()
        EmploymentStatusHeader = New DataGridViewTextBoxColumn()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        TableLayoutPanel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' btnBack
        ' 
        btnBack.Location = New Point(130, 490)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(96, 23)
        btnBack.TabIndex = 1
        btnBack.Text = "Back"
        btnBack.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.AllowUserToDeleteRows = False
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {StaffIDHeader, StaffNameHeader, DepartmentHeader, KPIHeader, EmploymentStatusHeader})
        DataGridView1.Dock = DockStyle.Fill
        DataGridView1.Location = New Point(130, 111)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.ReadOnly = True
        DataGridView1.RowHeadersWidth = 20
        DataGridView1.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing
        DataGridView1.Size = New Size(893, 373)
        DataGridView1.TabIndex = 2
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 3
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 12.3781681F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 87.62183F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 77F))
        TableLayoutPanel1.Controls.Add(btnBack, 1, 2)
        TableLayoutPanel1.Controls.Add(DataGridView1, 1, 1)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 3
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 22.2602749F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 77.73972F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 117F))
        TableLayoutPanel1.Size = New Size(1104, 605)
        TableLayoutPanel1.TabIndex = 3
        ' 
        ' StaffIDHeader
        ' 
        StaffIDHeader.Frozen = True
        StaffIDHeader.HeaderText = "Staff ID"
        StaffIDHeader.Name = "StaffIDHeader"
        StaffIDHeader.ReadOnly = True
        ' 
        ' StaffNameHeader
        ' 
        StaffNameHeader.Frozen = True
        StaffNameHeader.HeaderText = "StaffName"
        StaffNameHeader.Name = "StaffNameHeader"
        StaffNameHeader.ReadOnly = True
        StaffNameHeader.Width = 270
        ' 
        ' DepartmentHeader
        ' 
        DepartmentHeader.Frozen = True
        DepartmentHeader.HeaderText = "Department"
        DepartmentHeader.Name = "DepartmentHeader"
        DepartmentHeader.ReadOnly = True
        DepartmentHeader.Width = 150
        ' 
        ' KPIHeader
        ' 
        KPIHeader.Frozen = True
        KPIHeader.HeaderText = "KPI"
        KPIHeader.Name = "KPIHeader"
        KPIHeader.ReadOnly = True
        KPIHeader.Width = 250
        ' 
        ' EmploymentStatusHeader
        ' 
        EmploymentStatusHeader.Frozen = True
        EmploymentStatusHeader.HeaderText = "Status"
        EmploymentStatusHeader.Name = "EmploymentStatusHeader"
        EmploymentStatusHeader.ReadOnly = True
        ' 
        ' frmEmployee
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1104, 605)
        Controls.Add(TableLayoutPanel1)
        Name = "frmEmployee"
        Text = "Employee Tab"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        TableLayoutPanel1.ResumeLayout(False)
        ResumeLayout(False)
    End Sub
    Friend WithEvents btnBack As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents StaffIDHeader As DataGridViewTextBoxColumn
    Friend WithEvents StaffNameHeader As DataGridViewTextBoxColumn
    Friend WithEvents DepartmentHeader As DataGridViewTextBoxColumn
    Friend WithEvents KPIHeader As DataGridViewTextBoxColumn
    Friend WithEvents EmploymentStatusHeader As DataGridViewTextBoxColumn
End Class
