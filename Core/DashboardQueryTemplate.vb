Module DashboardQueryTemplate
    Function LastSevenDay(column As String) As String
        Return $" {column} >= DATEADD(day, -7, GETDATE()) "
    End Function

    Function ThisWeek(column As String) As String
        Return $" {column} >= DATEADD(week, -1, GETDATE()) "
    End Function

    Function ThisMonth(column As String) As String
        Return $" {column} >= DATEADD(month, DATEDIFF(month, 0, GETDATE()), 0)"
    End Function
End Module
