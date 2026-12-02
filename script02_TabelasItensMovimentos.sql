-- Rodar DEPOIS do script01_TabelaDoacoes.sql
-- ATENÇÃO: remove as colunas Conteudo e EstabelecimentoONG de TB_DOACOES (os dados dessas colunas serão perdidos).
BEGIN TRANSACTION;
ALTER TABLE [TB_DOACOES] DROP COLUMN [Conteudo];

ALTER TABLE [TB_DOACOES] DROP COLUMN [EstabelecimentoONG];

CREATE TABLE [TB_MOVIMENTOS] (
    [idMovimentos] int NOT NULL IDENTITY,
    [Sequencial] varchar(200) NULL,
    [Nome_Doador] varchar(200) NOT NULL,
    [Quantidade] varchar(200) NOT NULL,
    CONSTRAINT [PK_TB_MOVIMENTOS] PRIMARY KEY ([idMovimentos])
);

CREATE TABLE [TB_ITENS] (
    [idItens] int NOT NULL IDENTITY,
    [idDoacao] int NOT NULL,
    [idMovimentos] int NULL,
    [Quantidade_Prevista] varchar(200) NOT NULL,
    [Quantidade_Realizada] varchar(200) NULL,
    [Data_2] date NULL,
    CONSTRAINT [PK_TB_ITENS] PRIMARY KEY ([idItens]),
    CONSTRAINT [FK_TB_ITENS_TB_DOACOES_idDoacao] FOREIGN KEY ([idDoacao]) REFERENCES [TB_DOACOES] ([idDoacao]) ON DELETE CASCADE,
    CONSTRAINT [FK_TB_ITENS_TB_MOVIMENTOS_idMovimentos] FOREIGN KEY ([idMovimentos]) REFERENCES [TB_MOVIMENTOS] ([idMovimentos]) ON DELETE SET NULL
);

CREATE INDEX [IX_TB_ITENS_idDoacao] ON [TB_ITENS] ([idDoacao]);

CREATE INDEX [IX_TB_ITENS_idMovimentos] ON [TB_ITENS] ([idMovimentos]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261130210000_MigracaoItensMovimentos', N'10.0.12');

COMMIT;
GO
