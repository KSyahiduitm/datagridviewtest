Imports System.IO
Imports Microsoft.Data.SqlClient
Imports System.Linq

Public Class DbDebugSetup
    Public Shared ConnStr As String = DatabaseManager.ConnStr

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
    End Sub
End Class
