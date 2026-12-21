# IG.WebApi

API completa na versão .NET 10.

## Produtos

### Buscar produtos por nome

`GET /api/produtos/buscar?nome={texto}`

- Retorna os produtos cujo nome contém `texto` (correspondência parcial).
- A busca não diferencia maiúsculas de minúsculas (ex.: `nome=CAFÉ` encontra `Café`).
- O resultado é uma lista (array) de produtos no mesmo formato de `GET /api/produtos`, ordenada pelo nome do produto. Se nenhum produto corresponder, a lista é vazia.
- Quando `nome` não é informado, ou é vazio ou apenas espaços, a resposta é `400 Bad Request` no formato de erro compartilhado:

```json
{
  "success": false,
  "errors": [ "O parâmetro nome é obrigatório" ]
}
```

Limitações:

- A busca não ignora acentos nem cedilha: `cafe` não encontra `Café`.
- Não há paginação: todos os produtos correspondentes são retornados.
- Produtos inativos e produtos de fornecedores inativos também são retornados.
- O endpoint é público (`[AllowAnonymous]`), como `GET /api/produtos`.

Este endpoint é aditivo e não altera as rotas existentes.

## Testes

```
dotnet test IG.WebAPI.sln
```

Os projetos de teste estão em `tests/` e não acessam rede nem banco de dados.
