Public Class MechanicJob ' birdges many mechanics many job relation
    Inherits BusinessEntity

    Private i_JobId, i_StaffNo As String
    Public Overrides Sub ParseCSVLine(ByRef values() As String)
        Throw New NotImplementedException()
    End Sub

    Property jobId As String
        Get
            Return i_JobId
        End Get
        Set(value As String)
            i_JobId = value
        End Set
    End Property

    Property staffNo As String
        Get
            Return i_StaffNo
        End Get
        Set(value As String)
            i_StaffNo = value
        End Set
    End Property

    Sub New(ByVal jobId As String, ByVal staffNo As String)
        Me.jobId = jobId
        Me.staffNo = staffNo
    End Sub

End Class
