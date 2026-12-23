Imports System.Net.Http
Imports Microsoft.Data
Imports Microsoft.Data.SqlClient

Public Class frmDebugDGV
    Private Sub btnGoToDebugMenu_Click(sender As Object, e As EventArgs) Handles btnGoToDebugMenu.Click
        PageControl.OpenNewPage(frmDebugMenu)
    End Sub

    Dim ConnStr As String = DbDebugSetup.ConnStr
    Dim allowedHeader As String() =
        {
        "EmployeeRole",
        "EmployeeDepartment",
        "EmployeeDOB",
        "EmployeeLName",
        "EmployeeFName",
        "EmployeeKPI",
        "EmployeeAddress"
        }
    '"EmployeeID",
    '"EmployeeIC",
    '"EmployeeStartDate",
    Private Sub DebugDGV_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Using cmd As New SqlCommand("SELECT c.name AS ColumnName
FROM sys.columns AS c
WHERE c.object_id = OBJECT_ID(N'dbo.Employee')
ORDER BY c.column_id;", conn) ' this returns all colums row, by row, for the Employee table
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim bruh As String = reader(0).ToString()
                        If (allowedHeader.Contains(bruh)) Then
                            dgvDebug.Columns.Add(reader(0).ToString(), reader(0).ToString())
                        End If
                    End While
                End Using
            End Using
        End Using
    End Sub
End Class