# 🎮 GameStore API

Uma API RESTful desenvolvida com **.NET** moderno e **C#**, focada no gerenciamento de um catálogo de jogos.

Este projeto foi construído para demonstrar a aplicação de boas práticas de desenvolvimento de software, arquitetura limpa em APIs e uso de recursos avançados do framework .NET.

---

## Tecnologias e Ferramentas

* **C#** (Utilizando recursos modernos como Records e Primary Constructors)
* **.NET 10** (Minimal APIs)
* **Entity Framework Core** (ORM)
* **SQLite** (Banco de dados relacional leve)
* **FluentValidation** (Validação robusta de dados de entrada)
* **Dependency Injection** (Injeção de dependência nativa do .NET)

## Funcionalidades

A API oferece operações completas de CRUD (Create, Read, Update, Delete) para o gerenciamento de jogos:

* **GET /games**: Lista todos os jogos cadastrados.
* **GET /games/{id}**: Busca um jogo específico por ID.
* **POST /games**: Cadastra um novo jogo (com validação de dados).
* **PUT /games/{id}**: Atualiza os dados de um jogo existente.
* **DELETE /games/{id}**: Remove um jogo do banco de dados.
* **Mapeamento de Gêneros**: Relacionamento entre Jogos e Gêneros (RPG, Fighting, Sports, etc.).

---

## - Conceitos e Padrões Aplicados

Durante o desenvolvimento, foquei em manter o código limpo, testável e fácil de manter. Abaixo, alguns destaques técnicos:

### 1. Minimal APIs
Utilizei a abordagem de Minimal APIs (introduzida no .NET 6+) para criar endpoints mais leves e performáticos, sem a verbosidade dos Controllers tradicionais.

### 2. DTOs (Data Transfer Objects) e Records
Para separar as entidades de domínio (banco de dados) do que é exposto para o usuário, utilizei o padrão **DTO**.
* Uso de `record` do C# para garantir imutabilidade e sintaxe concisa.
* Exemplo: `CreateGameDto`, `GameSummaryDto`.

### 3. Validação com FluentValidation
Ao invés de sujar as classes de modelo com `DataAnnotations`, isolei as regras de validação usando a biblioteca **FluentValidation**.
* Regras aplicadas: Campos obrigatórios, limites de caracteres e validação de preços mínimos.

### 4. Extension Methods (Mappers)
Para evitar acoplamento com bibliotecas externas como AutoMapper em um projeto deste escopo, criei meus próprios métodos de extensão (`ToEntity`, `ToGameSummaryDto`) para converter Entidades em DTOs e vice-versa de forma eficiente.

### 5. Repository Pattern (Simplificado via Extensions)
A lógica de configuração de dados foi isolada em uma classe de extensão (`DataExtensions.cs`), mantendo o `Program.cs` limpo e organizado.

---

## Como Rodar o Projeto

### Pré-requisitos
* [.NET SDK](https://dotnet.microsoft.com/download) instalado.
* Editor de código (VS Code ou Visual Studio).

### Passo a Passo

1.  **Clone o repositório:**
    ```bash
    git clone https://github.com/oJotaaa/GameStore.git
    cd GameStore
    ```

2.  **Restaure as dependências:**
    ```bash
    dotnet restore
    ```

3.  **Execute as migrações (para criar o banco SQLite):**
    ```bash
    dotnet ef database update
    ```
    *(Nota: Certifique-se de ter o `dotnet-ef` instalado globalmente ou rode através do bundle).*

4.  **Rode a aplicação:**
    ```bash
    dotnet run --project GameStore.Api
    ```

5.  **Teste a API:**
    Utilize o arquivo `games.http` incluído no projeto (se estiver usando VS Code) ou ferramentas como Postman/Insomnia para fazer requisições para `http://localhost:5187`.

---

## 📂 Estrutura do Projeto

```text
GameStore.Api/
├── Data/              # Contexto do Banco de Dados (EF Core) e Migrations
├── Dtos/              # Objetos de Transferência de Dados (Input/Output)
├── Endpoints/         # Definição das Rotas da API (Minimal API)
├── Entities/          # Classes de Domínio (Game, Genre)
├── Mapping/           # Métodos de Extensão para conversão de objetos
└── Validations/       # Regras de validação de negócios