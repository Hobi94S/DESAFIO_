# Gerenciador de Despesas Domésticas

O Gerenciador de Despesas Domésticas é um sistema full-stack para gerenciamento de despesas residenciais. Ele permite que uma casa cadastre pessoas, crie transações de receita e despesa, e consulte totais financeiros individuais e gerais com armazenamento persistente em SQLite.

## Funcionalidades

- Criar, listar e excluir pessoas.
- Criar e listar transações financeiras.
- Aplicar regras de negócio no backend.
- Excluir uma pessoa e excluir suas transações em cascata.
- Relatar totais por pessoa e totais gerais.
- Incluir pessoas sem transações no relatório de totais.
- Interface React responsiva com estados de carregamento, vazio, sucesso e erro.
- Testes automatizados de backend para as regras de negócio exigidas.
- Testes de frontend para formatação importante e comportamento do formulário de transações.

## Tecnologias

Backend:

- .NET 8
- C#
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- xUnit
- Swagger/OpenAPI em desenvolvimento

Frontend:

- React
- TypeScript
- Vite
- React Router
- Fetch API
- Vitest e Testing Library
- CSS responsivo

## Arquitetura

O backend mantém controllers enxutos. Controllers recebem requisições HTTP e delegam o comportamento da aplicação para services. Services aplicam regras de negócio e validações, repositories isolam o acesso ao Entity Framework Core, e DTOs mantêm os contratos da API separados das entidades do banco de dados.

Pastas importantes do backend:

- `Controllers`: endpoints REST da API.
- `Services`: regras de negócio e fluxos da aplicação.
- `Repositories`: consultas ao banco de dados e operações de persistência.
- `Data`: contexto do EF Core e configuração de entidades.
- `Entities`: modelos de domínio persistidos.
- `DTOs`: contratos de requisição e resposta da API.
- `Validators`: regras de validação das requisições.
- `Exceptions`: tipos de exceção da aplicação.
- `Middleware`: tratamento centralizado de erros em JSON.
- `Mappings`: conversão de entidade para DTO.
- `Migrations`: migrations do esquema SQLite.

O frontend isola a comunicação com o backend em `src/services`. Componentes de página chamam esses services, renderizam estados de feedback e fazem validação leve no cliente para melhorar a experiência do usuário. O backend continua sendo a fonte de verdade para todas as regras de negócio.

Pastas importantes do frontend:

- `components`: layout, feedback, diálogo e estados vazios compartilhados.
- `pages`: páginas Pessoas, Transações e Totais.
- `services`: chamadas tipadas à API usando `fetch`.
- `types`: contratos TypeScript compartilhados da API.
- `hooks`: estado reutilizável de carregamento assíncrono.
- `utils`: auxiliares de moeda, saldo e erros da API.
- `styles`: CSS responsivo da aplicação.
- `test`: configuração do Vitest.

## Estrutura de Pastas

```text
.
|-- HomeExpenseManager.sln
|-- README.md
|-- package.json
|-- .editorconfig
|-- .gitignore
|-- backend
|   |-- Controllers
|   |-- Data
|   |   |-- Configurations
|   |   |-- AppDbContext.cs
|   |   `-- AppDbContextFactory.cs
|   |-- DTOs
|   |-- Entities
|   |-- Exceptions
|   |-- Mappings
|   |-- Middleware
|   |-- Migrations
|   |-- Repositories
|   |-- Services
|   |-- Validators
|   |-- Properties
|   |-- HomeExpenseManager.Api.csproj
|   |-- Program.cs
|   |-- appsettings.json
|   `-- appsettings.Development.json
|-- backend.Tests
|   |-- HomeExpenseManager.Tests.csproj
|   |-- ServiceTestFixture.cs
|   |-- TotalsReportTests.cs
|   `-- TransactionBusinessRulesTests.cs
`-- frontend
    |-- index.html
    |-- package-lock.json
    |-- package.json
    |-- tsconfig.json
    |-- tsconfig.node.json
    |-- vite.config.ts
    |-- .env.example
    `-- src
        |-- components
        |-- hooks
        |-- pages
        |-- services
        |-- styles
        |-- test
        |-- types
        |-- utils
        |-- App.tsx
        |-- main.tsx
        `-- vite-env.d.ts
```

## Pré-requisitos

