Imports Microsoft.Data.SqlClient
Imports System.IO


Module DatabaseManager
    Public Dim ConnStr As String

    Public Function GetChainedRow(
    entities As List(Of String),
    joins As List(Of (fromKey As String, toFKKey As String)),
    startWhereColumn As String,
    startWhereValue As String,
    targetColumns As String()
) As List(Of (column As String, value As String))

        If entities Is Nothing OrElse entities.Count = 0 Then
            Throw New ArgumentException("At least one entity is required.", NameOf(entities))
        End If
        If joins Is Nothing OrElse joins.Count <> entities.Count - 1 Then
            Throw New ArgumentException("Joins count must be exactly one less than entities count.", NameOf(joins))
        End If
        If targetColumns Is Nothing OrElse targetColumns.Length = 0 Then
            Throw New ArgumentException("At least one target column is required.", NameOf(targetColumns))
        End If

        Dim q = Function(name As String) $"[{name.Replace("]", "]]")}]"
        Dim sb As New System.Text.StringBuilder()
        Dim lastAlias As String = $"t{entities.Count - 1}"

        Dim selectCols As String = String.Join(", ", targetColumns.Select(Function(c) $"{lastAlias}.{q(c)}"))
        sb.Append($"SELECT TOP 1 {selectCols} FROM {q(entities(0))} AS t0")

        For i As Integer = 1 To entities.Count - 1
            Dim prevAlias As String = $"t{i - 1}"
            Dim currAlias As String = $"t{i}"
            Dim link = joins(i - 1)

            sb.Append($" INNER JOIN {q(entities(i))} AS {currAlias} ")
            sb.Append($"ON {prevAlias}.{q(link.fromKey)} = {currAlias}.{q(link.toFKKey)}")
        Next

        sb.Append($" WHERE t0.{q(startWhereColumn)} = @startVal;")

        Dim result As New List(Of (column As String, value As String))()

        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Using cmd As New SqlCommand(sb.ToString(), conn)
                cmd.Parameters.Add(New SqlParameter("@startVal", If(startWhereValue Is Nothing, DBNull.Value, startWhereValue)))

                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        For Each col In targetColumns
                            Dim val As String = If(IsDBNull(reader(col)), String.Empty, reader(col).ToString())
                            result.Add((col, val))
                        Next
                    End If
                End Using
            End Using
        End Using

        Return result
    End Function
    Public Sub StartDatabase()
        Dim builder As New SqlConnectionStringBuilder()
        Dim dbPath As String = System.IO.Path.Combine(Application.StartupPath, "Database\WorkshopDatabase.mdf")
        builder.DataSource = "(LocalDB)\MSSQLLocalDB"
        builder.AttachDBFilename = dbPath
        builder.IntegratedSecurity = True

        ConnStr = builder.ConnectionString
    End Sub

    Public Sub InsertData(ByVal entity As String, ByVal values As List(Of (column As String, value As String)))
        If values Is Nothing OrElse values.Count = 0 Then Exit Sub
        If String.IsNullOrWhiteSpace(entity) Then Throw New ArgumentException("Entity name is required.", NameOf(entity))

        For Each item In values
            If String.IsNullOrWhiteSpace(item.column) Then
                Throw New ArgumentException("Column name is required.", NameOf(values))
            End If
        Next

        Dim safeEntity As String = $"[{entity.Replace("]", "]]")}]"
        Dim columns As String = String.Join(", ", values.Select(Function(v) $"[{v.column.Replace("]", "]]")}]"))
        Dim paramNames As String = String.Join(", ", values.Select(Function(v, i) $"@p{i}"))

        Dim query As String = $"INSERT INTO {safeEntity} ({columns}) VALUES ({paramNames})"

        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Using cmd As New SqlCommand(query, conn)
                For i As Integer = 0 To values.Count - 1
                    Dim rawVal As Object = values(i).value
                    Dim param As New SqlParameter($"@p{i}", If(rawVal Is Nothing, DBNull.Value, rawVal))
                    cmd.Parameters.Add(param)
                Next

                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Sub UpdateData(ByVal entity As String, ByVal values As List(Of (column As String, value As String)), ByVal whereColumn As String, ByVal whereValue As String)
        If values Is Nothing OrElse values.Count = 0 Then Exit Sub
        If String.IsNullOrWhiteSpace(entity) Then Throw New ArgumentException("Entity name is required.", NameOf(entity))
        If String.IsNullOrWhiteSpace(whereColumn) Then Throw New ArgumentException("WHERE column name is required.", NameOf(whereColumn))

        For Each item In values
            If String.IsNullOrWhiteSpace(item.column) Then
                Throw New ArgumentException("Column name is required.", NameOf(values))
            End If
        Next

        Dim safeEntity As String = $"[{entity.Replace("]", "]]")}]"
        Dim setClauses As String = String.Join(", ", values.Select(Function(v, i) $"[{v.column.Replace("]", "]]")}] = @p{i}"))
        Dim safeWhereCol As String = $"[{whereColumn.Replace("]", "]]")}]"

        Dim query As String = $"UPDATE {safeEntity} SET {setClauses} WHERE {safeWhereCol} = @w0"

        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Using cmd As New SqlCommand(query, conn)
                For i As Integer = 0 To values.Count - 1
                    Dim rawVal As Object = values(i).value
                    cmd.Parameters.Add(New SqlParameter($"@p{i}", If(rawVal Is Nothing, DBNull.Value, rawVal)))
                Next

                cmd.Parameters.Add(New SqlParameter("@w0", If(whereValue Is Nothing, DBNull.Value, whereValue)))

                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Function GenerateNextPK(tableName As String, pkColumn As String, prefix As String, Optional padLength As Integer = 4) As String
        ' Extracts the numeric part after the prefix, gets the max, and adds 1
        Dim query As String = $"
        SELECT ISNULL(MAX(TRY_CAST(SUBSTRING([{pkColumn}], @prefixLen + 1, LEN([{pkColumn}])) AS INT)), 0) + 1
        FROM [{tableName}]
        WHERE [{pkColumn}] LIKE @prefixPattern"

        Dim nextNum As Integer = 1

        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@prefixLen", prefix.Length)
                cmd.Parameters.AddWithValue("@prefixPattern", prefix & "%")

                Dim result = cmd.ExecuteScalar()
                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    nextNum = Convert.ToInt32(result)
                End If
            End Using
        End Using

        ' Format with leading zeros, e.g., F0001
        Return prefix & nextNum.ToString().PadLeft(padLength, "0"c)
    End Function

    Public Sub LoadAllowedColumns(entity As String, dgv As DataGridView, allowedHeader As List(Of (Column As String, DisplayName As String)))
        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Using cmd As New SqlCommand($"SELECT c.name AS ColumnName
        FROM sys.columns AS c
        WHERE c.object_id = OBJECT_ID(N'dbo.{entity}')
        ORDER BY c.column_id;", conn) ' this returns all colums row, by row, for the {entity} table
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim columnName As String = reader(0).ToString()
                        If (allowedHeader.Any(Function(u) String.Equals(u.Column, columnName, StringComparison.OrdinalIgnoreCase))) Then

                            Dim foundName As String = allowedHeader.FirstOrDefault(Function(u) String.Equals(u.Column, columnName, StringComparison.OrdinalIgnoreCase)).DisplayName

                            dgv.Columns.Add(columnName, foundName)
                            dgv.Columns(columnName).DataPropertyName = columnName
                        End If
                    End While
                End Using
            End Using
        End Using


        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Dim header As String = String.Join(",", allowedHeader)
            Using cmd As New SqlCommand($"SELECT * FROM dbo.{entity}", conn)
                Using adapter As New SqlDataAdapter(cmd)
                    Dim table As New DataTable()
                    Try
                        ' 3. Fill the DataTable (adapter opens/closes the connection automatically)
                        adapter.Fill(table)

                        ' 4. Bind the DataTable to the DataGrColumnView
                        dgv.DataSource = table
                    Catch ex As Exception
                        MessageBox.Show("Error loading data: " & ex.Message)
                    End Try
                End Using
            End Using
        End Using
    End Sub

    Public Sub SearchLoadContents(entity As String, conditions As String, dgv As DataGridView, allowedHeader As List(Of (Column As String, DisplayName As String)))

        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Dim header As String = String.Join(",", allowedHeader)
            Using cmd As New SqlCommand($"SELECT * FROM dbo.{entity} WHERE {conditions}", conn)
                Using adapter As New SqlDataAdapter(cmd)
                    Dim table As New DataTable()
                    Try
                        ' 3. Fill the DataTable (adapter opens/closes the connection automatically)
                        adapter.Fill(table)

                        ' 4. Bind the DataTable to the DataGrColumnView
                        dgv.DataSource = table
                    Catch ex As Exception
                        MessageBox.Show("Error loading data: " & ex.Message)
                    End Try
                End Using
            End Using
        End Using
    End Sub

    ' get singular column, and the rows of values
    Public Function GetVectorColumn(column As String, entity As String, condition As String) As List(Of String)
        Dim query As String = $"SELECT {column} FROM {entity} WHERE {condition};"
        Dim columnValues As New List(Of String)()

        Using conn As New SqlConnection(ConnStr)
            Using cmd As New SqlCommand(query, conn)
                conn.Open()

                Using reader As SqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        If Not reader.IsDBNull(0) Then
                            columnValues.Add(reader.GetString(0))
                        End If
                    End While
                End Using
            End Using
        End Using

        Return columnValues
    End Function

    ' this will return one value, use this for dashboard elements
    Public Function GetAggregateData(entity As String, aggregateFunction As String, columnName As String, conditions As String) As Object
        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Dim query As String = $"SELECT {aggregateFunction}({columnName}) FROM dbo.{entity} WHERE {conditions}"
            Using cmd As New SqlCommand(query, conn)
                Return cmd.ExecuteScalar().ToString()
            End Using
        End Using
    End Function

    Public Function GetSingularRowData(entity As String, columnName As String(), Optional conditions As String = "1=1") As List(Of (column As String, value As String))
        Dim retValue As New List(Of (column As String, value As String))()

        If columnName Is Nothing OrElse columnName.Length = 0 Then Return retValue

        Dim columns As String = String.Join(", ", columnName.Select(Function(v) $"[{v}]"))
        Dim whereClause As String = If(String.IsNullOrWhiteSpace(conditions), "", $" WHERE {conditions}")
        Dim query As String = $"SELECT TOP 1 {columns} FROM [{entity}]{whereClause};"

        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Using cmd As New SqlCommand(query, conn)
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    ' 3. Read the first matching row
                    If reader.Read() Then
                        For Each col As String In columnName
                            Dim rawVal As Object = reader(col)
                            Dim strVal As String = If(IsDBNull(rawVal), String.Empty, rawVal.ToString())
                            retValue.Add((col, strVal))
                        Next
                        Return retValue
                    End If
                End Using
            End Using
        End Using

        Return Nothing
    End Function

    Public Function GetRowData(entity As String, columnName As String(), Optional conditions As String = "1=1") As List(Of (row As Integer, value As List(Of (column As String, value As String))))
        Dim retValue As New List(Of (row As Integer, value As List(Of (column As String, value As String))))
        If columnName Is Nothing OrElse columnName.Length = 0 Then Return retValue
        Dim columns As String = String.Join(", ", columnName.Select(Function(v) $"[{v}]"))
        Dim whereClause As String = If(String.IsNullOrWhiteSpace(conditions), "", $" WHERE {conditions}")
        Dim query As String = $"SELECT {columns} FROM [{entity}]{whereClause};"
        Dim i As Integer = 1
        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Using cmd As New SqlCommand(query, conn)
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim rowValue As New List(Of (column As String, value As String))()

                        For Each col As String In columnName
                            Dim rawVal As Object = reader(col)
                            Dim strVal As String = If(IsDBNull(rawVal), String.Empty, rawVal.ToString())
                            rowValue.Add((col, strVal))
                        Next

                        retValue.Add((i, rowValue))
                        i += 1
                    End While
                End Using
            End Using
        End Using

        Return retValue
    End Function

    Public Function ValidateUser(username As String, plaintextPassword As String) As Employee
        Dim employeeId As String = Nothing ' Or String, depending on your EmployeeID column type

        Using conn As New SqlConnection(ConnStr)
            conn.Open()

            Dim query As String = "SELECT EmployeeID FROM EmployeeAuth " &
                          "WHERE Password = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', @Password), 2) " &
                          "AND (Username = @Username OR EmployeeID = @Username);"

            Using cmd As New SqlCommand(query, conn)
                ' Explicitly define parameter types to avoid HASHBYTES type-mismatch issues
                cmd.Parameters.Add("@Password", SqlDbType.VarChar, 64).Value = plaintextPassword
                cmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = username

                Dim result As Object = cmd.ExecuteScalar()

                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    employeeId = Convert.ToString(result) ' Use result.ToString() if EmployeeID is text
                End If
            End Using
        End Using

        Dim emp As Employee = Nothing

        If Not String.IsNullOrEmpty(employeeId) Then
            Using conn As New SqlConnection(ConnStr)
                conn.Open()

                Dim query As String = "SELECT * FROM Employee WHERE EmployeeID = @Id;"

                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.Add("@Id", SqlDbType.VarChar, 50).Value = employeeId

                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            emp = New Employee With {
                        .EmployeeID = reader("EmployeeID").ToString(),
                        .EmployeeRole = reader("EmployeeRole").ToString(),
                        .EmployeeDepartment = reader("EmployeeDepartment").ToString(),
                        .EmployeeIC = reader("EmployeeIC").ToString(),
                        .EmployeeDOB = Convert.ToDateTime(reader("EmployeeDOB")),
                        .EmployeeLName = reader("EmployeeLName").ToString(),
                        .EmployeeFName = reader("EmployeeFName").ToString(),
                        .EmployeeStartDate = Convert.ToDateTime(reader("EmployeeStartDate")),
                        .EmployeeKPI = If(IsDBNull(reader("EmployeeKPI")), Nothing, reader("EmployeeKPI").ToString()),
                        .EmployeeAddress = If(IsDBNull(reader("EmployeeAddress")), Nothing, reader("EmployeeAddress").ToString()),
                        .EmployeeStatus = reader("EmployeeStatus").ToString(),
                        .EmployeePhone = reader("EmployeePhone").ToString(),
                        .EmployeeEmail = If(IsDBNull(reader("EmployeeEmail")), Nothing, reader("EmployeeEmail").ToString())
                    }

                            Return emp
                        End If
                    End Using
                End Using
            End Using
        Else
            Return Nothing
        End If
        Return Nothing 'this code should never execute because it's impossible, just to make intellisense happy
    End Function

End Module
