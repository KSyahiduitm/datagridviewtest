Module PageControl
    Private current As Form = My.Application.ApplicationContext.MainForm
    Private history As New Stack(Of Form)
    Private setState As Boolean = False

    Sub OpenNewPage(newPage As Form)
        history.Push(current)
        current.Hide()
        newPage.Show()
        current = newPage
    End Sub

    Sub GoBack()
        Dim previousPage As Form = Nothing

        If history.TryPop(previousPage) Then
            If current IsNot My.Application.ApplicationContext.MainForm Then
                current.Close()
            Else
                current.Hide()
            End If

            previousPage.Show()
            current = previousPage
        End If
    End Sub

    Sub OnLoad(mainMenu As Form)
        If Not setState Then
            current = mainMenu
            setState = True
        End If
    End Sub
End Module
