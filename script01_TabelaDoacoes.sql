IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [TB_DOACOES] (
    [idDoacao] int NOT NULL IDENTITY,
    [EnderecoDoador] varchar(200) NOT NULL,
    [Conteudo] varchar(200) NOT NULL,
    [DataPrevisao] date NULL,
    [EstabelecimentoONG] varchar(200) NULL,
    [ConsultaProdutos] varchar(200) NULL,
    [AprovacaoDoacao] varchar(200) NULL DEFAULT 'Pendente',
    CONSTRAINT [PK_TB_DOACOES] PRIMARY KEY ([idDoacao])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261125180000_MigracaoDoacao', N'10.0.12');

COMMIT;
GO
