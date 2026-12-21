---
# Perfil de stack da plataforma (pasta profiles/). Sem esta linha, a stack é deduzida pelos arquivos do repositório.
stack: dotnet
# Opcional: substitui os comandos do perfil.
# build: dotnet build IG.WebAPI.sln
# test: dotnet test
---

# Constitution: IG.WebApi

## Sobre o projeto

API ASP.NET Core para operações de cadastro e consulta de fornecedores, produtos e endereços, com autenticação baseada em ASP.NET Core Identity. Glossário: fornecedor é quem fornece produtos; produto é um item associado a um fornecedor; endereço é o endereço cadastral do fornecedor.

## Arquitetura

- Solução `IG.WebAPI.sln`, organizada em três projetos:
  - `src/DevIO.Api`: endpoints, ViewModels, configuração da aplicação, Identity e composição de dependências.
  - `src/DevIO.Business`: entidades, interfaces, serviços, notificações e validações de negócio.
  - `src/DevIO.Data`: persistência EF Core, mapeamentos e repositórios.
- Dependências permitidas: `DevIO.Api` → `DevIO.Business` e `DevIO.Data`; `DevIO.Data` → `DevIO.Business`; `DevIO.Business` não depende dos outros projetos.
- Mantenha controllers focados em HTTP e deixe regras de negócio nos serviços.

## Convenções

- Preserve os nomes e a organização existentes: `Controllers`, `ViewModels`, `Configuration`, `Services`, `Models`, `Interfaces` (o diretório atual está nomeado `Intefaces`), `Context`, `Mappings` e `Repository`.
- Use AutoMapper para conversão entre entidades e ViewModels, FluentValidation para validações de negócio e Entity Framework Core com SQL Server para persistência.
- Registre serviços e repositórios por injeção de dependência. Retorne erros de negócio pelo `INotificador` e pelo formato de resposta compartilhado em `MainController`; valide `ModelState` nos endpoints.

## Testes

- A solução não possui projetos de teste atualmente. Ao criar testes, mantenha-os em um projeto separado e cubra regras de negócio e comportamento novo ou alterado; não introduza acesso de rede ou banco de dados real em testes unitários.

## Proibido

- Não edite migrations existentes; gere uma nova migration para mudanças no modelo de dados.
- Não altere contratos HTTP públicos sem aprovação e planejamento de compatibilidade.
- Não adicione pacotes ou dependências sem aprovação.
- Não inclua segredos, credenciais ou dados sensíveis no repositório.

## Definição de pronto

- A solução compila com `dotnet build IG.WebAPI.sln`.
- Os testes existentes ou adicionados para a mudança passam com `dotnet test`.
- Atualize o README quando a mudança introduzir configuração ou alterar contratos de API.
