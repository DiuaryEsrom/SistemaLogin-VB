Imports System.Data.SqlClient
Imports System.IO

Public Class GerenciadorUsuarios
    Private _dbHelper As New DatabaseHelper()

    Public Sub New()
        ' Verificar e criar a tabela se necessário
        VerificarECriarTabela()
    End Sub

    Private Sub VerificarECriarTabela()
        Try
            ' Primeiro tenta criar o banco se não existir
            CriarBancoSeNaoExistir()

            ' Depois verifica se a tabela existe
            Dim checkTableQuery As String = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Usuarios'"
            Dim tableExists As Integer = Convert.ToInt32(_dbHelper.ObterScalar(checkTableQuery, Nothing))

            If tableExists = 0 Then
                ' Tabela não existe, vamos criá-la
                CriarTabelaUsuarios()
                InserirUsuariosPadrao()
            End If

        Catch ex As Exception
            ' Se deu erro, tenta criar tudo do zero
            Try
                CriarBancoETabelaCompleto()
            Catch ex2 As Exception
                ' Se ainda der erro, usa modo memória
            End Try
        End Try
    End Sub

    Private Sub CriarBancoSeNaoExistir()
        Try
            ' String de conexão master (sem database específico)
            Dim masterConnString As String = "Data Source=(LocalDB)\MSSQLLocalDB;Integrated Security=True;Connect Timeout=30"

            Using connection As New SqlConnection(masterConnString)
                connection.Open()

                ' Verificar se o banco existe
                Dim checkDbCommand As New SqlCommand("SELECT COUNT(*) FROM sys.databases WHERE name = 'LoginDB'", connection)
                Dim dbExists As Integer = Convert.ToInt32(checkDbCommand.ExecuteScalar())

                If dbExists = 0 Then
                    ' Criar banco de dados
                    Dim createDbCommand As New SqlCommand("CREATE DATABASE LoginDB", connection)
                    createDbCommand.ExecuteNonQuery()
                End If

                connection.Close()
            End Using

        Catch ex As Exception
            ' Ignora erro se não conseguir criar banco
        End Try
    End Sub

    Private Sub CriarBancoETabelaCompleto()
        Try
            CriarBancoSeNaoExistir()

            ' Agora criar a tabela no banco correto
            Dim createTableQuery As String = "
            IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Usuarios' AND xtype='U')
            CREATE TABLE Usuarios (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                Username NVARCHAR(50) NOT NULL UNIQUE,
                Password NVARCHAR(100) NOT NULL,
                Perfil NVARCHAR(20) NOT NULL DEFAULT 'Usuario',
                Ativo BIT NOT NULL DEFAULT 1,
                DataCriacao DATETIME NOT NULL DEFAULT GETDATE(),
                Email NVARCHAR(100) NULL
            )"

            _dbHelper.ExecutarComando(createTableQuery, Nothing)

            ' Inserir usuários padrão
            InserirUsuariosPadrao()

        Catch ex As Exception
            ' Ignora erro
        End Try
    End Sub

    Private Sub CriarTabelaUsuarios()
        Try
            Dim createTableQuery As String = "
            CREATE TABLE Usuarios (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                Username NVARCHAR(50) NOT NULL UNIQUE,
                Password NVARCHAR(100) NOT NULL,
                Perfil NVARCHAR(20) NOT NULL DEFAULT 'Usuario',
                Ativo BIT NOT NULL DEFAULT 1,
                DataCriacao DATETIME NOT NULL DEFAULT GETDATE(),
                Email NVARCHAR(100) NULL
            )"

            _dbHelper.ExecutarComando(createTableQuery, Nothing)
        Catch ex As Exception
            ' Ignora erro
        End Try
    End Sub

    Private Sub InserirUsuariosPadrao()
        Try
            Dim insertQueries As String() = {
                "IF NOT EXISTS (SELECT * FROM Usuarios WHERE Username = 'admin') INSERT INTO Usuarios (Username, Password, Perfil, Email) VALUES ('admin', 'admin123', 'Administrador', 'admin@sistema.com')",
                "IF NOT EXISTS (SELECT * FROM Usuarios WHERE Username = 'usuario') INSERT INTO Usuarios (Username, Password, Perfil, Email) VALUES ('usuario', 'user123', 'Usuario', 'usuario@sistema.com')",
                "IF NOT EXISTS (SELECT * FROM Usuarios WHERE Username = 'joao') INSERT INTO Usuarios (Username, Password, Perfil, Email) VALUES ('joao', '123456', 'Usuario', 'joao@email.com')"
            }

            For Each query In insertQueries
                _dbHelper.ExecutarComando(query, Nothing)
            Next

        Catch ex As Exception
            ' Ignora erro de inserção
        End Try
    End Sub

    Public Function ValidarLogin(username As String, password As String) As Usuario
        Try
            ' Forçar verificação da tabela
            VerificarECriarTabela()

            Dim query As String = "SELECT Id, Username, Password, Perfil, Ativo, DataCriacao, Email FROM Usuarios WHERE Username = @Username AND Password = @Password AND Ativo = 1"

            Dim parametros As New List(Of SqlParameter) From {
                New SqlParameter("@Username", username),
                New SqlParameter("@Password", password)
            }

            Dim dataTable As DataTable = _dbHelper.ExecutarConsulta(query, parametros)

            If dataTable.Rows.Count > 0 Then
                Dim row As DataRow = dataTable.Rows(0)
                Return New Usuario With {
                    .Id = Convert.ToInt32(row("Id")),
                    .Username = row("Username").ToString(),
                    .Password = row("Password").ToString(),
                    .Perfil = row("Perfil").ToString(),
                    .Ativo = Convert.ToBoolean(row("Ativo")),
                    .DataCriacao = Convert.ToDateTime(row("DataCriacao")),
                    .Email = If(row.IsNull("Email"), "", row("Email").ToString())
                }
            End If

            Return Nothing

        Catch ex As Exception
            ' Se der erro no banco, tenta validar com usuários em memória
            Return ValidarLoginMemoria(username, password)
        End Try
    End Function

    Private Function ValidarLoginMemoria(username As String, password As String) As Usuario
        ' Usuários em memória para emergência
        Dim usuarios As New List(Of Usuario) From {
            New Usuario("admin", "admin123", "Administrador", "admin@sistema.com") With {.Id = 1, .Ativo = True},
            New Usuario("usuario", "user123", "Usuario", "usuario@sistema.com") With {.Id = 2, .Ativo = True},
            New Usuario("joao", "123456", "Usuario", "joao@email.com") With {.Id = 3, .Ativo = True}
        }

        Return usuarios.FirstOrDefault(Function(u) u.Username = username AndAlso u.Password = password AndAlso u.Ativo)
    End Function

    Public Function ObterTodosUsuarios() As List(Of Usuario)
        Dim usuarios As New List(Of Usuario)()
        Try
            VerificarECriarTabela() ' Forçar verificação

            Dim query As String = "SELECT Id, Username, Perfil, Ativo, DataCriacao, Email FROM Usuarios ORDER BY Username"
            Dim dataTable As DataTable = _dbHelper.ExecutarConsulta(query, Nothing)

            For Each row As DataRow In dataTable.Rows
                usuarios.Add(New Usuario With {
                    .Id = Convert.ToInt32(row("Id")),
                    .Username = row("Username").ToString(),
                    .Perfil = row("Perfil").ToString(),
                    .Ativo = Convert.ToBoolean(row("Ativo")),
                    .DataCriacao = Convert.ToDateTime(row("DataCriacao")),
                    .Email = If(row.IsNull("Email"), "", row("Email").ToString())
                })
            Next

        Catch ex As Exception
            ' Se der erro, retorna usuários em memória
            usuarios.Add(New Usuario("admin", "admin123", "Administrador", "admin@sistema.com") With {.Id = 1, .Ativo = True})
            usuarios.Add(New Usuario("usuario", "user123", "Usuario", "usuario@sistema.com") With {.Id = 2, .Ativo = True})
            usuarios.Add(New Usuario("joao", "123456", "Usuario", "joao@email.com") With {.Id = 3, .Ativo = True})
        End Try

        Return usuarios
    End Function

    Public Function AdicionarUsuario(usuario As Usuario) As Boolean
        Try
            ' Forçar a criação da tabela se não existir
            VerificarECriarTabela()

            Dim query As String = "INSERT INTO Usuarios (Username, Password, Perfil, Email, Ativo) VALUES (@Username, @Password, @Perfil, @Email, @Ativo)"

            Dim parametros As New List(Of SqlParameter) From {
                New SqlParameter("@Username", usuario.Username),
                New SqlParameter("@Password", usuario.Password),
                New SqlParameter("@Perfil", usuario.Perfil),
                New SqlParameter("@Email", If(String.IsNullOrEmpty(usuario.Email), DBNull.Value, usuario.Email)),
                New SqlParameter("@Ativo", usuario.Ativo)
            }

            Dim result As Integer = _dbHelper.ExecutarComando(query, parametros)
            Return result > 0

        Catch ex As Exception
            ' Se der erro no banco, retorna false
            Return False
        End Try
    End Function

    Public Function AtualizarUsuario(usuario As Usuario) As Boolean
        Try
            Dim query As String

            If String.IsNullOrEmpty(usuario.Password) Then
                ' Atualizar sem alterar senha
                query = "UPDATE Usuarios SET Username = @Username, Perfil = @Perfil, Ativo = @Ativo, Email = @Email WHERE Id = @Id"
            Else
                ' Atualizar com nova senha
                query = "UPDATE Usuarios SET Username = @Username, Password = @Password, Perfil = @Perfil, Ativo = @Ativo, Email = @Email WHERE Id = @Id"
            End If

            Dim parametros As New List(Of SqlParameter) From {
                New SqlParameter("@Id", usuario.Id),
                New SqlParameter("@Username", usuario.Username),
                New SqlParameter("@Perfil", usuario.Perfil),
                New SqlParameter("@Ativo", usuario.Ativo),
                New SqlParameter("@Email", If(String.IsNullOrEmpty(usuario.Email), DBNull.Value, usuario.Email))
            }

            If Not String.IsNullOrEmpty(usuario.Password) Then
                parametros.Add(New SqlParameter("@Password", usuario.Password))
            End If

            Dim result As Integer = _dbHelper.ExecutarComando(query, parametros)
            Return result > 0
        Catch ex As Exception
            ' Se der erro no banco, retorna false
            Return False
        End Try
    End Function

    Public Function ExcluirUsuario(id As Integer) As Boolean
        Try
            Dim query As String = "DELETE FROM Usuarios WHERE Id = @Id"
            Dim parametros As New List(Of SqlParameter) From {
                New SqlParameter("@Id", id)
            }

            Dim result As Integer = _dbHelper.ExecutarComando(query, parametros)
            Return result > 0
        Catch ex As Exception
            ' Se der erro no banco, retorna false
            Return False
        End Try
    End Function

    Public Function VerificarUsernameExistente(username As String, Optional excludeId As Integer = 0) As Boolean
        Try
            Dim query As String = "SELECT COUNT(*) FROM Usuarios WHERE Username = @Username"

            If excludeId > 0 Then
                query &= " AND Id != @ExcludeId"
            End If

            Dim parametros As New List(Of SqlParameter) From {
                New SqlParameter("@Username", username)
            }

            If excludeId > 0 Then
                parametros.Add(New SqlParameter("@ExcludeId", excludeId))
            End If

            Dim count As Integer = Convert.ToInt32(_dbHelper.ObterScalar(query, parametros))
            Return count > 0
        Catch ex As Exception
            ' Se der erro, verifica na memória
            Dim usuarios As List(Of Usuario) = ObterTodosUsuarios()
            Return usuarios.Any(Function(u) u.Username = username AndAlso u.Id <> excludeId)
        End Try
    End Function
End Class