# IG.WebApi

API completa na versão .NET 10.

## Endpoints de produtos

### Buscar produtos por nome

`GET /api/produtos/buscar?nome={texto}`

- Retorna os produtos cujo nome contém o texto informado em `nome`.
- A busca não diferencia maiúsculas de minúsculas (`cafe`, `CAFE` e `Cafe` encontram o mesmo produto).
- Acentuação depende da collation do banco de dados: com collation insensível a acentos (por exemplo, `_CI_AI`), `cafe` também encontra `Café`; com collation sensível a acentos, não encontra.
- Os resultados são ordenados por nome e incluem `nomeFornecedor`.
- Resposta `200`: `{ "success": true, "data": [ ...produtos ] }`. Nenhum produto encontrado retorna lista vazia com `200`.
- Resposta `400`: `{ "success": false, "errors": [ "Informe o nome do produto para a busca" ] }` quando `nome` não é informado, é vazio ou contém apenas espaços.
- Requer autenticação (herdada do `[Authorize]` de `ProdutosController`); sem autenticação, responde `401`.
- Não há paginação: todos os produtos correspondentes são retornados.
