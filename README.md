# IG.WebApi

API completa na versão .NET 10.

## Verificação de saúde

`GET /health`

- Verifica somente a disponibilidade da aplicação. Não consulta o SQL Server nem outras dependências externas.
- Não exige autenticação nem autorização.
- Resposta `200 OK` com `Content-Type: text/plain` e corpo `Healthy` quando a API está disponível.
- A resposta não contém versão, ambiente, nomes de máquina, cadeias de conexão nem detalhes de exceções.
- Configuração: `AddHealthChecks()` em `ConfigureServices` e `MapHealthChecks("/health")` em `Configure` (`src/DevIO.Api/Startup.cs`). Não há configuração em `appsettings`.
- Se checagens de dependências forem adicionadas no futuro, uma checagem `Unhealthy` responderá `503`. Essas checagens devem ficar em um endpoint separado, como `/health/ready`, em decisão própria.

## Endpoints de fornecedores

### Listar fornecedores (lista completa, sem alteração)

`GET /api/Fornecedores`

- Mantém o contrato atual: retorna a lista completa de fornecedores como array na raiz da resposta, sem paginação.
- Nenhuma alteração de contrato foi feita neste endpoint. A mudança de formato depende de aprovação e plano de compatibilidade com os clientes existentes.

### Listar fornecedores paginados

`GET /api/Fornecedores/paginados?page={int}&pageSize={int}`

- `page`: página solicitada, inteiro maior ou igual a 1. Padrão: `1`.
- `pageSize`: quantidade de itens por página, inteiro entre 1 e 100. Padrão: `20`. Valores acima de 100 são rejeitados com `400`, não ajustados.
- Ordenação fixa: por nome e, em caso de empate, por id. Assim, páginas consecutivas não repetem nem omitem fornecedores enquanto a base não muda.
- Resposta `200`:

```json
{
  "success": true,
  "data": {
    "itens": [ ...fornecedores ],
    "paginaAtual": 1,
    "tamanhoPagina": 20,
    "totalItens": 45,
    "totalPaginas": 3
  }
}
```

- `totalPaginas` é `0` quando não há fornecedores. Página além da última retorna `200` com `itens` vazio e os metadados reais, sem `404`.
- Resposta `400` para `page` ou `pageSize` não inteiros, vazios, fora da faixa ou com página grande demais: `{ "success": false, "errors": [ "O parâmetro pageSize deve estar entre 1 e 100" ] }`.
- Não há filtros: todos os fornecedores são paginados. Os itens têm o mesmo formato de `GET /api/Fornecedores`.
- Os metadados são calculados a partir da contagem feita no momento da requisição. Fornecedores criados ou removidos entre duas requisições podem alterar o total de itens e de páginas.

## Endpoints de produtos

### Campo `sku` dos produtos

- Todo produto tem `sku` obrigatório. Mudança de contrato: `POST /api/produtos` passa a exigir `sku`, e `GET /api/produtos` e `GET /api/produtos/{id}` passam a retornar o campo `sku`.
- Normalização antes de validar e gravar: remove espaços no início e no fim, reduz sequências de espaços internos a um único espaço e converte para maiúsculas (cultura invariante). Apenas o caractere espaço é tratado como espaço. O valor retornado é sempre o normalizado.
- Limite: até 50 caracteres após a normalização.
- Unicidade: dentro de cada fornecedor, dois produtos não podem ter o mesmo `sku` (comparado após a normalização). Fornecedores diferentes podem usar o mesmo `sku`.
- Ao cadastrar um produto com `sku` já usado pelo mesmo fornecedor, a resposta é `400` com a mensagem `Já existe um produto com este SKU para o fornecedor`.
- Produtos existentes receberam, na migration `AdicionarSkuProduto`, o próprio `Id` em maiúsculas como `sku`. Por isso, um novo cadastro do mesmo fornecedor com esse texto é rejeitado como duplicado.
- O `fornecedorId` de um produto existente não pode ser alterado na atualização (a atualização por endpoint HTTP ainda não existe).

Exemplo de `POST /api/produtos` com erro de duplicidade:

```json
{
  "success": false,
  "errors": [ "Já existe um produto com este SKU para o fornecedor" ]
}
```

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

### Listar produtos (lista completa, sem alteração)

`GET /api/produtos`

- Mantém o contrato atual: retorna a lista completa de produtos como array na raiz da resposta, sem paginação.
- Nenhuma alteração de contrato foi feita neste endpoint. A mudança de formato depende de aprovação e plano de compatibilidade com os clientes existentes.

### Listar produtos paginados

`GET /api/produtos/paginados?page={int}&pageSize={int}`

- `page`: página solicitada, inteiro maior ou igual a 1. Padrão: `1`.
- `pageSize`: quantidade de itens por página, inteiro entre 1 e 100. Padrão: `20`. Valores acima de 100 são rejeitados com `400`, não ajustados.
- Ordenação fixa: por nome e, em caso de empate, por id. Assim, páginas consecutivas não repetem nem omitem produtos enquanto a base não muda.
- Resposta `200`:

```json
{
  "success": true,
  "data": {
    "itens": [ ...produtos com nomeFornecedor ],
    "paginaAtual": 1,
    "tamanhoPagina": 20,
    "totalItens": 45,
    "totalPaginas": 3
  }
}
```

- `totalPaginas` é `0` quando não há produtos. Página além da última retorna `200` com `itens` vazio e os metadados reais, sem `404`.
- Resposta `400` para `page` ou `pageSize` não inteiros, vazios, fora da faixa ou com página grande demais: `{ "success": false, "errors": [ "O parâmetro pageSize deve estar entre 1 e 100" ] }`.
- Requer nenhuma autenticação (`AllowAnonymous`).
- Os metadados são calculados a partir da contagem feita no momento da requisição. Produtos criados ou removidos entre duas requisições podem alterar o total de itens e de páginas.
