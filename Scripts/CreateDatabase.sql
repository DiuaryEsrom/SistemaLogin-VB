CREATE DATABASE [LoginDB]
GO

USE [LoginDB]
GO

CREATE TABLE [dbo].[Usuarios](
    [Id] [int] IDENTITY(1,1) PRIMARY KEY,
    [Username] [nvarchar](50) NOT NULL UNIQUE,
    [Password] [nvarchar](100) NOT NULL,
    [Perfil] [nvarchar](20) NOT NULL DEFAULT 'Usuario',
    [Ativo] [bit] NOT NULL DEFAULT 1,
    [DataCriacao] [datetime] NOT NULL DEFAULT GETDATE(),
    [Email] [nvarchar](100) NULL
)
GO

INSERT INTO Usuarios (Username, Password, Perfil, Email) VALUES 
('admin', 'admin123', 'Administrador', 'admin@sistema.com'),
('usuario', 'user123', 'Usuario', 'usuario@sistema.com'),
('joao', '123456', 'Usuario', 'joao@email.com')
GO

SELECT * FROM Usuarios
GO