Imports System.Diagnostics.Eventing
Imports Microsoft.Data.SqlClient

Public Class frmDebugMenu
    Public Shared ReadOnly ConnStr As String =
        DatabaseManager.ConnStr

    Private Sub MainForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
#If DEBUG Then
        ' 1. Release LocalDB file locks cleanly before copying
        SqlConnection.ClearAllPools()

        ' 2. Copy runtime DB back to the project's Database folder
        Dim runtimeDir As String = IO.Path.Combine(Application.StartupPath, "Database")
        Dim projectDir As String = IO.Path.GetFullPath(IO.Path.Combine(Application.StartupPath, "..\..\..\Database"))

        If IO.Directory.Exists(projectDir) Then
            IO.File.Copy(IO.Path.Combine(runtimeDir, "WorkshopDatabase.mdf"), IO.Path.Combine(projectDir, "WorkshopDatabase.mdf"), True)
            IO.File.Copy(IO.Path.Combine(runtimeDir, "WorkshopDatabase_log.ldf"), IO.Path.Combine(projectDir, "WorkshopDatabase_log.ldf"), True)
        End If
#End If
    End Sub

    Private Sub DebugMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DatabaseManager.StartDatabase()
        DebugDataLoader.setDebugOut(lblDebug)
        lblDebug.Text = "Debug Menu Loaded" & Environment.NewLine

        Using conn As SqlConnection = New SqlConnection(ConnStr)
            conn.Open()
            Dim sql As String = "SELECT name FROM sys.tables;"
            Using cmd As New SqlCommand(sql, conn)
                lstEntities.Items.Clear()
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        lstEntities.Items.Add(reader("name").ToString())
                    End While
                End Using
            End Using
        End Using
    End Sub

    ' get all the database entities
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        lblDebug.Text = ""

        If (lstEntities.SelectedItem Is Nothing) Then
            lblDebug.Text = "Please select an entity from the list."
            Return
        End If

        Using conn As SqlConnection = New SqlConnection(ConnStr)
            conn.Open()
            Dim sql As String = "SELECT * FROM [dbo].[" & lstEntities.SelectedItem.ToString() & "];"
            Using cmd As New SqlCommand(sql, conn)
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim rowValues As String() = New String(reader.FieldCount - 1) {}
                        For i As Integer = 0 To reader.FieldCount - 1
                            rowValues(i) = reader(i).ToString()
                        Next
                        lblDebug.Text &= String.Join(", ", rowValues) & Environment.NewLine
                    End While
                End Using
            End Using
        End Using
    End Sub

    Sub DeleteData()
        Dim tablesLeafToRoot As String() = {
            "ServiceEntry",
            "PartEntry",
            "JobBilling",
            "MechanicJob",
            "Job",
            "AccountEntry",
            "Car",
            "EmployeeAuth",
            "EmployeeAttendance",
            "EmployeeCompensation",
            "Inventory",
            "AccountLedger",
            "Customer",
            "Employee",
            "Supplier"
        }

        Using conn As New SqlConnection(ConnStr)
            conn.Open()

            ' Use a transaction so constraints are never left disabled if an error occurs
            Using trans As SqlTransaction = conn.BeginTransaction()
                Using cmd As New SqlCommand()
                    cmd.Connection = conn
                    cmd.Transaction = trans
                    cmd.CommandTimeout = 120 ' Give it extra time for large tables

                    Try
                        ' 1. Disable all foreign keys
                        cmd.CommandText = "EXEC sp_MSforeachtable 'ALTER TABLE ? NOCHECK CONSTRAINT ALL'"
                        cmd.ExecuteNonQuery()

                        ' 2. Delete all rows from every table
                        cmd.CommandText = "EXEC sp_MSforeachtable 'DELETE FROM ?'"
                        cmd.ExecuteNonQuery()

                        ' 3. Re-enable and verify all constraints
                        cmd.CommandText = "EXEC sp_MSforeachtable 'ALTER TABLE ? WITH CHECK CHECK CONSTRAINT ALL'"
                        cmd.ExecuteNonQuery()

                        Try
                            ' 4. (Optional) Reset IDENTITY counters back to 0
                            cmd.CommandText = "EXEC sp_MSforeachtable 'DBCC CHECKIDENT (''?'', RESEED, 0)'"
                            cmd.ExecuteNonQuery()
                        Catch ex As Exception

                        End Try

                        trans.Commit()
                    Catch ex As Exception
                        trans.Rollback()
                        Throw
                    End Try
                End Using
            End Using
        End Using


    End Sub

    Private Sub btnDeleteEverything_Click(sender As Object, e As EventArgs) Handles btnDeleteEverything.Click
        Dim result As DialogResult = MessageBox.Show("This will delete all data in the database. Are you sure?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If result = DialogResult.Yes Then
            DeleteData()
        End If
    End Sub

    Private Sub btnLoadData_Click(sender As Object, e As EventArgs) Handles btnLoadData.Click
        Dim result As DialogResult = MessageBox.Show("Load data? Have you deleted the preexisting data first? If not, please delete the data first to avoid primary key conflicts.", "Confirm Load", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information)
        If result = DialogResult.Yes Then
            DbDebugSetup.InitTestDatabase()
        ElseIf result = DialogResult.No Then
            MessageBox.Show("Please delete the data first to avoid primary key conflicts.", "Action Required", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnGoToDebugMenu_Click(sender As Object, e As EventArgs) Handles btnGoToDebugMenu.Click
        OpenNewPage(frmDebugDGV)
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnGoToDebugDashboard.Click
        OpenNewPage(frmDebugDashboard)
    End Sub

    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles btnGoToAccountingProto.Click
        OpenNewPage(frmAccountLedger)
    End Sub
End Class