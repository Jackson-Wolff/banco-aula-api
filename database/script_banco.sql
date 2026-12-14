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
    WHERE [MigrationId] = N'20261214010047_InitialCreate'
)
BEGIN
    CREATE TABLE [Agencias] (
        [Id] int NOT NULL IDENTITY,
        [Nome] nvarchar(100) NOT NULL,
        [Cidade] nvarchar(100) NOT NULL,
        CONSTRAINT [PK_Agencias] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261214010047_InitialCreate'
)
BEGIN
    CREATE TABLE [Clientes] (
        [Id] int NOT NULL IDENTITY,
        [Nome] nvarchar(150) NOT NULL,
        [Cpf] nvarchar(14) NOT NULL,
        [Email] nvarchar(150) NOT NULL,
        [Cidade] nvarchar(100) NOT NULL,
        CONSTRAINT [PK_Clientes] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261214010047_InitialCreate'
)
BEGIN
    CREATE TABLE [Contas] (
        [Id] int NOT NULL IDENTITY,
        [ClienteId] int NOT NULL,
        [AgenciaId] int NOT NULL,
        [Numero] nvarchar(20) NOT NULL,
        [Tipo] nvarchar(20) NOT NULL,
        [Saldo] decimal(12,2) NOT NULL,
        [Ativa] bit NOT NULL,
        CONSTRAINT [PK_Contas] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Contas_Agencias_AgenciaId] FOREIGN KEY ([AgenciaId]) REFERENCES [Agencias] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Contas_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261214010047_InitialCreate'
)
BEGIN
    CREATE TABLE [Cartoes] (
        [Id] int NOT NULL IDENTITY,
        [ContaId] int NOT NULL,
        [Numero] nvarchar(16) NOT NULL,
        [NomeImpresso] nvarchar(100) NOT NULL,
        [Limite] decimal(12,2) NOT NULL,
        [LimiteDisponivel] decimal(12,2) NOT NULL,
        [Status] nvarchar(20) NOT NULL,
        [DataEmissao] datetime2 NOT NULL,
        CONSTRAINT [PK_Cartoes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Cartoes_Contas_ContaId] FOREIGN KEY ([ContaId]) REFERENCES [Contas] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261214010047_InitialCreate'
)
BEGIN
    CREATE TABLE [Emprestimos] (
        [Id] int NOT NULL IDENTITY,
        [ClienteId] int NOT NULL,
        [ContaId] int NOT NULL,
        [ValorSolicitado] decimal(12,2) NOT NULL,
        [TaxaJurosMensal] decimal(5,4) NOT NULL,
        [QuantidadeParcelas] int NOT NULL,
        [Status] nvarchar(20) NOT NULL,
        [MotivoRecusa] nvarchar(250) NULL,
        [DataSolicitacao] datetime2 NOT NULL,
        CONSTRAINT [PK_Emprestimos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Emprestimos_Clientes_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Clientes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Emprestimos_Contas_ContaId] FOREIGN KEY ([ContaId]) REFERENCES [Contas] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261214010047_InitialCreate'
)
BEGIN
    CREATE TABLE [Transacoes] (
        [Id] int NOT NULL IDENTITY,
        [ContaId] int NOT NULL,
        [Descricao] nvarchar(200) NOT NULL,
        [Tipo] nvarchar(30) NOT NULL,
        [Valor] decimal(12,2) NOT NULL,
        [DataHora] datetime2 NOT NULL,
        CONSTRAINT [PK_Transacoes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Transacoes_Contas_ContaId] FOREIGN KEY ([ContaId]) REFERENCES [Contas] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261214010047_InitialCreate'
)
BEGIN
    CREATE TABLE [ComprasCartao] (
        [Id] int NOT NULL IDENTITY,
        [CartaoId] int NOT NULL,
        [Descricao] nvarchar(200) NOT NULL,
        [Valor] decimal(12,2) NOT NULL,
        [DataCompra] datetime2 NOT NULL,
        [Paga] bit NOT NULL,
        CONSTRAINT [PK_ComprasCartao] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ComprasCartao_Cartoes_CartaoId] FOREIGN KEY ([CartaoId]) REFERENCES [Cartoes] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261214010047_InitialCreate'
)
BEGIN
    CREATE TABLE [Parcelas] (
        [Id] int NOT NULL IDENTITY,
        [EmprestimoId] int NOT NULL,
        [Numero] int NOT NULL,
        [Valor] decimal(12,2) NOT NULL,
        [DataVencimento] datetime2 NOT NULL,
        [Status] nvarchar(20) NOT NULL,
        [DataPagamento] datetime2 NULL,
        CONSTRAINT [PK_Parcelas] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Parcelas_Emprestimos_EmprestimoId] FOREIGN KEY ([EmprestimoId]) REFERENCES [Emprestimos] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261214010047_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Cartoes_ContaId] ON [Cartoes] ([ContaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261214010047_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Cartoes_Numero] ON [Cartoes] ([Numero]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261214010047_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Clientes_Cpf] ON [Clientes] ([Cpf]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261214010047_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ComprasCartao_CartaoId] ON [ComprasCartao] ([CartaoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261214010047_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Contas_AgenciaId] ON [Contas] ([AgenciaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261214010047_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Contas_ClienteId] ON [Contas] ([ClienteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261214010047_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Contas_Numero] ON [Contas] ([Numero]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261214010047_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Emprestimos_ClienteId] ON [Emprestimos] ([ClienteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261214010047_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Emprestimos_ContaId] ON [Emprestimos] ([ContaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261214010047_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Parcelas_EmprestimoId] ON [Parcelas] ([EmprestimoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261214010047_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Transacoes_ContaId] ON [Transacoes] ([ContaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261214010047_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261214010047_InitialCreate', N'11.0.1');
END;

COMMIT;
GO