- .NET 8 SDK
- Node.js 20 ou mais recente
- npm
- Opcional: CLI `dotnet-ef` para comandos manuais de migration

Instale a CLI do EF Core se ela ainda não estiver disponível:

```bash
dotnet tool install --global dotnet-ef
```

## Instalação do Backend

A partir da raiz do repositório:

```bash
dotnet restore HomeExpenseManager.sln
cd backend
dotnet ef database update
dotnet run
```

A API executa em:

- `http://localhost:5000`
- `https://localhost:5001`

O Swagger fica disponível em desenvolvimento em:

```text
http://localhost:5000/swagger
```

O banco SQLite padrão é criado como `backend/home_expenses.db`. O arquivo é ignorado pelo Git porque é dado de runtime.

## Migration Automática do Banco de Dados

A API chama `Database.MigrateAsync()` durante a inicialização somente quando `ASPNETCORE_ENVIRONMENT=Development`. Isso mantém o esquema SQLite local alinhado sem permitir que ambientes de produção ou não desenvolvimento alterem o banco silenciosamente na inicialização.

Comando manual de migration para ambientes que não são de desenvolvimento:

```bash
dotnet ef database update --project backend/HomeExpenseManager.Api.csproj
```

Criar uma migration futura:

```bash
cd backend
dotnet ef migrations add MigrationName
```

## Instalação do Frontend

A partir da raiz do repositório:

```bash
npm run frontend:install
npm run dev
```

Ou a partir da pasta do frontend:

```bash
cd frontend
npm install
npm run dev
```

O app Vite executa em:

```text
http://localhost:5173
```

O frontend lê a URL base da API de `VITE_API_BASE_URL`. Copie o arquivo de exemplo se precisar sobrescrever o padrão:

```bash
cd frontend
cp .env.example .env
```

Valor padrão:

```text
VITE_API_BASE_URL=http://localhost:5000/api
```

## Execução dos Testes

Testes do backend:

```bash
dotnet test HomeExpenseManager.sln
```

Testes do frontend:

```bash
npm test
```

Build de produção do frontend:

```bash
npm run build
```

## Endpoints da API

### Pessoas

`GET /api/people`

Retorna todas as pessoas cadastradas.

`POST /api/people`

Cria uma pessoa.

Corpo da requisição:

```json
{
  "name": "Ana",
  "age": 34
}
```

`DELETE /api/people/{id}`

Exclui uma pessoa. As transações associadas são excluídas em cascata.

### Transações

`GET /api/transactions`

Retorna todas as transações com o nome da pessoa relacionada.

`POST /api/transactions`

Cria uma transação.

Corpo da requisição:

```json
{
  "description": "Salário",
  "amount": 4000,
  "type": "Income",
  "personId": 1
}
```

Valores de tipo da transação:

- `Expense`
- `Income`

Respostas:

- `201 Created` quando a transação é criada.
- `400 Bad Request` para erros de validação, como descrição em branco, valor inválido, mais de duas casas decimais ou valor de enum inválido.
- `404 Not Found` quando `personId` não referencia uma pessoa existente.
- `409 Conflict` ao tentar criar receita para menor de idade.

### Totais

`GET /api/totals`

Retorna uma linha por pessoa mais os totais gerais.

Formato da resposta:

```json
{
  "people": [
    {
      "personId": 1,
      "personName": "Ana",
      "totalIncome": 4000,
      "totalExpenses": 1200,
      "balance": 2800
    }
  ],
  "overallIncome": 4000,
  "overallExpenses": 1200,
  "overallBalance": 2800
}
```

## Formato de Erro

Todos os erros tratados da aplicação usam um formato JSON consistente:

```json
{
  "status": 400,
  "title": "Erro de validação",
  "message": "Não foi possível criar a transação.",
  "errors": {
    "amount": ["O valor deve ser maior que zero."]
  }
}
```

## Regras de Negócio

