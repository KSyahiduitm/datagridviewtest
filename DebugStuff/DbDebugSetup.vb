Imports System.IO
Imports Microsoft.Data.SqlClient
Imports System.Linq

Public Class DbDebugSetup
    Public Shared ConnStr As String

    Public Shared Sub StartDatabase()
        Try
            Dim firstLine As String = File.ReadLines("./DebugStuff/Config.txt").FirstOrDefault()
            ConnStr = firstLine
        Catch ex As Exception
            MessageBox.Show("Please create a ./DebugStuff/Config.txt, put your Connection String for the database in the first line and try again")
        End Try
    End Sub

    Public Shared Sub InitTestDatabase()
        Using conn As New SqlConnection(ConnStr)
            conn.Open()
#If DEBUG Then
            ClearTables(conn)

            Dim assetFolder As String = ".\TestingData\"
            Dim loadOrder As String() = {
    "Supplier", "Inventory",
    "Employee", "EmployeeCompensation", "EmployeeAttendance", "EmployeeAuth",
    "Customer", "Car", "Job", "MechanicJob", "JobBilling", "PartEntry", "ServiceEntry",
    "AccountLedger", "AccountEntry"
}

            For Each fileName In loadOrder
                Dim fullPath As String = Path.Combine(assetFolder, fileName & ".csv")
                If File.Exists(fullPath) Then
                    DebugDataLoader.SeedAllFromCsv(conn, fullPath)
                End If
            Next
#End If
        End Using
    End Sub

    Private Shared Sub ClearTables(conn As SqlConnection)
        ' Child tables first, parent tables last (respects foreign keys)
        Dim tables As String() = {
    "Supplier", "Inventory",
    "Employee", "EmployeeCompensation", "EmployeeAttendance", "EmployeeAuth",
    "Customer", "Car", "Job", "MechanicJob", "JobBilling", "PartEntry", "ServiceEntry",
    "AccountLedger", "AccountEntry"
}
        '"Entry",
        '"AccountLedger",
        For Each tbl In tables
            Dim sql As String = $"DELETE FROM [dbo].[{tbl}];"
            Try
                Using cmd As New SqlCommand(sql, conn)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                ' this is a debug utility, so we can ignore errors
                Continue For
            End Try
        Next

        ''Reset IDENTITY counter on Entry so Folio starts back at 1
        'Using cmd As New SqlCommand("DBCC CHECKIDENT ('[dbo].[Entry]', RESEED, 0);", conn)
        '    cmd.ExecuteNonQuery()
        'End Using
    End Sub
End Class
