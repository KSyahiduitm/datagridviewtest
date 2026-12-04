' this modules handles drawing and management of internal data.
Imports System.ComponentModel

Module DataManagerCore

    Dim searchTerm As String
    Dim searchCategory As String
    ' this assumes it's already sorted by date, descending (latest entry last)
    Dim entries As List(Of AccountingLineEntry) = New List(Of AccountingLineEntry)
    Dim temporaryFilter As List(Of AccountingLineEntry)


    Public drawableEntry As New BindingList(Of DrawableALE)

    ' insert a new entry into the internal state and draws it using DataGridView
    ' why this name? because it's very descriptive
    Sub newEntryAndVerify(ByRef newEntry As AccountingLineEntry)

        entries.Add(newEntry)
        newEntry.drawable = New DrawableALE(newEntry)

        If searchCategory = "Particulars" AndAlso newEntry.strParticulars Like "*" & searchTerm & "*" Then
            drawableEntry.Add(newEntry.drawable)
        End If

    End Sub

    Sub updateUserSearchCriteria(ByVal category As String, ByVal searchBar As String)
        searchCategory = category
        searchTerm = searchBar

        If searchCategory = "Particulars" Then
            If searchTerm = String.Empty Then
                drawableEntry.Clear()
                For Each line As AccountingLineEntry In entries
                    drawableEntry.Add(line.drawable)
                Next
                Return
            End If

            drawableEntry.Clear()
            For Each line As AccountingLineEntry In entries
                If line.strParticulars Like "%" & searchTerm & "%" Then
                    drawableEntry.Add(line.drawable)
                End If
            Next

        End If
    End Sub

    Sub loadDataFromCSV(Optional fileName As String = "A")
        'Dim filePath As String = IO.Path.GetFullPath(IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\..\..\" & fileName))
        Dim filePath As String = "C:\Users\Ku Syahid\Documents\uitm\20264\CSC301\Group Project\MultipageTest\Asset\cogs_debit_ledger_200.csv"
        For Each line As String In IO.File.ReadAllLines(filePath).Skip(1)
            If String.IsNullOrWhiteSpace(line) Then Continue For

            Dim cols As String() = line.Split(","c)
            Dim item As New AccountingLineEntry With {
                .strFolio = cols(0),
                .strDate = cols(1),
                .dtDate = Date.Parse(cols(1)),
                .strAmount = "RM " & cols(2),
                .decAmount = Decimal.Parse(cols(2)),
                .strParticulars = cols(3)
            }

            Dim drawItem As DrawableALE = New DrawableALE(item)
            item.drawable = drawItem
            entries.Add(item)
            drawableEntry.Add(drawItem)

        Next
    End Sub

    Sub updateDrawableEntry()
        If searchCategory = "Particulars" Then
            For Each entry As AccountingLineEntry In entries

                If searchCategory = "Particulars" AndAlso entry.strParticulars Like "*" & searchTerm & "*" Then
                    drawableEntry.Add(entry.drawable)
                End If

            Next

        End If


    End Sub
End Module