- O nome da pessoa é obrigatório e não pode conter apenas espaços em branco.
- A idade da pessoa é obrigatória e não pode ser negativa.
- A descrição da transação é obrigatória.
- O valor da transação deve ser maior que zero.
- O valor da transação usa `decimal` no backend.
- O valor da transação pode ter no máximo duas casas decimais.
- Os valores das transações são armazenados no SQLite como centavos inteiros pela coluna `AmountInCents`, enquanto DTOs da API e código de domínio continuam usando `decimal`.
- O tipo da transação é um enum fortemente tipado e é serializado como string.
- Valores numéricos inválidos de enum são rejeitados pela configuração JSON da API.
- Valores inválidos de enum também são rejeitados pela validação no nível de service.
- Uma transação deve referenciar uma pessoa existente.
- Uma transação que referencia pessoa inexistente retorna `404 Not Found`.
- Uma pessoa menor de 18 anos só pode ter transações de despesa.
- Tentar criar receita para menor de idade retorna `409 Conflict`.
- Excluir uma pessoa exclui todas as transações relacionadas por meio do relacionamento no banco de dados.
- Os totais incluem pessoas sem transações.
- Os totais são projetados por consultas do Entity Framework e agregam centavos inteiros no SQLite para evitar desvio de precisão.

## Restrições do Banco de Dados

O banco de dados reforça as principais invariantes além da validação da API:

- `People.Age >= 0`
- `length(trim(People.Name)) > 0`
- `Transactions.AmountInCents > 0`
- `length(trim(Transactions.Description)) > 0`
- `Transactions.Type IN ('Expense', 'Income')`

## CORS

O backend permite origens locais do Vite em localhost ou 127.0.0.1 usando as portas 5173 a 5179. O Vite pode mudar de 5173 para 5174 se a primeira porta já estiver em uso.

- `http://localhost:5173`
- `http://localhost:5174`
- `http://127.0.0.1:5173`

## Premissas e Decisões Técnicas

- Editar e excluir transações não foram implementados intencionalmente porque estão fora do escopo exigido.
- A API é a fonte de verdade para validação e regras de negócio. A validação do frontend existe apenas para feedback mais rápido ao usuário.
- SQLite é o banco de dados padrão para manter o desenvolvimento local simples e persistente.
- Arquivos de banco de dados de runtime não são versionados.
- O endpoint de totais faz agregação por pessoa em uma projeção do EF Core sobre centavos inteiros e depois calcula os totais do relatório a partir das linhas projetadas.
- O frontend usa a Fetch API do navegador em vez de Axios para manter poucas dependências.
- A formatação em real brasileiro é feita com `Intl.NumberFormat` no frontend; valores numéricos brutos são armazenados no banco de dados.

## Capturas de Tela

Adicione capturas de tela aqui depois de executar a aplicação localmente:

- Página Pessoas
- Página Transações
- Página Totais

## Possíveis Melhorias Futuras

- Filtro de transações por pessoa e tipo.
- Controles de ordenação para tabelas.
- Paginação para históricos grandes de transações.
- Dados iniciais disponíveis somente em desenvolvimento.
- Docker Compose para executar backend e frontend juntos.
- Mais testes de componentes do frontend.
- Endpoint de health check.

## Checklist Final

- [x] Código-fonte completo do backend.
- [x] Código-fonte completo do frontend.
- [x] Configuração do banco SQLite.
- [x] Configurações de entidades e relacionamento no EF Core.
- [x] Migration inicial.
- [x] Migration automática durante a inicialização da API.
- [x] Endpoints para criar, listar e excluir pessoas.
- [x] Exclusão em cascata para transações de uma pessoa.
- [x] Endpoints para criar e listar transações.
- [x] Transação de receita para menor de idade bloqueada no backend.
- [x] Valor inválido de transação bloqueado no backend.
- [x] Pessoa inexistente da transação bloqueada no backend.
- [x] Enum de transação fortemente tipado.
- [x] Resposta de erro da API consistente.
- [x] Middleware centralizado de tratamento de exceções.
- [x] CORS para desenvolvimento local do frontend.
- [x] Endpoint de totais com pessoas que não possuem transações.
- [x] Totais gerais de receitas, despesas e saldo.
- [x] Página Pessoas responsiva.
- [x] Página Transações responsiva com proteção visual para receita de menor de idade.
- [x] Página Totais responsiva.
- [x] Formatação em real brasileiro.
- [x] Testes xUnit de backend para as regras de negócio exigidas.
- [x] Testes Vitest de frontend quando prático.
- [x] Documentação raiz no README.
- [x] `.gitignore`.
- [x] `.editorconfig`.
- [x] Exemplo de configuração de ambiente.
