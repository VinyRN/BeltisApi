# 🏗️ Auction API - Arquitetura e Documentação

## 📌 Visão Geral

Este projeto consiste em uma API desenvolvida em **.NET Core** para gerenciamento de leilões (auction), permitindo:

* Cadastro e gestão de leilões
* Cadastro de lotes
* Registro de usuários
* Registro de lances
* Encerramento de leilões
* Consulta de resultados

A solução foi construída seguindo boas práticas de arquitetura em camadas, separando responsabilidades e facilitando manutenção e escalabilidade.

---

## 🧱 Arquitetura

O projeto segue uma arquitetura baseada em **Clean Architecture / Camadas**, organizada da seguinte forma:

```
Auction.Api           → Camada de apresentação (Controllers)
Auction.Core          → Domínio (Interfaces, DTOs, regras)
Auction.Data          → Acesso a dados (EF Core / Repositories)
Auction.Service       → Regras de negócio (Services)
Auction.IoC           → Injeção de dependência (Configuração)
```

---

## 🔹 Camadas

### 1. 🎯 API (Presentation Layer)

Responsável por expor os endpoints REST.

* Controllers
* Validação de entrada
* Orquestração das chamadas para os services

Exemplo:

```csharp
[HttpPost]
public async Task<IActionResult> CreateAuction(CreateAuctionRequestDto dto)
```

---

### 2. 🧠 Core (Domain Layer)

Contém o núcleo do sistema:

* Interfaces (`IService`, `IRepository`)
* DTOs (Request / Response)
* Entidades
* Regras de negócio (quando aplicável)
* Validações (FluentValidation)

👉 Essa camada NÃO depende de nenhuma outra.

---

### 3. 💾 Data (Infrastructure - Data)

Responsável pelo acesso ao banco de dados:

* DbContext (EF Core)
* Repositories
* Mapeamentos

Exemplo:

```csharp
public class AuctionRepository : IAuctionRepository
```

---

### 4. ⚙️ Service (Application Layer)

Onde ficam as regras de negócio:

* Implementação dos Services
* Validações de domínio
* Processamento de regras (ex: lance mínimo, encerramento)

Exemplo:

```csharp
public class BidService : IBidService
```

---

### 5. 🔌 IoC (Inversion of Control)

Responsável por registrar dependências no container:

```csharp
services.AddScoped<IAuctionService, AuctionService>();
services.AddScoped<IAuctionRepository, AuctionRepository>();
```

Também inclui:

* Configuração de settings (`IOptions`)
* Registro de validações

---

## 🗄️ Banco de Dados

Banco: **SQL Server**

Principais tabelas:

* `Auction` → Leilões
* `Lot` → Lotes
* `AuctionBid` → Lances
* `UserClient` → Usuários
* `StatusAuction` → Status do leilão

Relacionamentos principais:

* Auction → Lot (1:N)
* Lot → AuctionBid (1:N)
* User → AuctionBid (1:N)

### Sugestao de carga inicial

Para facilitar os testes, inserir os status abaixo:

```sql
INSERT INTO StatusAuction (Name) VALUES ('Draft');
INSERT INTO StatusAuction (Name) VALUES ('Open');
INSERT INTO StatusAuction (Name) VALUES ('Closed');
```
---

## ⚙️ Funcionalidades

### 📌 Leilão

* Criar leilão
* Listar leilões
* Encerrar leilão

### 📦 Lotes

* Criar lote
* Listar lotes ativos (`IsActive`)

### 👤 Usuário

* Cadastro de usuário para participação

### 💰 Lances

* Registrar lance
* Validação de incremento mínimo (R$50)
* Bloqueio de auto-lance vencedor

### 🏁 Resultado

* Listar vencedores por lote
* Exibir valores finais

---

## 📏 Regras de Negócio

* Incremento mínimo de lance: **R$ 50**
* Não permitir lances em leilões encerrados
* Usuário não pode cobrir seu próprio lance vencedor
* Apenas lotes ativos (`IsActive = true`) aceitam lances

---

## 🔧 Tecnologias Utilizadas

* .NET Core 8+
* Entity Framework Core
* SQL Server
* FluentValidation
* Dependency Injection nativa
* Clean Architecture (adaptada)

---

## ▶️ Como Executar

### 1. Restaurar dependências

```bash
dotnet restore
```

### 2. Atualizar connection string

Arquivo:

```
appsettings.json
```

### 3. Executar aplicação

```bash
dotnet run
```

---

## 📡 Endpoints (Resumo)

| Método | Endpoint             | Descrição       |
| ------ | -------------------- | --------------- |
| POST   | /api/auction         | Criar leilão    |
| GET    | /api/auction         | Listar leilões  |
| POST   | /api/lot             | Criar lote      |
| GET    | /api/lot/{auctionId} | Listar lotes    |
| POST   | /api/bid             | Registrar lance |
| POST   | /api/user            | Criar usuário   |
| POST   | /api/auction/close   | Encerrar leilão |
| GET    | /api/auction/result  | Resultado       |

---

## 📌 Boas Práticas Aplicadas

* Separação de responsabilidades (SRP)
* Injeção de dependência
* DTOs para comunicação externa
* Validação desacoplada (FluentValidation)
* Repositórios para abstração do banco
* Serviços para regras de negócio

---

## 🚀 Melhorias Futuras

* Autenticação (JWT)
* Paginação de resultados
* Logs estruturados (Serilog)
* Testes unitários
* Cache (Redis)
* Versionamento de API

---

## 👨‍💻 Autor

Projeto desenvolvido como desafio técnico com foco em boas práticas de arquitetura e organização de código.

---
