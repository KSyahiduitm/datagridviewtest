Public Class Job
    Inherits BusinessEntity

    Private i_JobNo As String
    Private i_Status As JobStatus
    Private i_Date_Start, i_Date_End As Date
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

    Public Property Date_Start As Date
        Get
            Return i_Date_Start
        End Get
        Set(value As Date)
            i_Date_Start = value
        End Set
    End Property

    Public Property Date_End As Date
        Get
            Return i_Date_End
        End Get
        Set(value As Date)
            i_Date_End = value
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

    Public Overrides Sub ParseCSVLine(ByRef values() As String)
        Throw New NotImplementedException()
    End Sub
End Class


Public Enum JobStatus
    Pending
    InProgress
    Completed
    Cancelled
End Enum
