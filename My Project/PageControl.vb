Module PageControl
    Private current As Form = My.Application.ApplicationContext.MainForm
    Private history As Stack(Of Form)

    ' do not use this for forms that is one use only i.e. data entry
    Sub OpenNewPage(ByRef newPage As Form)
        history.Push(current)
        newPage.ShowAsync()
        current.Hide()
    End Sub

    Sub GoBack()
        Dim temp As Form

        If history.TryPop(temp) Then
            history.Pop().ShowAsync()
            current.Hide()
            current = temp
        End If
    End Sub

    Sub OnLoad(ByRef mainMenu As Form)
        current = mainMenu
    End Sub


End Module
