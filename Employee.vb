Public Class Employee
    Private _kpi, i_strId, i_Role, i_Name As String
    Private yearly As Decimal
    Private i_StartHour, i_EndHour, i_Dob As DateTime


    Public Property name As String
        Get
            Return i_Name
        End Get
        Set(value As String)
            i_Name = value
        End Set
    End Property

    Public Property dob As String
        Get
            Return i_Dob.ToString()
        End Get
        Set(value As String)
            If Not DateTime.TryParse(value, i_Dob) Then
                MessageBox.Show("Error parsing date")
                Return
            End If
        End Set
    End Property

    Public Property role As String
        Get
            Return i_Role
        End Get
        Set(value As String)
            i_Role = value
        End Set
    End Property
    Public Property employeeID As String
        Get
            Return i_strId
        End Get
        Set(value As String)
            i_strId = value
        End Set
    End Property
    Public Property overtimeRate As Decimal

    Public Property startHour As DateTime
        Get
            Return i_StartHour
        End Get
        Set(value As DateTime)
            i_StartHour = value
        End Set
    End Property

    Public Property endHour As DateTime
        Get
            Return i_EndHour
        End Get
        Set(value As DateTime)
            i_EndHour = value
        End Set
    End Property

    Public ReadOnly Property strWorkingHours As String
        Get
            Return i_EndHour.Subtract(i_StartHour).ToString()
        End Get
    End Property

    Public Property rateHour As Decimal
        Get

        End Get
        Set(value As Decimal)

        End Set
    End Property

    Public Property kpi As String
        Get
            Return _kpi
        End Get
        Set(value As String)
            _kpi = value
        End Set
    End Property

End Class
