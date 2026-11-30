<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        FlowLayoutPanel1 = New FlowLayoutPanel()
        LedgerDataGridView = New DataGridView()
        HeaderNo = New DataGridViewTextBoxColumn()
        HeaderDate = New DataGridViewTextBoxColumn()
        HeaderFolio = New DataGridViewTextBoxColumn()
        HeaderParticular = New DataGridViewTextBoxColumn()
        HeaderAmount = New DataGridViewTextBoxColumn()
        lblParticulars = New Label()
        lblFolio = New Label()
        lblFolioOutput = New Label()
        btnEnterEntry = New Button()
        lblAmount = New Label()
        txtAmount = New TextBox()
        txtParticulars = New TextBox()
        TableLayoutPanel1 = New TableLayoutPanel()
        Panel2 = New Panel()
        TableLayoutPanel2 = New TableLayoutPanel()
        CType(LedgerDataGridView, ComponentModel.ISupportInitialize).BeginInit()
        TableLayoutPanel1.SuspendLayout()
        Panel2.SuspendLayout()
        TableLayoutPanel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' FlowLayoutPanel1
        ' 
        FlowLayoutPanel1.Dock = DockStyle.Fill
        FlowLayoutPanel1.Location = New Point(0, 0)
        FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        FlowLayoutPanel1.Size = New Size(1231, 644)
        FlowLayoutPanel1.TabIndex = 0
        ' 
        ' LedgerDataGridView
        ' 
        LedgerDataGridView.AllowUserToAddRows = False
        LedgerDataGridView.AllowUserToDeleteRows = False
        LedgerDataGridView.AllowUserToResizeColumns = False
        LedgerDataGridView.AllowUserToResizeRows = False
        LedgerDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        LedgerDataGridView.BackgroundColor = SystemColors.ButtonFace
        LedgerDataGridView.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = SystemColors.Control
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle1.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle1.NullValue = "NONE"
        DataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        LedgerDataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        LedgerDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        LedgerDataGridView.Columns.AddRange(New DataGridViewColumn() {HeaderNo, HeaderDate, HeaderFolio, HeaderParticular, HeaderAmount})
        LedgerDataGridView.Dock = DockStyle.Fill
        LedgerDataGridView.Location = New Point(139, 3)
        LedgerDataGridView.Name = "LedgerDataGridView"
        LedgerDataGridView.ReadOnly = True
        LedgerDataGridView.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing
        LedgerDataGridView.Size = New Size(953, 494)
        LedgerDataGridView.TabIndex = 2
        ' 
        ' HeaderNo
        ' 
        HeaderNo.FillWeight = 39.0643539F
        HeaderNo.HeaderText = "No"
        HeaderNo.Name = "HeaderNo"
        HeaderNo.ReadOnly = True
        HeaderNo.SortMode = DataGridViewColumnSortMode.Programmatic
        ' 
        ' HeaderDate
        ' 
        HeaderDate.FillWeight = 96.19596F
        HeaderDate.HeaderText = "Date"
        HeaderDate.Name = "HeaderDate"
        HeaderDate.ReadOnly = True
        ' 
        ' HeaderFolio
        ' 
        HeaderFolio.FillWeight = 69.1244354F
        HeaderFolio.HeaderText = "Folio"
        HeaderFolio.Name = "HeaderFolio"
        HeaderFolio.ReadOnly = True
        ' 
        ' HeaderParticular
        ' 
        HeaderParticular.FillWeight = 147.807678F
        HeaderParticular.HeaderText = "Particular"
        HeaderParticular.Name = "HeaderParticular"
        HeaderParticular.ReadOnly = True
        HeaderParticular.SortMode = DataGridViewColumnSortMode.NotSortable
        ' 
        ' HeaderAmount
        ' 
        HeaderAmount.FillWeight = 147.807678F
        HeaderAmount.HeaderText = "Amount"
        HeaderAmount.Name = "HeaderAmount"
        HeaderAmount.ReadOnly = True
        ' 
        ' lblParticulars
        ' 
        lblParticulars.Font = New Font("Segoe UI", 14F)
        lblParticulars.Location = New Point(3, 0)
        lblParticulars.Name = "lblParticulars"
        lblParticulars.Size = New Size(98, 32)
        lblParticulars.TabIndex = 12
        lblParticulars.Text = "Particulars"
        ' 
        ' lblFolio
        ' 
        lblFolio.Font = New Font("Segoe UI", 14F)
        lblFolio.Location = New Point(3, 66)
        lblFolio.Name = "lblFolio"
        lblFolio.Size = New Size(60, 33)
        lblFolio.TabIndex = 16
        lblFolio.Text = "Folio"
        ' 
        ' lblFolioOutput
        ' 
        lblFolioOutput.AutoSize = True
        lblFolioOutput.BackColor = SystemColors.ControlDark
        lblFolioOutput.BorderStyle = BorderStyle.Fixed3D
        lblFolioOutput.Font = New Font("Segoe UI", 14F)
        lblFolioOutput.Location = New Point(213, 66)
        lblFolioOutput.Name = "lblFolioOutput"
        lblFolioOutput.Size = New Size(100, 27)
        lblFolioOutput.TabIndex = 15
        lblFolioOutput.Text = "Automatic"
        ' 
        ' btnEnterEntry
        ' 
        btnEnterEntry.Font = New Font("Segoe UI", 14F)
        btnEnterEntry.Location = New Point(3, 101)
        btnEnterEntry.Margin = New Padding(3, 2, 3, 2)
        btnEnterEntry.Name = "btnEnterEntry"
        btnEnterEntry.Size = New Size(84, 31)
        btnEnterEntry.TabIndex = 14
        btnEnterEntry.Text = "Enter"
        btnEnterEntry.UseVisualStyleBackColor = True
        ' 
        ' lblAmount
        ' 
        lblAmount.Font = New Font("Segoe UI", 14F)
        lblAmount.Location = New Point(3, 33)
        lblAmount.Name = "lblAmount"
        lblAmount.Size = New Size(82, 29)
        lblAmount.TabIndex = 13
        lblAmount.Text = "Amount"
        ' 
        ' txtAmount
        ' 
        txtAmount.Font = New Font("Segoe UI", 14F)
        txtAmount.Location = New Point(213, 35)
        txtAmount.Margin = New Padding(3, 2, 3, 2)
        txtAmount.Name = "txtAmount"
        txtAmount.PlaceholderText = "RM"
        txtAmount.Size = New Size(119, 32)
        txtAmount.TabIndex = 11
        ' 
        ' txtParticulars
        ' 
        txtParticulars.Font = New Font("Segoe UI", 14F)
        txtParticulars.Location = New Point(213, 2)
        txtParticulars.Margin = New Padding(3, 2, 3, 2)
        txtParticulars.Name = "txtParticulars"
        txtParticulars.PlaceholderText = "Particulars"
        txtParticulars.Size = New Size(119, 32)
        txtParticulars.TabIndex = 10
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 2
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        TableLayoutPanel1.Controls.Add(txtParticulars, 1, 0)
        TableLayoutPanel1.Controls.Add(lblFolioOutput, 1, 2)
        TableLayoutPanel1.Controls.Add(lblFolio, 0, 2)
        TableLayoutPanel1.Controls.Add(lblAmount, 0, 1)
        TableLayoutPanel1.Controls.Add(txtAmount, 1, 1)
        TableLayoutPanel1.Controls.Add(btnEnterEntry, 0, 3)
        TableLayoutPanel1.Controls.Add(lblParticulars, 0, 0)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 4
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 25.0000038F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 24.9999981F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 24.9999981F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 25.0000038F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        TableLayoutPanel1.Size = New Size(421, 134)
        TableLayoutPanel1.TabIndex = 0
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(TableLayoutPanel1)
        Panel2.Location = New Point(139, 503)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(421, 134)
        Panel2.TabIndex = 18
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.ColumnCount = 3
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 11.0479288F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 77.9853745F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 10.9666939F))
        TableLayoutPanel2.Controls.Add(LedgerDataGridView, 1, 0)
        TableLayoutPanel2.Controls.Add(Panel2, 1, 1)
        TableLayoutPanel2.Dock = DockStyle.Fill
        TableLayoutPanel2.Location = New Point(0, 0)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 2
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 77.6397552F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 22.3602486F))
        TableLayoutPanel2.Size = New Size(1231, 644)
        TableLayoutPanel2.TabIndex = 19
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1231, 644)
        Controls.Add(TableLayoutPanel2)
        Controls.Add(FlowLayoutPanel1)
        Name = "Form1"
        Text = "Form1"
        CType(LedgerDataGridView, ComponentModel.ISupportInitialize).EndInit()
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        Panel2.ResumeLayout(False)
        TableLayoutPanel2.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents LedgerDataGridView As DataGridView
    Friend WithEvents lblParticulars As Label
    Friend WithEvents lblFolio As Label
    Friend WithEvents lblFolioOutput As Label
    Friend WithEvents btnEnterEntry As Button
    Friend WithEvents lblAmount As Label
    Friend WithEvents txtAmount As TextBox
    Friend WithEvents txtParticulars As TextBox
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents HeaderNo As DataGridViewTextBoxColumn
    Friend WithEvents HeaderDate As DataGridViewTextBoxColumn
    Friend WithEvents HeaderFolio As DataGridViewTextBoxColumn
    Friend WithEvents HeaderParticular As DataGridViewTextBoxColumn
    Friend WithEvents HeaderAmount As DataGridViewTextBoxColumn

End Class
