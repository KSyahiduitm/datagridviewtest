Imports Microsoft.Data.SqlClient
Imports System.IO


Module DatabaseManager
    Public Dim ConnStr As String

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

        ' 1. Build column list and parameter names: [Col1], [Col2] and @p0, @p1
        Dim columns As String = String.Join(", ", values.Select(Function(v) $"[{v.column}]"))
        Dim paramNames As String = String.Join(", ", values.Select(Function(v, i) $"@p{i}"))

        ' 2. Construct the SQL query (bracket the table name in case it's a reserved word)
        Dim query As String = $"INSERT INTO [{entity}] ({columns}) VALUES ({paramNames})"

        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Using cmd As New SqlCommand(query, conn)
                ' 3. Bind each value to its parameter
                For i As Integer = 0 To values.Count - 1
                    Dim val As Object = If(values(i).value Is Nothing, DBNull.Value, values(i).value)
                    cmd.Parameters.AddWithValue($"@p{i}", val)
                Next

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

    ' get singular column
    Public Function GetVectorColumn(column As String, entity As String, condition As String) As List(Of String)
        Dim query As String = $"SELECT {column} FROM {entity} WHERE {condition};"
        Dim columnValues As New List(Of String)()

        Using conn As New SqlConnection(ConnStr)
            Using cmd As New SqlCommand(query, conn)
                conn.Open()

                Using reader As SqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        ' Index 0 refers to the first (and only) column in your SELECT query
                        If Not reader.IsDBNull(0) Then
                            columnValues.Add(reader.GetString(0))
                        End If
                    End While
                End Using
            End Using
        End Using

        Return columnValues
    End Function

    Public Function GetAggregateData(entity As String, aggregateFunction As String, columnName As String, conditions As String) As Object
        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Dim query As String = $"SELECT {aggregateFunction}({columnName}) FROM dbo.{entity} WHERE {conditions}"
            Using cmd As New SqlCommand(query, conn)
                Return cmd.ExecuteScalar().ToString()
            End Using
        End Using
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
