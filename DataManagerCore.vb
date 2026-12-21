' this modules handles drawing and management of internal data.
Imports System.ComponentModel

Module DataManagerCore

    Structure indexDate
        Dim value As Date
        Dim firstInstance As Integer
        Dim lastInstance As Integer
    End Structure

    Dim searchTerm As String
    Dim searchCategory As String

    ' this assumes it's already sorted by date, descending (latest entry last)
    Dim entries As List(Of AccountingLineEntry) = New List(Of AccountingLineEntry)

    ' index the first and last date entry of the accounts
    Dim dateIndeces As List(Of indexDate) = New List(Of indexDate)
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


    ' TODO: replace this with getDatFromCSVIntoRefList
    Sub loadDataFromCSV(Optional fileName As String = "A")
        'Dim filePath As String = IO.Path.GetFullPath(IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\..\..\" & fileName))
        Dim filePath As String = "C:\Users\Ku Syahid\Documents\uitm\20264\CSC301\Group Project\MultipageTest\Asset\ " & fileName & ".csv"
        Dim lastDate As Date = Nothing
        For Each line As String In IO.File.ReadAllLines(filePath).Skip(1)
            If String.IsNullOrWhiteSpace(line) Then Continue For

            Dim cols As String() = line.Split(","c)
            Dim parsedDate As Date = Date.Parse(cols(1))

            Dim item As New AccountingLineEntry With {
                .strFolio = cols(0),
                .strDate = cols(1),
                .dtDate = parsedDate,
                .strAmount = "RM " & cols(2),
                .decAmount = Decimal.Parse(cols(2)),
                .strParticulars = cols(3)
            }

            Dim currentIndex As Integer = entries.Count

            If dateIndeces.Count = 0 OrElse dateIndeces.Last().value <> parsedDate Then

                ' New date encountered
                dateIndeces.Add(New indexDate With {
                    .value = parsedDate,
                    .firstInstance = currentIndex,
                    .lastInstance = currentIndex
                })

            Else

                Dim temp As indexDate = dateIndeces(dateIndeces.Count - 1)
                temp.lastInstance = currentIndex
                dateIndeces(dateIndeces.Count - 1) = temp

            End If

            Dim drawItem As DrawableALE = New DrawableALE(item)
            item.drawable = drawItem
            entries.Add(item)
            drawableEntry.Add(drawItem)

        Next
    End Sub

    ' TODO: replace loadDataFromCSV with this function or sub idk
    Sub getDataFromCSVIntoRefList(Of T)(ByRef refList As List(Of T), ByVal fileName As String)
        Dim filePath As String = "C:\Users\Ku Syahid\Documents\uitm\20264\CSC301\Group Project\MultipageTest\Asset\ " & fileName & ".csv"
        For Each line As String In IO.File.ReadAllLines(filePath).Skip(1)
            If String.IsNullOrWhiteSpace(line) Then Continue For
            Dim cols As String() = line.Split(","c)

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

    Dim today As String = DateTime.Today().ToString("yyyy-MM-dd")

End Module
