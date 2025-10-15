Public Class Persona


    Private _idPersona As Integer
    Private _nombre As String
    Private _Apellido1 As String
    Private _Apellido2 As String
    Private _Nacionalidad As String
    Private _FechaNacimiento As Date
    Private _telefono As String



    Public Sub New()
    End Sub

    Public Sub New(id As Integer, nombre As String, apellido As String, nacionalidad As String, fechaNacimiento As Date, telefono As String)
        Me.IdPersona = id
        Me.Nombre = nombre
        Me.Apellido1 = apellido
        Me.Nacionalidad = nacionalidad
        Me.FechaNacimiento = fechaNacimiento
        Me.Telefono = telefono
    End Sub

    Public Property IdPersona As Integer
        Get
            Return _idPersona
        End Get
        Set(value As Integer)
            _idPersona = value
        End Set
    End Property

    Public Property Nombre As String
        Get
            Return _nombre
        End Get
        Set(value As String)
            _nombre = value
        End Set
    End Property

    Public Property Apellido1 As String
        Get
            Return _Apellido1
        End Get
        Set(value As String)
            _Apellido1 = value
        End Set
    End Property
    Public Sub New(apellido2 As String)
        Me.Apellido2 = apellido2
    End Sub
    Public Property Nacionalidad As String
        Get
            Return _Nacionalidad
        End Get
        Set(value As String)
            _Nacionalidad = value
        End Set
    End Property

    Public Property FechaNacimiento As Date
        Get
            Return _FechaNacimiento
        End Get
        Set(value As Date)
            _FechaNacimiento = value
        End Set
    End Property

    Public Property Telefono As String
        Get
            Return _telefono
        End Get
        Set(value As String)
            _telefono = value
        End Set
    End Property


    Public Property Apellido2 As String
        Get
            Return Apellido2
        End Get
        Set(value As String)
            Apellido2 = value
        End Set
    End Property

End Class