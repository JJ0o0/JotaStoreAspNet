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
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129015409_CriacaoInicial'
)
BEGIN
    CREATE TABLE [cliente] (
        [cod_cliente] int NOT NULL IDENTITY,
        [nome] nvarchar(max) NULL,
        [cep] int NULL,
        [rua] nvarchar(max) NULL,
        [numerocasa] int NULL,
        CONSTRAINT [PK_cliente] PRIMARY KEY ([cod_cliente])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129015409_CriacaoInicial'
)
BEGIN
    CREATE TABLE [email] (
        [cod_email] int NOT NULL,
        [email] nvarchar(max) NULL,
        [cod_cliente] int NULL,
        CONSTRAINT [PK_email] PRIMARY KEY ([cod_email])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129015409_CriacaoInicial'
)
BEGIN
    CREATE TABLE [tb_ate_atendimento] (
        [ate_id] int NOT NULL IDENTITY,
        [datatendimento] datetime2 NULL,
        [cod_cliente] int NULL,
        [fuc_id] int NULL,
        CONSTRAINT [PK_tb_ate_atendimento] PRIMARY KEY ([ate_id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129015409_CriacaoInicial'
)
BEGIN
    CREATE TABLE [tb_est_estoque] (
        [est_id] int NOT NULL IDENTITY,
        [est_quantidade] int NULL,
        [fuc_id] int NULL,
        [prod_id] int NULL,
        CONSTRAINT [PK_tb_est_estoque] PRIMARY KEY ([est_id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129015409_CriacaoInicial'
)
BEGIN
    CREATE TABLE [tb_fuc_funcionarios] (
        [fuc_id] int NOT NULL IDENTITY,
        [fuc_nome] nvarchar(max) NULL,
        [fuc_salario] float NULL,
        [fuc_cargo] nvarchar(max) NULL,
        [fuc_datacontratacao] datetime2 NULL,
        CONSTRAINT [PK_tb_fuc_funcionarios] PRIMARY KEY ([fuc_id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129015409_CriacaoInicial'
)
BEGIN
    CREATE TABLE [tb_prod_produto] (
        [prod_id] int NOT NULL IDENTITY,
        [prod_nome] nvarchar(max) NULL,
        [prod_descricao] nvarchar(max) NULL,
        [prod_precoDeVenda] float NULL,
        [prod_qtd] int NULL,
        CONSTRAINT [PK_tb_prod_produto] PRIMARY KEY ([prod_id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129015409_CriacaoInicial'
)
BEGIN
    CREATE TABLE [telefone] (
        [cod_telefone] int NOT NULL,
        [numero] nvarchar(max) NULL,
        [cod_cliente] int NULL,
        CONSTRAINT [PK_telefone] PRIMARY KEY ([cod_telefone])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129015409_CriacaoInicial'
)
BEGIN
    CREATE TABLE [tb_cop_compra] (
        [cop_id] int NOT NULL IDENTITY,
        [cop_datacompra] datetime2 NULL,
        [cod_cliente] int NULL,
        [prod_id] int NULL,
        [ate_id] int NULL,
        CONSTRAINT [PK_tb_cop_compra] PRIMARY KEY ([cop_id]),
        CONSTRAINT [FK_tb_cop_compra_cliente_cod_cliente] FOREIGN KEY ([cod_cliente]) REFERENCES [cliente] ([cod_cliente]),
        CONSTRAINT [FK_tb_cop_compra_tb_ate_atendimento_ate_id] FOREIGN KEY ([ate_id]) REFERENCES [tb_ate_atendimento] ([ate_id]),
        CONSTRAINT [FK_tb_cop_compra_tb_prod_produto_prod_id] FOREIGN KEY ([prod_id]) REFERENCES [tb_prod_produto] ([prod_id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129015409_CriacaoInicial'
)
BEGIN
    CREATE INDEX [IX_tb_cop_compra_ate_id] ON [tb_cop_compra] ([ate_id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129015409_CriacaoInicial'
)
BEGIN
    CREATE INDEX [IX_tb_cop_compra_cod_cliente] ON [tb_cop_compra] ([cod_cliente]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129015409_CriacaoInicial'
)
BEGIN
    CREATE INDEX [IX_tb_cop_compra_prod_id] ON [tb_cop_compra] ([prod_id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129015409_CriacaoInicial'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261129015409_CriacaoInicial', N'10.0.11');
END;

COMMIT;
GO
