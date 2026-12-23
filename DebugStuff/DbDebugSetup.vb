Imports System.IO
Imports Microsoft.Data.SqlClient

Public Class DbDebugSetup
    Public Shared ReadOnly ConnStr As String =
        "Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Ku Syahid\Documents\uitm\20264\CSC301\Group Project\MultipageTest\Database\WorkshopDatabase.mdf;Integrated Security=True"

    Public Shared Sub InitTestDatabase()
        Using conn As New SqlConnection(ConnStr)
            conn.Open()
#If DEBUG Then
            ClearTables(conn)

            Dim assetFolder As String = "C:\Users\Ku Syahid\Documents\uitm\20264\CSC301\Group Project\MultipageTest\Asset\"
            Dim loadOrder As String() = {
        "Supplier", "Inventory", "Employee", "EmployeeCompensation", "EmployeeAttendance", "EmployeeAuth",
        "Customer", "Car", "Job", "MechanicJob", "JobBilling", "PartEntry",
        "ServiceEntry"}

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
            "PartEntry",
            "JobBilling",
            "MechanicJob",
            "Job",
            "Car",
            "Customer",
            "EmployeeAttendance",
            "EmployeeCompensation",
            "Employee",
            "Inventory",
            "Supplier"
        }

        '"Entry",
        '"AccountLedger",
        For Each tbl In tables
            Dim sql As String = $"DELETE FROM [dbo].[{tbl}];"
            Using cmd As New SqlCommand(sql, conn)
                cmd.ExecuteNonQuery()
            End Using
        Next

        ' Reset IDENTITY counter on Entry so Folio starts back at 1
        'Using cmd As New SqlCommand("DBCC CHECKIDENT ('[dbo].[Entry]', RESEED, 0);", conn)
        '    cmd.ExecuteNonQuery()
        'End Using
    End Sub
End Class
