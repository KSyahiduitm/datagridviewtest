Public Class Vehicle
    Inherits BusinessEntity
    Private i_make, i_brand, i_type, i_description, i_plate, i_customerId As String

    Sub New()
        i_make = ""
        i_brand = ""
        i_type = ""
        i_description = ""
        i_plate = ""
        i_customerId = ""
    End Sub

    Overrides Sub ParseCSVLine(ByRef values() As String)
        Throw New NotImplementedException()
    End Sub
End Class
