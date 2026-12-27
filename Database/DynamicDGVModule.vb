Imports System.Globalization
Module DynamicDGVModule

    ''' <summary>
    ''' Defines the configuration for a dynamic DataGridView search setup.
    ''' </summary>
    Public Class SearchConfig
        Public Property TableName As String
        Public Property AllowedHeaders As List(Of (Id As String, Name As String))
        Public Property SearchableColumns As List(Of (Id As String, Name As String))
        Public Property DateColumns As HashSet(Of String) = New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Public Property DefaultPlaceholder As String = "Search..."
        Public Property DatePlaceholder As String = "During and After (YYYY-MM-DD)"
    End Class

    ''' <summary>
    ''' Initializes the DataGridView, populates the ComboBox, and stores the default placeholder.
    ''' </summary>
    Public Sub InitializeSearch(config As SearchConfig,
                                dgv As DataGridView,
                                cbxParameter As ComboBox,
                                txtSearch As TextBox)
        If String.IsNullOrEmpty(config.DefaultPlaceholder) Then
            config.DefaultPlaceholder = txtSearch.PlaceholderText
        End If

        ' Load initial data
        DatabaseManager.LoadAllowedColumns(config.TableName, dgv, config.AllowedHeaders)
        dgv.AutoResizeColumns()

        ' Populate search ComboBox
        cbxParameter.Items.Clear()
        cbxParameter.Items.AddRange(config.SearchableColumns.Select(Function(c) c.Name).ToArray())
    End Sub

    ''' <summary>
    ''' Updates the search TextBox placeholder based on whether a date column is selected.
    ''' </summary>
    Public Sub UpdateSearchPlaceholder(config As SearchConfig,
                                       cbxParameter As ComboBox,
                                       txtSearch As TextBox)
        Dim selectedName As String = cbxParameter.SelectedItem?.ToString()

        If Not String.IsNullOrEmpty(selectedName) AndAlso config.DateColumns.Contains(selectedName) Then
            txtSearch.Text = String.Empty
            txtSearch.PlaceholderText = config.DatePlaceholder
        Else
            txtSearch.PlaceholderText = config.DefaultPlaceholder
        End If
    End Sub

    ''' <summary>
    ''' Validates input, builds the filter condition, and executes the search.
    ''' </summary>
    Public Sub ExecuteSearch(config As SearchConfig,
                             cbxParameter As ComboBox,
                             txtSearch As TextBox,
                             dgv As DataGridView)
        Dim searchColumnName As String = cbxParameter.SelectedItem?.ToString()
        Dim searchValue As String = txtSearch.Text.Trim()

        If String.IsNullOrEmpty(searchColumnName) Then
            MessageBox.Show("Please select a search column.")
            Return
        End If

        If String.IsNullOrEmpty(searchValue) Then
            MessageBox.Show("Please enter a search value.")
            Return
        End If

        ' Look up the database column ID once
        Dim columnMatch = config.SearchableColumns.FirstOrDefault(
            Function(c) String.Equals(c.Name, searchColumnName, StringComparison.OrdinalIgnoreCase)
        )

        If String.IsNullOrEmpty(columnMatch.Id) Then
            MessageBox.Show("Selected column is not valid for searching.")
            Return
        End If

        ' Handle date columns
        If config.DateColumns.Contains(searchColumnName) Then
            Dim formats As String() = {"yyyy", "yyyy-MM", "yyyy-MM-dd"}
            Dim parsedDate As DateTime

            If Not DateTime.TryParseExact(searchValue, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, parsedDate) Then
                MessageBox.Show("Please enter a valid date (YYYY, YYYY-MM, or YYYY-MM-DD).")
                Return
            End If

            Dim formattedDate As String = parsedDate.ToString("yyyy-MM-dd")
            DatabaseManager.SearchLoadContents(config.TableName, $"{columnMatch.Id} >= '{formattedDate}'", dgv, config.AllowedHeaders)
            Return
        End If

        ' Escape single quotes as a basic guard for string-based WHERE clauses
        Dim safeValue As String = searchValue.Replace("'", "''")
        DatabaseManager.SearchLoadContents(config.TableName, $"{columnMatch.Id} LIKE '%{safeValue}%'", dgv, config.AllowedHeaders)
    End Sub
End Module
