Imports Microsoft.Data.SqlClient
Imports System.IO


Module DatabaseManager
    Public Dim ConnStr As String

    Public Sub StartDatabase()
        Try
            Dim firstLine As String = File.ReadLines("./Config.txt").FirstOrDefault()
            ConnStr = firstLine
        Catch ex As Exception
            MessageBox.Show("Please create a ./Config.txt, put your Connection String for the database in the first line and try again")
        End Try
    End Sub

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
                MessageBox.Show($"SELECT * FROM dbo.{entity} WHERE {conditions}")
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
        'MessageBox.Show("Entity : " & entity & System.Environment.NewLine & "Column Name : " & columnName & System.Environment.NewLine & "Conditions : " & conditions)

        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Dim query As String = $"SELECT {aggregateFunction}({columnName}) FROM dbo.{entity} WHERE {conditions}"
            Using cmd As New SqlCommand(query, conn)
                Return cmd.ExecuteScalar().ToString()
            End Using
        End Using
    End Function

End Module
