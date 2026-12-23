Imports System.IO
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
            label.Text = label.Text & $"Unknown table name derived from file: {tableName}" & Environment.NewLine

            ' 3. Subsequent rows = values
            While Not parser.EndOfData
                Dim values As String() = parser.ReadFields()
                If values.Length <> headers.Length Then Continue While

                Using cmd As New SqlCommand(sql, conn)
                    For i As Integer = 0 To headers.Length - 1
                        Dim val As String = values(i).Trim()
                        ' Convert empty strings to SQL NULL so nullable/numeric/date columns don't crash
                        cmd.Parameters.AddWithValue($"@p{i}", If(String.IsNullOrEmpty(val), DBNull.Value, CObj(val)))
                    Next
                    label.Text = label.Text & $"Executing SQL: {sql}" & Environment.NewLine
                    Dim bruh As Integer = cmd.ExecuteNonQuery()
                    label.Text = label.Text & $"Executing SQL: {bruh}" & Environment.NewLine

                End Using
            End While
        End Using
    End Sub
End Module