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
        ''' <summary>
        ''' Optional fixed WHERE condition (without the 'WHERE' keyword), e.g., "EmployeeDepartment = 'IT'".
        ''' </summary>
        Public Property BaseWhereCondition As String = String.Empty
    End Class

    ''' <summary>
    ''' Combines a search filter with the config's BaseWhereCondition (if present).
    ''' </summary>
    Private Function CombineWhereClause(baseCondition As String, searchCondition As String) As String
        If String.IsNullOrWhiteSpace(baseCondition) Then
            Return searchCondition
        End If
        If String.IsNullOrWhiteSpace(searchCondition) Then
            Return baseCondition
        End If
        Return $"({baseCondition}) AND ({searchCondition})"
    End Function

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

        ' Load initial data (apply BaseWhereCondition if set)
        If String.IsNullOrWhiteSpace(config.BaseWhereCondition) Then
            DatabaseManager.LoadAllowedColumns(config.TableName, dgv, config.AllowedHeaders)
            ApplyAllowedColumns(dgv, config.AllowedHeaders)
        Else
            DatabaseManager.SearchLoadContents(config.TableName, config.BaseWhereCondition, dgv, config.AllowedHeaders)
            ApplyAllowedColumns(dgv, config.AllowedHeaders)
        End If

        dgv.AutoResizeColumns()

        ' Populate search ComboBox
        cbxParameter.Items.Clear()

        If config.SearchableColumns.Capacity > 0 And cbxParameter.Items.Count > 0 Then
            cbxParameter.Items.AddRange(config.SearchableColumns.Select(Function(c) c.Name).ToArray())
        End If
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

        Dim searchFilter As String

        ' Handle date columns
        If config.DateColumns.Contains(searchColumnName) Then
            Dim formats As String() = {"yyyy", "yyyy-MM", "yyyy-MM-dd"}
            Dim parsedDate As DateTime

            If Not DateTime.TryParseExact(searchValue, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, parsedDate) Then
                MessageBox.Show("Please enter a valid date (YYYY, YYYY-MM, or YYYY-MM-DD).")
                Return
            End If

            Dim formattedDate As String = parsedDate.ToString("yyyy-MM-dd")
            searchFilter = $"{columnMatch.Id} >= '{formattedDate}'"
        Else
            ' Escape single quotes as a basic guard for string-based WHERE clauses
            Dim safeValue As String = searchValue.Replace("'", "''")
            searchFilter = $"{columnMatch.Id} LIKE '%{safeValue}%'"
        End If

        Dim finalWhere As String = CombineWhereClause(config.BaseWhereCondition, searchFilter)
        DatabaseManager.SearchLoadContents(config.TableName, finalWhere, dgv, config.AllowedHeaders)
    End Sub

    ''' <summary>
    ''' Hides any columns not in AllowedHeaders and sets friendly header text.
    ''' </summary>
    Private Sub ApplyAllowedColumns(dgv As DataGridView, allowedHeaders As List(Of (Id As String, Name As String)))
        Dim allowedIds As New HashSet(Of String)(
            allowedHeaders.Select(Function(h) h.Id),
            StringComparer.OrdinalIgnoreCase
        )

        For Each col As DataGridViewColumn In dgv.Columns
            ' Check against both Name and DataPropertyName
            If allowedIds.Contains(col.Name) OrElse allowedIds.Contains(col.DataPropertyName) Then
                col.Visible = True
                Dim match = allowedHeaders.FirstOrDefault(
                    Function(h) String.Equals(h.Id, col.Name, StringComparison.OrdinalIgnoreCase) OrElse
                                String.Equals(h.Id, col.DataPropertyName, StringComparison.OrdinalIgnoreCase)
                )
                If Not String.IsNullOrEmpty(match.Name) Then
                    col.HeaderText = match.Name
                End If
            Else
                col.Visible = False
            End If
        Next
    End Sub

End Module