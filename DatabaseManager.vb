Imports System.Data.SqlClient
Imports Microsoft.Data
Imports Microsoft.Data.SqlClient


Module DatabaseManager
    Dim ConnStr As String = DbDebugSetup.ConnStr
    Sub GetEntityAll()
        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Using cmd As New SqlCommand("SELECT c.name AS ColumnName
FROM sys.columns AS c
WHERE c.object_id = OBJECT_ID(N'dbo.Employee')
ORDER BY c.column_id;", conn) ' this returns all colums row, by row, for the Employee table
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    While reader.Read()

                        'reader(i).ToString()

                    End While
                End Using
            End Using
        End Using
    End Sub

End Module
