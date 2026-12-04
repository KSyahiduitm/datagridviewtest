Imports System.ComponentModel

Public Class DrawableALE
    Private ReadOnly _model As AccountingLineEntry

    <Browsable(False)>
    Public ReadOnly Property Model As AccountingLineEntry
        Get
            Return _model
        End Get
    End Property

    Public Sub New(model As AccountingLineEntry)
        _model = model
    End Sub

    Public ReadOnly Property strFolio As String
        Get
            Return _model.strFolio
        End Get
    End Property

    Public ReadOnly Property strDate As String
        Get
            Return _model.strDate
        End Get
    End Property

    Public ReadOnly Property strAmount As String
        Get
            Return _model.strAmount
        End Get
    End Property

    Public ReadOnly Property strParticulars As String
        Get
            Return _model.strParticulars
        End Get
    End Property
End Class