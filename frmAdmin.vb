Public Class frmAdmin
    Private _usuarioAtual As Usuario
    Private _gerenciador As New GerenciadorUsuarios()

    Public Sub New(usuario As Usuario)
        InitializeComponent()
        _usuarioAtual = usuario
        ConfigurarInterface()
        CarregarUsuarios()
    End Sub

    Private Sub ConfigurarInterface()
        Me.Text = "Painel Administrativo - " & _usuarioAtual.Username
        lblUsuario.Text = "Administrador: " & _usuarioAtual.Username
    End Sub

    Private Sub CarregarUsuarios()
        Try
            dgvUsuarios.DataSource = _gerenciador.ObterTodosUsuarios()
            dgvUsuarios.Columns("Password").Visible = False
            dgvUsuarios.Columns("Email").Visible = False
            dgvUsuarios.Columns("DataCriacao").HeaderText = "Data Criação"
        Catch ex As Exception
            MessageBox.Show("Erro ao carregar usuários: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnExcluir_Click(sender As Object, e As EventArgs) Handles btnExcluir.Click
        If dgvUsuarios.CurrentRow Is Nothing Then
            MessageBox.Show("Selecione um usuário para excluir!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim id As Integer = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells("Id").Value)
        Dim username As String = dgvUsuarios.CurrentRow.Cells("Username").Value.ToString()

        If username = _usuarioAtual.Username Then
            MessageBox.Show("Você não pode excluir seu próprio usuário!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show($"Excluir o usuário '{username}'?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                If _gerenciador.ExcluirUsuario(id) Then
                    MessageBox.Show("Usuário excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    CarregarUsuarios()
                End If
            Catch ex As Exception
                MessageBox.Show("Erro ao excluir usuário: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnEditar_Click(sender As Object, e As EventArgs) Handles btnEditar.Click
        If dgvUsuarios.CurrentRow Is Nothing Then
            MessageBox.Show("Selecione um usuário para editar!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim username As String = dgvUsuarios.CurrentRow.Cells("Username").Value.ToString()
        Dim novoSenha As String = InputBox($"Digite a nova senha para '{username}':", "Editar Usuário")

        If String.IsNullOrEmpty(novoSenha) Then Return

        Try
            Dim usuarios As List(Of Usuario) = _gerenciador.ObterTodosUsuarios()
            Dim usuario As Usuario = usuarios.FirstOrDefault(Function(u) u.Username = username)

            If usuario IsNot Nothing Then
                usuario.Password = novoSenha
                If _gerenciador.AtualizarUsuario(usuario) Then
                    MessageBox.Show("Senha alterada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    CarregarUsuarios()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("Erro ao editar usuário: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SairToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SairToolStripMenuItem.Click
        Application.Exit()
    End Sub

    Private Sub TrocarUsuárioToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TrocarUsuárioToolStripMenuItem.Click
        Me.Close()
        Dim loginForm As New frmLogin()
        loginForm.Show()
    End Sub

    Private Sub SobreToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SobreToolStripMenuItem.Click
        MessageBox.Show("Sistema de Login Administrativo v1.0" & vbCrLf & "Desenvolvido em VB.NET", "Sobre", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub GerenciarUsuáriosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GerenciarUsuáriosToolStripMenuItem.Click
        CarregarUsuarios()
    End Sub
End Class