Public Class Parts
    Inherits BusinessEntity

    Private i_PartName, i_Description, i_Provider As String
    Private i_Quantity As Integer
    Private i_UnitPrice As Decimal


    'CSV header
    'i_PartName,i_Description,i_Provider,i_Quantity,i_UnitPrice

    ' blank constructor for initialization
    Sub New()
        i_PartName = String.Empty
        i_Description = String.Empty
        i_Provider = String.Empty
        i_Quantity = 0
        i_UnitPrice = 0D
    End Sub

    Public Sub ParseFromCSVLine(ByRef cols As String())
        i_PartName = cols(0)
        i_Description = cols(1)
        i_Provider = cols(2)
        i_Quantity = Integer.Parse(cols(3))
        i_UnitPrice = Decimal.Parse(cols(4))
    End Sub

    Public Overrides Sub ParseCSVLine(ByRef values() As String)
        Throw New NotImplementedException()
    End Sub

    Public Property partName As String
        Get
            Return i_PartName
        End Get
        Set(value As String)
            i_PartName = value
        End Set
    End Property

    Public Property description As String
        Get
            Return i_Description
        End Get
        Set(value As String)
            i_Description = value
        End Set
    End Property

    Public Property quantity As Integer
        Get
            Return i_Quantity
        End Get
        Set(value As Integer)
            i_Quantity = value
        End Set
    End Property

    Public Property unitPrice As Decimal
        Get
            Return i_UnitPrice
        End Get
        Set(value As Decimal)
            i_UnitPrice = value
        End Set
    End Property

    Public Property provider As String
        Get
            Return i_Provider
        End Get
        Set(value As String)
            i_Provider = value
        End Set
    End Property
End Class
