Imports System.IO
Imports Microsoft.Data
Imports Microsoft.Data.SqlClient ' Use System.Data.SqlClient if on .NET Framework
Imports Microsoft.VisualBasic.FileIO

Module DebugDataLoader

    Dim frmDebug As Form
    Dim label As Label
    Public Sub setDebugOut(ByRef lbl As Label)
        label = lbl
    End Sub
    ' This module contains methods to seed the database from CSV files.
    ' It is used in Debug mode to populate test data.
    Public Sub SeedAllFromCsv(conn As SqlConnection, csvPath As String)
        ' 1. Use the filename (without extension) as the table name
        Dim tableName As String = Path.GetFileNameWithoutExtension(csvPath)
        label.Text = label.Text & $"Path : {csvPath}" & Environment.NewLine
        label.Text = label.Text & $"Table : {tableName}" & Environment.NewLine

        Using parser As New TextFieldParser(csvPath)
            parser.TextFieldType = FieldType.Delimited
            parser.SetDelimiters(",")
            parser.HasFieldsEnclosedInQuotes = True

            If parser.EndOfData Then Exit Sub

            ' 2. First row = column names
            Dim headers As String() = parser.ReadFields()
            Dim colList As String = String.Join(", ", headers.Select(Function(h) $"[{h.Trim()}]"))
            Dim paramList As String = String.Join(", ", headers.Select(Function(h, i) $"@p{i}"))
            Dim sql As String = $"INSERT INTO [dbo].[{tableName}] ({colList}) VALUES ({paramList})"

            ' 3. Subsequent rows = values
            While Not parser.EndOfData
                Dim values As String() = parser.ReadFields()
                If values.Length <> headers.Length Then Continue While
                'label.Text = label.Text & $"Entity: {parser.}" & Environment.NewLine
                Using cmd As New SqlCommand(sql, conn)
                    For i As Integer = 0 To headers.Length - 1
                        Dim val As String = values(i).Trim()
                        ' Convert empty strings to SQL NULL so nullable/numeric/date columns don't crash
                        cmd.Parameters.AddWithValue($"@p{i}", If(String.IsNullOrEmpty(val), DBNull.Value, CObj(val)))
                    Next
                    Try
                        Dim rows As Integer = cmd.ExecuteNonQuery()

                        Using pathCmd As New SqlCommand("SELECT physical_name FROM sys.database_files", conn)
                            Dim actualMdfPath As String = pathCmd.ExecuteScalar()?.ToString()
                            'MessageBox.Show($"Rows affected: {rows}" & vbCrLf & "Actual MDF path:" & vbCrLf & actualMdfPath)
                        End Using
                    Catch ex As Exception
                        My.Application.Log.WriteEntry(Environment.NewLine & $"Entity [{tableName}] " & Environment.NewLine & $"Columns: ({colList})" & Environment.NewLine & $"VALUES ({values}", TraceEventType.Information, 1)
                        My.Application.Log.WriteException(ex)
                    End Try

                End Using
            End While
        End Using
    End Sub
End Module