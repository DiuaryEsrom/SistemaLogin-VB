Imports System.Data.SqlClient
Imports System.Configuration

Public Class DatabaseHelper
    Private ReadOnly _connectionString As String

    Public Sub New()
        _connectionString = ConfigurationManager.ConnectionStrings("LoginConnection").ConnectionString
    End Sub

    Public Function TestarConexao() As Boolean
        Using connection As New SqlConnection(_connectionString)
            Try
                connection.Open()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Public Function ExecutarConsulta(query As String, parametros As List(Of SqlParameter)) As DataTable
        Dim dataTable As New DataTable()

        Using connection As New SqlConnection(_connectionString)
            Using command As New SqlCommand(query, connection)
                If parametros IsNot Nothing Then
                    command.Parameters.AddRange(parametros.ToArray())
                End If

                connection.Open()
                Using adapter As New SqlDataAdapter(command)
                    adapter.Fill(dataTable)
                End Using
            End Using
        End Using

        Return dataTable
    End Function

    Public Function ExecutarComando(query As String, parametros As List(Of SqlParameter)) As Integer
        Using connection As New SqlConnection(_connectionString)
            Using command As New SqlCommand(query, connection)
                If parametros IsNot Nothing Then
                    command.Parameters.AddRange(parametros.ToArray())
                End If

                connection.Open()
                Return command.ExecuteNonQuery()
            End Using
        End Using
    End Function

    Public Function ObterScalar(query As String, parametros As List(Of SqlParameter)) As Object
        Using connection As New SqlConnection(_connectionString)
            Using command As New SqlCommand(query, connection)
                If parametros IsNot Nothing Then
                    command.Parameters.AddRange(parametros.ToArray())
                End If

                connection.Open()
                Return command.ExecuteScalar()
            End Using
        End Using
    End Function
End Class