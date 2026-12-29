Public Class Employee

    ' Valid values matching CK_Employee_EmployeeStatus
    Public Const STATUS_FULL_TIME As String = "full-time"
    Public Const STATUS_PART_TIME As String = "part-time"
    Public Const STATUS_INTERN As String = "intern"
    Public Const STATUS_DISMISSED As String = "dismissed"

    Public Property EmployeeID As String
    Public Property EmployeeRole As String
    Public Property EmployeeDepartment As String
    Public Property EmployeeIC As String
    Public Property EmployeeDOB As DateTime
    Public Property EmployeeLName As String
    Public Property EmployeeFName As String
    Public Property EmployeeStartDate As DateTime
    Public Property EmployeeKPI As String
    Public Property EmployeeAddress As String
    Public Property EmployeeStatus As String = STATUS_FULL_TIME
    Public Property EmployeePhone As String
    Public Property EmployeeEmail As String

    ' Optional: empty constructor (useful for serialization / data binding)
    Public Sub New()
    End Sub

    ' Optional: parameterized constructor for required (NOT NULL) columns
    Public Sub New(employeeID As String,
                   employeeRole As String,
                   employeeDepartment As String,
                   employeeIC As String,
                   employeeDOB As DateTime,
                   employeeLName As String,
                   employeeFName As String,
                   employeeStartDate As DateTime,
                   employeePhone As String,
                   Optional employeeStatus As String = STATUS_FULL_TIME)
        Me.EmployeeID = employeeID
        Me.EmployeeRole = employeeRole
        Me.EmployeeDepartment = employeeDepartment
        Me.EmployeeIC = employeeIC
        Me.EmployeeDOB = employeeDOB
        Me.EmployeeLName = employeeLName
        Me.EmployeeFName = employeeFName
        Me.EmployeeStartDate = employeeStartDate
        Me.EmployeePhone = employeePhone
        Me.EmployeeStatus = employeeStatus
    End Sub

    ' Optional: convenience property for display
    Public ReadOnly Property FullName As String
        Get
            Return $"{EmployeeFName} {EmployeeLName}".Trim()
        End Get
    End Property

End Class