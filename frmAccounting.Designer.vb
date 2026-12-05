<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAccounting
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
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        FlowLayoutPanel1 = New FlowLayoutPanel()
        Panel2 = New Panel()
        TableLayoutPanel1 = New TableLayoutPanel()
        txtSearch = New TextBox()
        txtParticulars = New TextBox()
        lblFolio = New Label()
        lblAmount = New Label()
        btnEnterEntry = New Button()
        lblFolioOutput = New Label()
        txtAmount = New TextBox()
        lblSearch = New Label()
        btnSearch = New Button()
        lstCategory = New ComboBox()
        lblParticulars = New Label()
        TableLayoutPanel2 = New TableLayoutPanel()
        dgvLedger = New DataGridView()
        HeaderNo = New DataGridViewTextBoxColumn()
        HeaderDate = New DataGridViewTextBoxColumn()
        HeaderFolio = New DataGridViewTextBoxColumn()
        HeaderParticular = New DataGridViewTextBoxColumn()
        HeaderAmount = New DataGridViewTextBoxColumn()
        Panel1 = New Panel()
        Panel3 = New Panel()
        Panel4 = New Panel()
        Panel5 = New Panel()
        btnBack = New Button()
        ComboBox1 = New ComboBox()
        Panel2.SuspendLayout()
        TableLayoutPanel1.SuspendLayout()
        TableLayoutPanel2.SuspendLayout()
        CType(dgvLedger, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' FlowLayoutPanel1
        ' 
        FlowLayoutPanel1.Dock = DockStyle.Fill
        FlowLayoutPanel1.Location = New Point(0, 0)
        FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        FlowLayoutPanel1.Size = New Size(1231, 761)
        FlowLayoutPanel1.TabIndex = 0
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(TableLayoutPanel1)
        Panel2.Location = New Point(116, 569)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(932, 158)
        Panel2.TabIndex = 18
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 3
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 12.1720877F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 15.0052462F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 72.82266F))
        TableLayoutPanel1.Controls.Add(txtSearch, 2, 2)
        TableLayoutPanel1.Controls.Add(txtParticulars, 1, 0)
        TableLayoutPanel1.Controls.Add(lblFolio, 0, 2)
        TableLayoutPanel1.Controls.Add(lblAmount, 0, 1)
        TableLayoutPanel1.Controls.Add(btnEnterEntry, 0, 3)
        TableLayoutPanel1.Controls.Add(lblFolioOutput, 1, 2)
        TableLayoutPanel1.Controls.Add(txtAmount, 1, 1)
        TableLayoutPanel1.Controls.Add(lblSearch, 2, 0)
        TableLayoutPanel1.Controls.Add(btnSearch, 2, 3)
        TableLayoutPanel1.Controls.Add(lstCategory, 2, 1)
        TableLayoutPanel1.Controls.Add(lblParticulars, 0, 0)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 4
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 25.0000038F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 24.9999981F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 24.9999981F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 25.0000038F))
        TableLayoutPanel1.Size = New Size(932, 158)
        TableLayoutPanel1.TabIndex = 0
        ' 
        ' txtSearch
        ' 
        txtSearch.Font = New Font("Segoe UI", 14F)
        txtSearch.Location = New Point(255, 80)
        txtSearch.Margin = New Padding(3, 2, 3, 2)
        txtSearch.Name = "txtSearch"
        txtSearch.PlaceholderText = "Item"
        txtSearch.Size = New Size(274, 32)
        txtSearch.TabIndex = 22
        ' 
        ' txtParticulars
        ' 
        txtParticulars.Font = New Font("Segoe UI", 14F)
        txtParticulars.Location = New Point(116, 2)
        txtParticulars.Margin = New Padding(3, 2, 3, 2)
        txtParticulars.Name = "txtParticulars"
        txtParticulars.PlaceholderText = "Particulars"
        txtParticulars.Size = New Size(119, 32)
        txtParticulars.TabIndex = 17
        ' 
        ' lblFolio
        ' 
        lblFolio.Font = New Font("Segoe UI", 14F)
        lblFolio.Location = New Point(3, 78)
        lblFolio.Name = "lblFolio"
        lblFolio.Size = New Size(60, 33)
        lblFolio.TabIndex = 16
        lblFolio.Text = "Folio"
        ' 
        ' lblAmount
        ' 
        lblAmount.Font = New Font("Segoe UI", 14F)
        lblAmount.Location = New Point(3, 39)
        lblAmount.Name = "lblAmount"
        lblAmount.Size = New Size(82, 29)
        lblAmount.TabIndex = 13
        lblAmount.Text = "Amount"
        ' 
        ' btnEnterEntry
        ' 
        btnEnterEntry.Font = New Font("Segoe UI", 14F)
        btnEnterEntry.Location = New Point(3, 119)
        btnEnterEntry.Margin = New Padding(3, 2, 3, 2)
        btnEnterEntry.Name = "btnEnterEntry"
        btnEnterEntry.Size = New Size(84, 31)
        btnEnterEntry.TabIndex = 14
        btnEnterEntry.Text = "Enter"
        btnEnterEntry.UseVisualStyleBackColor = True
        ' 
        ' lblFolioOutput
        ' 
        lblFolioOutput.AutoSize = True
        lblFolioOutput.BackColor = SystemColors.ControlDark
        lblFolioOutput.BorderStyle = BorderStyle.Fixed3D
        lblFolioOutput.Font = New Font("Segoe UI", 14F)
        lblFolioOutput.Location = New Point(116, 78)
        lblFolioOutput.Name = "lblFolioOutput"
        lblFolioOutput.Size = New Size(100, 27)
        lblFolioOutput.TabIndex = 19
        lblFolioOutput.Text = "Automatic"
        ' 
        ' txtAmount
        ' 
        txtAmount.Font = New Font("Segoe UI", 14F)
        txtAmount.Location = New Point(116, 41)
        txtAmount.Margin = New Padding(3, 2, 3, 2)
        txtAmount.Name = "txtAmount"
        txtAmount.PlaceholderText = "RM"
        txtAmount.Size = New Size(119, 32)
        txtAmount.TabIndex = 18
        ' 
        ' lblSearch
        ' 
        lblSearch.Font = New Font("Segoe UI", 14F)
        lblSearch.Location = New Point(255, 0)
        lblSearch.Name = "lblSearch"
        lblSearch.Size = New Size(98, 32)
        lblSearch.TabIndex = 20
        lblSearch.Text = "Search"
        ' 
        ' btnSearch
        ' 
        btnSearch.Font = New Font("Segoe UI", 14F)
        btnSearch.Location = New Point(255, 119)
        btnSearch.Margin = New Padding(3, 2, 3, 2)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(84, 31)
        btnSearch.TabIndex = 23
        btnSearch.Text = "Search"
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' lstCategory
        ' 
        lstCategory.DropDownStyle = ComboBoxStyle.DropDownList
        lstCategory.FormattingEnabled = True
        lstCategory.Items.AddRange(New Object() {"Date", "Folio", "Particulars"})
        lstCategory.Location = New Point(255, 42)
        lstCategory.Name = "lstCategory"
        lstCategory.Size = New Size(121, 23)
        lstCategory.TabIndex = 21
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
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.ColumnCount = 3
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 9.260763F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 84.15922F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 6.661251F))
        TableLayoutPanel2.Controls.Add(dgvLedger, 1, 1)
        TableLayoutPanel2.Controls.Add(Panel2, 1, 2)
        TableLayoutPanel2.Controls.Add(Panel1, 0, 0)
        TableLayoutPanel2.Controls.Add(Panel3, 1, 0)
        TableLayoutPanel2.Controls.Add(Panel4, 2, 0)
        TableLayoutPanel2.Controls.Add(Panel5, 0, 1)
        TableLayoutPanel2.Controls.Add(btnBack, 0, 2)
        TableLayoutPanel2.Dock = DockStyle.Fill
        TableLayoutPanel2.Location = New Point(0, 0)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 3
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 6.70170832F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 67.67411F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 25.4927731F))
        TableLayoutPanel2.Size = New Size(1231, 761)
        TableLayoutPanel2.TabIndex = 19
        ' 
        ' dgvLedger
        ' 
        dgvLedger.AllowUserToAddRows = False
        dgvLedger.AllowUserToDeleteRows = False
        dgvLedger.AllowUserToResizeColumns = False
        dgvLedger.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        DataGridViewCellStyle1.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle1.ForeColor = Color.Black
        dgvLedger.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        dgvLedger.BackgroundColor = SystemColors.ButtonFace
        dgvLedger.CellBorderStyle = DataGridViewCellBorderStyle.RaisedVertical
        dgvLedger.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Sunken
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = SystemColors.Control
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle2.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle2.NullValue = "NONE"
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.True
        dgvLedger.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        dgvLedger.ColumnHeadersHeight = 35
        dgvLedger.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvLedger.Columns.AddRange(New DataGridViewColumn() {HeaderNo, HeaderDate, HeaderFolio, HeaderParticular, HeaderAmount})
        dgvLedger.Dock = DockStyle.Fill
        dgvLedger.Location = New Point(116, 54)
        dgvLedger.Name = "dgvLedger"
        dgvLedger.ReadOnly = True
        DataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = SystemColors.Control
        DataGridViewCellStyle4.Font = New Font("Microsoft Sans Serif", 72F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle4.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = DataGridViewTriState.True
        dgvLedger.RowHeadersDefaultCellStyle = DataGridViewCellStyle4
        dgvLedger.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing
        dgvLedger.RowTemplate.DefaultCellStyle.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dgvLedger.RowTemplate.Resizable = DataGridViewTriState.False
        dgvLedger.Size = New Size(1029, 509)
        dgvLedger.TabIndex = 23
        ' 
        ' HeaderNo
        ' 
        HeaderNo.DataPropertyName = "strNo"
        DataGridViewCellStyle3.Font = New Font("Microsoft Sans Serif", 24F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        HeaderNo.DefaultCellStyle = DataGridViewCellStyle3
        HeaderNo.FillWeight = 29.9572582F
        HeaderNo.HeaderText = "No"
        HeaderNo.Name = "HeaderNo"
        HeaderNo.ReadOnly = True
        HeaderNo.SortMode = DataGridViewColumnSortMode.Programmatic
        HeaderNo.Width = 59
        ' 
        ' HeaderDate
        ' 
        HeaderDate.DataPropertyName = "strDate"
        HeaderDate.FillWeight = 81.73126F
        HeaderDate.HeaderText = "Date"
        HeaderDate.Name = "HeaderDate"
        HeaderDate.ReadOnly = True
        HeaderDate.Width = 140
        ' 
        ' HeaderFolio
        ' 
        HeaderFolio.DataPropertyName = "strFolio"
        HeaderFolio.FillWeight = 203.045746F
        HeaderFolio.HeaderText = "Folio"
        HeaderFolio.Name = "HeaderFolio"
        HeaderFolio.ReadOnly = True
        HeaderFolio.Width = 200
        ' 
        ' HeaderParticular
        ' 
        HeaderParticular.DataPropertyName = "strParticulars"
        HeaderParticular.FillWeight = 131.666122F
        HeaderParticular.HeaderText = "Particular"
        HeaderParticular.Name = "HeaderParticular"
        HeaderParticular.ReadOnly = True
        HeaderParticular.SortMode = DataGridViewColumnSortMode.NotSortable
        HeaderParticular.Width = 440
        ' 
        ' HeaderAmount
        ' 
        HeaderAmount.DataPropertyName = "strAmount "
        HeaderAmount.FillWeight = 53.5997772F
        HeaderAmount.HeaderText = "Amount"
        HeaderAmount.Name = "HeaderAmount"
        HeaderAmount.ReadOnly = True
        HeaderAmount.Width = 150
        ' 
        ' Panel1
        ' 
        Panel1.Location = New Point(3, 3)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(107, 45)
        Panel1.TabIndex = 19
        ' 
        ' Panel3
        ' 
        Panel3.Location = New Point(116, 3)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(200, 45)
        Panel3.TabIndex = 20
        ' 
        ' Panel4
        ' 
        Panel4.Location = New Point(1151, 3)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(77, 45)
        Panel4.TabIndex = 21
        ' 
        ' Panel5
        ' 
        Panel5.Location = New Point(3, 54)
        Panel5.Name = "Panel5"
        Panel5.Size = New Size(8, 8)
        Panel5.TabIndex = 22
        ' 
        ' btnBack
        ' 
        btnBack.Location = New Point(3, 569)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(96, 23)
        btnBack.TabIndex = 24
        btnBack.Text = "Back"
        btnBack.UseVisualStyleBackColor = True
        ' 
        ' ComboBox1
        ' 
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(1240, 32)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(121, 23)
        ComboBox1.TabIndex = 20
        ' 
        ' frmAccounting
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1231, 761)
        Controls.Add(ComboBox1)
        Controls.Add(TableLayoutPanel2)
        Controls.Add(FlowLayoutPanel1)
        Name = "frmAccounting"
        Text = "Form1"
        Panel2.ResumeLayout(False)
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        TableLayoutPanel2.ResumeLayout(False)
        CType(dgvLedger, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents lblFolio As Label
    Friend WithEvents lblAmount As Label
    Friend WithEvents btnEnterEntry As Button
    Friend WithEvents lblParticulars As Label
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents lblSearch As Label
    Friend WithEvents txtParticulars As TextBox
    Friend WithEvents lblFolioOutput As Label
    Friend WithEvents txtAmount As TextBox
    Friend WithEvents lstCategory As ComboBox
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents dgvLedger As DataGridView
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents HeaderNo As DataGridViewTextBoxColumn
    Friend WithEvents HeaderDate As DataGridViewTextBoxColumn
    Friend WithEvents HeaderFolio As DataGridViewTextBoxColumn
    Friend WithEvents HeaderParticular As DataGridViewTextBoxColumn
    Friend WithEvents HeaderAmount As DataGridViewTextBoxColumn
    Friend WithEvents btnBack As Button

End Class
