Imports System.Data.SqlClient

Public Class frmLogin
    Private _gerenciador As New GerenciadorUsuarios()

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If String.IsNullOrEmpty(txtUsuario.Text) OrElse String.IsNullOrEmpty(txtSenha.Text) Then
            MessageBox.Show("Preencha todos os campos!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim usuario As Usuario = _gerenciador.ValidarLogin(txtUsuario.Text, txtSenha.Text)

        If usuario IsNot Nothing Then
            Me.Hide()

            If usuario.Perfil = "Administrador" Then
                Dim formAdmin As New frmAdmin(usuario)
                formAdmin.Show()
            Else
                Dim formPrincipal As New frmPrincipal(usuario)
                formPrincipal.Show()
            End If
        Else
            MessageBox.Show("Usuário ou senha inválidos!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtSenha.Clear()
            txtUsuario.Focus()
        End If
    End Sub

    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click
        If MessageBox.Show("Deseja realmente sair?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Private Sub chkMostrarSenha_CheckedChanged(sender As Object, e As EventArgs) Handles chkMostrarSenha.CheckedChanged
        txtSenha.UseSystemPasswordChar = Not chkMostrarSenha.Checked
    End Sub

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtSenha.UseSystemPasswordChar = True
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        MessageBox.Show("Credenciais para teste:" & vbCrLf & vbCrLf &
                        "Administrador:" & vbCrLf &
                        "Usuário: admin" & vbCrLf &
                        "Senha: admin123" & vbCrLf & vbCrLf &
                        "Usuário Comum:" & vbCrLf &
                        "Usuário: usuario" & vbCrLf &
                        "Senha: user123", "Ajuda", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class