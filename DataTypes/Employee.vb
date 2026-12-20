Public Class Employee
    Inherits BusinessEntity

    Private i_kpi, i_strId, i_Department, i_Name, i_password, status As String
    Private i_rateHour, i_OTRate As Decimal
    Private i_StartHour, i_EndHour As TimeOnly
    Private i_Dob As DateOnly

    'CSV header
    'i_strId,i_Name,i_Department,i_Status,i_kpi,i_password,i_rateHour,i_OTRate,i_StartHour,i_EndHour,i_Dob

    ' only for init
    Sub New()
        i_strId = String.Empty
        i_Name = String.Empty
        i_Department = String.Empty
        status = String.Empty
        i_kpi = String.Empty
        i_password = String.Empty
        i_rateHour = 0D
        i_OTRate = 0D
        i_StartHour = TimeOnly.MinValue
        i_EndHour = TimeOnly.MinValue
        i_Dob = DateOnly.MinValue
    End Sub

    Public Overrides Sub ParseCSVLine(ByRef cols() As String)
        i_strId = cols(0)
        i_Name = cols(1)
        i_Department = cols(2)
        status = cols(3)
        i_kpi = cols(4)
        i_password = cols(5)
        i_rateHour = Decimal.Parse(cols(6))
        i_OTRate = Decimal.Parse(cols(7))
        i_StartHour = TimeOnly.Parse(cols(8))
        i_EndHour = TimeOnly.Parse(cols(9))
        If Not DateOnly.TryParse(cols(10), i_Dob) Then
            MessageBox.Show("Error parsing date")
            Return
        End If
    End Sub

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
            If Not DateOnly.TryParse(value, i_Dob) Then
                MessageBox.Show("Error parsing date")
                Return
            End If
        End Set
    End Property

    Public Property Department As String
        Get
            Return i_Department
        End Get
        Set(value As String)
            i_Department = value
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
        Get
            Return i_OTRate
        End Get
        Set(value As Decimal)
            i_OTRate = value
        End Set
    End Property

    Public Property startHour As TimeOnly
        Get
            Return i_StartHour
        End Get
        Set(value As TimeOnly)
            i_StartHour = value
        End Set
    End Property

    Public Property endHour As TimeOnly
        Get
            Return i_EndHour
        End Get
        Set(value As TimeOnly)
            i_EndHour = value
        End Set
    End Property

    Public ReadOnly Property workingHoursLength As TimeSpan
        Get
            Return i_EndHour - (i_StartHour)
        End Get
    End Property

    Public Property rateHour As Decimal
        Get
            Return i_rateHour
        End Get
        Set(value As Decimal)
            i_rateHour = value
        End Set
    End Property

    Public Property otRateHour As Decimal
        Get
            Return Me.rateHour * i_OTRate
        End Get
        ' rate * new_ot_rate
        Set(value As Decimal)
            i_OTRate = value
        End Set
    End Property

    Public Property kpi As String
        Get
            Return i_kpi
        End Get
        Set(value As String)
            i_kpi = value
        End Set
    End Property

    Public ReadOnly Property password As String
        Get
            Return i_password
        End Get
    End Property

End Class
