# Deseulance Auction API

API em .NET 8 com EF Core e SQL Server, estruturada em camadas inspiradas no projeto anexado:

- **Auction.Api**: controllers, Swagger e configuracao da aplicacao
- **Auction.Core**: entidades, DTOs, interfaces e validacoes
- **Auction.Data**: DbContext, mapeamentos EF Core e repositorios
- **Auction.Service**: regras de negocio
- **Auction.IoC**: injecao de dependencia e configuracao do EF Core

## Requisitos atendidos

Com base no PDF do desafio, a API contempla:

- CRUD de leilao
- listagem de leiloes disponiveis para exibicao no site
- listagem de lotes ativos por leilao
- cadastro de usuario para participar dos lances
- registro de lance por lote
- encerramento de leilao
- exibicao de resultados com vencedor e valor vencedor por lote

## Regras de negocio implementadas

- incremento minimo de **R$ 50,00** por lance
- nao permite lance em leilao encerrado
- nao permite o usuario cobrir o proprio lance vencedor
- nao permite lance em lote inativo
- ao encerrar o leilao, os lotes vinculados sao marcados como inativos

## Observacoes sobre o banco

O mapeamento foi feito com base no arquivo `DataBase.sql`, respeitando os nomes das tabelas e colunas:

- Auction
- AuctionBid
- Lot
- StatusAuction
- UserClient

### Sugestao de carga inicial

Para facilitar os testes, inserir os status abaixo:

```sql
INSERT INTO StatusAuction (Name) VALUES ('Draft');
INSERT INTO StatusAuction (Name) VALUES ('Open');
INSERT INTO StatusAuction (Name) VALUES ('Closed');
```

## Como executar

1. Criar o banco executando o script `DataBase.sql`.
2. Ajustar a connection string `ConnectionStrings:SqlServer` em `Auction.Api/appsettings.json`.
3. Restaurar os pacotes NuGet.
4. Definir `Auction.Api` como projeto de inicializacao.
5. Executar a solucao.
6. Acessar o Swagger em `/swagger`.

## Endpoints principais

### Leiloes

- `POST /api/auctions`
- `PUT /api/auctions/{idAuction}`
- `DELETE /api/auctions/{idAuction}`
- `GET /api/auctions`
- `GET /api/auctions/{idAuction}`
- `GET /api/auctions/available`
- `POST /api/auctions/{idAuction}/close`
- `GET /api/auctions/{idAuction}/results`

### Lotes

- `POST /api/lots`
- `GET /api/lots/auction/{auctionId}/active`

### Usuarios

- `POST /api/users/register`

### Lances

- `POST /api/bids`

## Exemplo de lance

```json
{
  "userClientId": 1,
  "auctionId": 1,
  "lotId": 1,
  "value": 150.00
}
```

## Observacao

Neste ambiente eu nao consegui compilar e validar a solucao localmente porque o SDK do .NET nao esta disponivel no container. Mesmo assim, deixei a estrutura completa do projeto, os arquivos organizados e o codigo pronto para restaurar os pacotes e abrir no Visual Studio ou via `dotnet` em uma maquina com o SDK instalado.
