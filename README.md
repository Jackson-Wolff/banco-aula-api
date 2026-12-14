# BancoAula API — Sistema de Gestão Bancária

API RESTful desenvolvida em **.NET / C#**, **Entity Framework Core** e **SQL Server** para gestão de agências, clientes, contas bancárias, movimentações financeiras, empréstimos com Tabela Price e cartões de crédito.

## Tecnologias Utilizadas

- **.NET / ASP.NET Core Web API**
- **Entity Framework Core** (Code First + Migrations)
- **SQL Server**
- **Swagger / OpenAPI**
- Tratamento global de exceções padronizado com **RFC 7807 (`ProblemDetails`)**

## Arquitetura do Projeto

```text
Banco Aula/
├── database/
│   └── script_banco.sql         # Script SQL idempotente gerado pelo EF Core
└── src/
    └── BancoAula.Api/
        ├── Controllers/         # Endpoints REST
        ├── Data/                # BancoContext e configurações EF Core
        ├── Dtos/                # Contratos de entrada e saída
        ├── Exceptions/          # Exceções de domínio (404, 409, 422)
        ├── Middlewares/         # ExceptionHandlingMiddleware (ProblemDetails)
        ├── Migrations/          # Histórico de migrations
        ├── Models/              # Entidades e Enums
        ├── Repositories/        # Acesso a dados
        ├── Services/            # Regras de negócio
        └── Program.cs           # Configuração de DI, Swagger e Pipeline
## Regras de Negocio Implementadas
- CPF unico por cliente e encerramento de conta apenas com saldo zerado.
- Validacao de saldo insuficiente no saque e transferencias atomicas entre contas.
- Analise automatica de emprestimos (saldo >= 10% do solicitado) com Tabela Price a 2% a.m.
- Emissao de cartao de credito, compras parceladas, fatura e bloqueio/desbloqueio.

## Tratamento Global de Erros
- Padronizacao RFC 7807 (ProblemDetails) via ExceptionHandlingMiddleware.
- Retornos HTTP semanticos: 400 (Validacao), 404 (Nao Encontrado), 409 (Conflito) e 422 (Regra de Negocio).

## Modelo de Dados e Script SQL
- Persistencia via Entity Framework Core e SQL Server com precisao decimal(12,2) e enums em texto.
- Script idempotente disponivel em database/script_banco.sql.

## Fluxo Git e Versionamento
- Organizacao baseada em Git Flow com branches main, develop e branches especificas por funcionalidade.

## Autor
- Desenvolvido por Jackson Luis Wolff � Projeto Final Back End .NET.
