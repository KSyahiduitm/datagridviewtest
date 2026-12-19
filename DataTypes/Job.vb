Public Class Job
    Private i_JobNo As String
    Private i_Status As JobStatus
    Private i_Date As Date
    Private i_Preliminary, i_JobDescription, i_FinalComments As String

    Public Property JobNo As String
        Get
            Return i_JobNo
        End Get
        Set(value As String)
            i_JobNo = value
        End Set
    End Property

    Public Property Status As JobStatus
        Get
            Return i_Status
        End Get
        Set(value As JobStatus)
            i_Status = value
        End Set
    End Property

    Public Property JobDate As Date
        Get
            Return i_Date
        End Get
        Set(value As Date)
            i_Date = value
        End Set
    End Property

    Public Property Preliminary As String
        Get
            Return i_Preliminary
        End Get
        Set(value As String)
            i_Preliminary = value
        End Set
    End Property

    Public Property JobDescription As String
        Get
            Return i_JobDescription
        End Get
        Set(value As String)
            i_JobDescription = value
        End Set
    End Property

    Public Property FinalComments As String
        Get
            Return i_FinalComments
        End Get
        Set(value As String)
            i_FinalComments = value
        End Set
    End Property

End Class


Public Enum JobStatus
    Pending
    InProgress
    Completed
    Cancelled
End Enum
