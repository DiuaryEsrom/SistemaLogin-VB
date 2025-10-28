Public Class frmPrincipal
    Private _usuarioAtual As Usuario

    Public Sub New(usuario As Usuario)
        InitializeComponent()
        _usuarioAtual = usuario
        ConfigurarInterface()
    End Sub

    Private Sub ConfigurarInterface()
        Me.Text = "Sistema - Usuário: " & _usuarioAtual.Username
        lblUsuario.Text = "Logado como: " & _usuarioAtual.Username & " (" & _usuarioAtual.Perfil & ")"
        lblData.Text = "Data: " & DateTime.Now.ToString("dd/MM/yyyy")

        If _usuarioAtual.Perfil <> "Administrador" Then
            AdministraçãoToolStripMenuItem.Visible = False
        End If
    End Sub

    Private Sub SairToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SairToolStripMenuItem.Click
        If MessageBox.Show("Deseja sair do sistema?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Private Sub TrocarUsuárioToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TrocarUsuárioToolStripMenuItem.Click
        Me.Close()
        Dim loginForm As New frmLogin()
        loginForm.Show()
    End Sub

    Private Sub SobreToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SobreToolStripMenuItem.Click
        MessageBox.Show("Sistema de Login v1.0" & vbCrLf & "Desenvolvido em VB.NET", "Sobre", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        lblHora.Text = "Hora: " & DateTime.Now.ToString("HH:mm:ss")
    End Sub

    Private Sub frmPrincipal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Start()
    End Sub

    Private Sub GerenciarUsuáriosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GerenciarUsuáriosToolStripMenuItem.Click
        MessageBox.Show("Funcionalidade de gerenciamento de usuários em desenvolvimento!", "Em Desenvolvimento", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class