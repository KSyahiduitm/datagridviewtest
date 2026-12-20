Public Class Customer
    Inherits BusinessEntity
    Private i_Name, i_PhoneNo, i_IdentificationNumber, i_CustomerId As String

    Sub New()
        i_Name = ""
        i_PhoneNo = ""
        i_IdentificationNumber = ""
        i_CustomerId = ""
    End Sub

    Public Overrides Sub ParseCSVLine(ByRef values() As String)
        Throw New NotImplementedException()
    End Sub

    Public Property name As String
        Get
            Return i_Name
        End Get
        Set(value As String)
            i_Name = value
        End Set
    End Property

    Public Property phoneNo As String
        Get
            Return i_PhoneNo
        End Get
        Set(value As String)
            i_PhoneNo = value
        End Set
    End Property

    Public Property identificationNumber As String
        Get
            Return i_IdentificationNumber
        End Get
        Set(value As String)
            i_IdentificationNumber = value
        End Set
    End Property

    ' for internal use only for privacy compliance
    Public Property customerId As String
        Get
            Return i_CustomerId
        End Get
        Set(value As String)
            i_CustomerId = value
        End Set
    End Property



End Class
