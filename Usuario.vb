Public Class Usuario
    Public Property Id As Integer
    Public Property Username As String
    Public Property Password As String
    Public Property Perfil As String
    Public Property Ativo As Boolean
    Public Property DataCriacao As DateTime
    Public Property Email As String

    Public Sub New()
    End Sub

    Public Sub New(username As String, password As String, perfil As String, email As String)
        Me.Username = username
        Me.Password = password
        Me.Perfil = perfil
        Me.Email = email
        Me.Ativo = True
        Me.DataCriacao = DateTime.Now
    End Sub
End Class