# KAN-9: SKU único por fornecedor nos produtos

> Spec aprovada na AI Engineering Platform. Este arquivo é gerado: alterações aqui não mudam o que foi assinado.

- Card: [KAN-9](https://igordaflon.atlassian.net/browse/KAN-9)
- Revisão: 5
- Criticidade: High
- SHA-256: `1e1c4343cc03fefd7856ca62262a616fa48130a3eb71d24953277c05281efe2b`

## Resumo

Incluir o campo Sku em produtos, obrigatório (nvarchar(50) após normalização), único dentro de cada fornecedor e armazenado normalizado, com índice único composto por FornecedorId e Sku. A migration preenche os produtos existentes com o texto em maiúsculas do próprio Id, torna a coluna obrigatória e cria o índice, com reversão. Na atualização, a troca de FornecedorId é rejeitada.

## Problema de negócio

Produtos são identificados hoje apenas pelo nome, que não é único nem estável. A demanda cria um identificador por produto, impede que um mesmo fornecedor tenha dois produtos com o mesmo SKU e permite que fornecedores diferentes usem o mesmo código.

## Escopo

- Adicionar a propriedade Sku à entidade Produto e à tabela Produtos, como texto nvarchar(50) obrigatório.
- Incluir o campo Sku em ProdutoViewModel, no cadastro (POST) e nas consultas de produto (GET).
- Validar a presença do SKU e a unicidade por fornecedor em ProdutoService, nas operações de adicionar e de atualizar.
- Normalizar o SKU (remover espaços nas pontas, reduzir espaços internos e converter para maiúsculas com cultura invariante) antes de validar e gravar.
- Rejeitar, na atualização pelo serviço, a troca do FornecedorId de um produto existente.
- Criar índice único composto por FornecedorId e Sku.
- Criar nova migration em DevIO.Data que adiciona a coluna, preenche os produtos existentes com o texto em maiúsculas do Id, torna a coluna obrigatória e cria o índice, com reversão.
- Traduzir a violação do índice único em gravação concorrente em erro de duplicidade no formato do MainController.
- Adicionar testes unitários de cadastro, duplicidade, reutilização entre fornecedores, normalização, limite de 50 caracteres, troca de fornecedor e atualização no serviço.
- Atualizar o README com a mudança de contrato de produtos.

## Fora do escopo

- Criar endpoint PUT ou outro endpoint HTTP de atualização de produto (decisão do PO).
- Permitir a troca de FornecedorId de um produto existente (decisão do PO).
- Alterar fornecedores, endereços ou seus ViewModels.
- Validar a existência do fornecedor ao cadastrar produto.
- Pesquisa ou filtro de produtos por SKU.
- Unicidade global de SKU entre fornecedores.
- Alterar migrations existentes, inclusive as do DevIO.Api (Identity) e a Initial do DevIO.Data.
- Alterar sistemas que consomem a API (não há consumidores externos, confirmado pelo PO).
- Testes automatizados de integração com SQL Server real (não aceitos pelo PO nesta entrega).
- Corrigir a falha do AutoMapper 10.1.1 no host de testes net10 (verificação HTTP manual, por decisão do PO).
- Alterar a constitution, que diz não haver projetos de teste; isso fica para demanda própria.

## Requisitos funcionais

- **RF-01** Produto ganha a propriedade Sku, texto obrigatório no banco, nvarchar(50). ProdutoViewModel ganha o campo Sku, usado na entrada do cadastro e exibido nas consultas. O mapeamento em AutomapperConfig inclui o campo nos dois sentidos.
- **RF-02** Ao adicionar ou atualizar, o SKU é obrigatório: após a normalização do RF-03 não pode ser vazio nem ter mais de 50 caracteres. O limite e a ausência de formato obrigatório foram confirmados pelo PO.
- **RF-03** O SKU é normalizado antes de validar e persistir: remove espaços no início e no fim, reduz sequências de espaços internos a um único espaço e converte para maiúsculas com cultura invariante. Apenas o caractere espaço é tratado como espaço. O valor armazenado é sempre o normalizado, conforme confirmado pelo PO. A duplicidade é comparada pelo valor normalizado.
- **RF-04** Ao adicionar ou atualizar, o serviço rejeita o produto se outro produto do mesmo fornecedor já tiver o mesmo SKU normalizado. A rejeição é notificada pelo INotificador e nada é persistido.
- **RF-05** Fornecedores diferentes podem cadastrar produtos com o mesmo SKU.
- **RF-06** A tabela Produtos tem índice único composto por FornecedorId e Sku, criado pela nova migration.
- **RF-07** Nova migration em DevIO.Data/Migrations, sem editar migrations existentes, que adiciona a coluna Sku como nvarchar(50), preenche os produtos existentes com o texto do próprio Id em maiúsculas (Guid de 36 caracteres), torna a coluna obrigatória e cria o índice do RF-06. O Id é único, e o valor já está normalizado. O método Down remove o índice e a coluna. Preenchimento confirmado pelo PO.
- **RF-08** Testes unitários em DevIO.Business.Tests cobrem cadastro válido, SKU ausente ou vazio, SKU com mais de 50 caracteres após normalização, duplicidade no mesmo fornecedor (com variação de caixa e espaços), reutilização entre fornecedores e troca de FornecedorId rejeitada na atualização.
- **RF-09** Na atualização feita por ProdutoService.Atualizar, o produto não conflita com o próprio SKU, mas conflita com o SKU de outro produto do mesmo fornecedor. Verificado apenas no serviço, pois não há endpoint HTTP de atualização nesta entrega (decisão do PO).
- **RF-10** Na atualização feita por ProdutoService.Atualizar, o FornecedorId não pode ser alterado. A tentativa é rejeitada, notificada pelo INotificador, e nada é persistido (decisão do PO).

## Requisitos não funcionais

- **RNF-01** Se a violação do índice único ocorrer em gravação concorrente, a API responde 400 com erro de duplicidade no formato do MainController (lista em errors), e não com erro interno. ProdutoRepository, em DevIO.Data, identifica os erros 2601 e 2627 do SQL Server e os traduz em exceção de negócio definida em DevIO.Business. ProdutoService a converte em notificação pelo INotificador.
- **RNF-02** A verificação de duplicidade consulta por FornecedorId e Sku, usando o índice criado.
- **RNF-03** A migration é reversível e não altera migrations existentes.
- **RNF-04** A mudança de contrato HTTP (POST exige sku; GET retorna sku) é documentada no README e publicada somente após aprovação. O PO aprovou a mudança e confirmou que não há consumidores externos.
- **RNF-05** Os testes unitários não acessam rede nem banco real; o repositório é substituído por fake. Não há testes automatizados de integração com SQL Server nesta entrega (decisão do PO). A parte de banco de CA-06, CA-07, CA-08 e CA-15 é verificada manualmente, conforme RNF-06.
- **RNF-06** A verificação manual de CA-01, CA-03, CA-06, CA-07, CA-08, CA-12 e CA-15 (no que se refere a banco e resposta HTTP) é registrada com evidência anexada à spec antes da entrega (decisão do PO).

## Regras de negócio

- **RN-01** Cada produto tem SKU obrigatório.
- **RN-02** Dentro do mesmo fornecedor, dois produtos não podem ter o mesmo SKU, comparado após normalização e sem diferenciar maiúsculas.
- **RN-03** Entre fornecedores diferentes, o mesmo SKU é permitido.
- **RN-04** Na atualização, o produto é comparado aos demais produtos do fornecedor, excluindo a si mesmo.
- **RN-05** Produtos existentes recebem SKU na migration, com o texto em maiúsculas do Id, antes de a coluna ser obrigatória e de o índice único ser criado.
- **RN-06** Um produto não pode trocar de FornecedorId na atualização. A troca é rejeitada (decisão do PO).

## Critérios de aceite

- **CA-01** Dado um produto cadastrado com SKU, quando é consultado por GET /api/produtos/{id}, então a resposta contém o campo sku com o valor normalizado gravado. Verificado manualmente, com evidência anexada à spec. _(verifica RF-01, RF-03, RNF-06; critério 1 do card)_
- **CA-02** Dado um cadastro com SKU ausente ou só com espaços, quando é enviado para adicionar, então é rejeitado por SKU obrigatório, a rejeição é notificada pelo INotificador, nenhum produto é gravado e DevIO.Business.Tests verifica isso. _(verifica RF-02, RN-01, RF-08; critério 2 do card)_
- **CA-03** Dado um produto do fornecedor F com SKU ABC-01, quando um novo produto de F é enviado com o mesmo SKU, então é rejeitado por duplicidade, a rejeição é notificada pelo INotificador e nada é gravado. A regra é verificada em DevIO.Business.Tests (CA-10). A resposta HTTP 400 é verificada manualmente (RNF-06). _(verifica RF-04, RN-02, RNF-06; critério 2 do card)_
- **CA-04** Dado um produto de F com SKU 'abc 01' (gravado como 'ABC 01'), quando um novo produto de F é enviado com SKU '  ABC   01  ', então o SKU é normalizado para 'ABC 01' e o produto é tratado como duplicado. Verificado em DevIO.Business.Tests. _(verifica RF-03, RN-02, RF-08; critério 3 do card)_
- **CA-05** Dado um produto de F com SKU ABC-01, quando ProdutoService.Atualizar é chamado mantendo o próprio SKU, então é aceito; e, quando é chamado com o SKU de outro produto de F, então é rejeitado por duplicidade. Verificado em teste de serviço. _(verifica RF-09, RN-04; critério 4 do card)_
- **CA-06** Dado o índice criado, quando dois produtos do mesmo fornecedor são gravados com o mesmo SKU diretamente no banco, então a segunda gravação é rejeitada pelo banco. Verificado manualmente em banco SQL Server de homologação, com evidência anexada à spec. _(verifica RF-06, RNF-02, RNF-05, RNF-06; critério 5 do card)_
- **CA-07** Dado um banco com produtos sem SKU, quando a migration é aplicada, então cada produto recebe SKU igual ao texto em maiúsculas do seu Id (36 caracteres), a coluna fica obrigatória e o índice é criado sem erro. Verificado manualmente em banco SQL Server de homologação, com evidência anexada à spec. _(verifica RF-07, RN-05, RNF-05, RNF-06; critério 6 do card)_
- **CA-08** Dado a migration aplicada, quando é revertida, então o índice e a coluna Sku são removidos e a migration pode ser aplicada de novo. Verificado manualmente em banco SQL Server de homologação, com evidência anexada à spec. _(verifica RF-07, RNF-03, RNF-05, RNF-06; critério 6 do card)_
- **CA-09** Dado um cadastro válido com SKU, quando é adicionado, então não há notificação de erro e o teste correspondente passa. _(verifica RF-01, RF-02, RF-08; critério 7 do card)_
- **CA-10** Dado um produto de F com SKU X, quando outro produto de F é cadastrado com SKU x, então o teste verifica a rejeição por duplicidade. _(verifica RF-04, RF-08; critério 7 do card)_
- **CA-11** Dado um produto do fornecedor F1 com SKU X, quando um produto do fornecedor F2 é cadastrado com SKU X, então é aceito, e o teste verifica isso. _(verifica RF-05, RN-03, RF-08; critério 7 do card)_
- **CA-12** Dado um SKU com mais de 50 caracteres após a normalização, quando é enviado para adicionar, então é rejeitado e nada é gravado. Verificado em DevIO.Business.Tests. A resposta HTTP 400 é verificada manualmente (RNF-06). _(verifica RF-02, RF-08, RNF-06)_
- **CA-13** Dado um produto de F com SKU X, quando é atualizado com FornecedorId de outro fornecedor, então a atualização é rejeitada pelo serviço, a rejeição é notificada pelo INotificador e nada é gravado. Verificado em DevIO.Business.Tests. _(verifica RN-06, RF-10, RF-08)_
- **CA-14** Dado que a mudança foi entregue, quando o README é revisado, então descreve o campo sku obrigatório no cadastro e no retorno de produtos, e a mudança de contrato. _(verifica RNF-04)_
- **CA-15** Dado dois cadastros concorrentes do mesmo SKU para o mesmo fornecedor, quando o banco rejeita o segundo pelo índice único, então a API responde 400 com erro de duplicidade no formato do MainController, e não com erro interno. A parte de banco e a resposta HTTP são verificadas manualmente, com evidência anexada à spec. _(verifica RNF-01, RF-06, RNF-05, RNF-06)_

## Componentes afetados

- src/DevIO.Business/Models/Produto.cs
- src/DevIO.Business/Models/Entity.cs (Id é Guid)
- src/DevIO.Business/Models/Validations/ProdutoValidation.cs
- src/DevIO.Business/Services/ProdutoService.cs
- src/DevIO.Business/Intefaces/IProdutoRepository.cs
- src/DevIO.Business/Intefaces/IProdutoService.cs
- src/DevIO.Api/ViewModels/ProdutoViewModel.cs
- src/DevIO.Api/Configuration/AutomapperConfig.cs
- src/DevIO.Api/Controllers/ProdutosController.cs
- src/DevIO.Api/Controllers/MainController.cs
- src/DevIO.Data/Mappings/ProdutoMapping.cs (tabela Produtos, PK_Produtos)
- src/DevIO.Data/Context/MeuDbContext.cs
- src/DevIO.Data/Repository/ProdutoRepository.cs
- src/DevIO.Data/Migrations/ (nova migration e MeuDbContextModelSnapshot)
- src/DevIO.Business.Tests/Services/ProdutoServiceTests.cs
- src/DevIO.Api.Tests/ProdutosControllerTests.cs
- README.md

## Restrições

- Não editar migrations existentes; mudanças no modelo exigem nova migration em DevIO.Data/Migrations.
- Contrato HTTP de produtos muda (POST exige sku; GET retorna sku). Aprovado pelo PO, sem consumidores externos.
- DevIO.Business não depende de DevIO.Data: a consulta de duplicidade entra por IProdutoRepository, definido em DevIO.Business; a tradução da exceção fica em DevIO.Data.
- Banco SQL Server com EF Core; a pasta Intefaces é mantida.
- Testes unitários sem rede nem banco real. Sem testes automatizados de integração com SQL Server nesta entrega (decisão do PO).
- CA-01, CA-03, CA-06, CA-07, CA-08, CA-12 e CA-15 são verificados manualmente, com evidência anexada à spec (decisão do PO).
- Sem segredos ou dados sensíveis no repositório.
- Erros de negócio seguem o formato do MainController (BadRequest com lista de errors).

## Premissas

- Cada produto tem FornecedorId obrigatório, pois Produto.FornecedorId é Guid não anulável.
- O Id de Produto é Guid, gerado no construtor de Entity; o texto tem 36 caracteres com hífens.
- O texto do Id usado como SKU dos produtos existentes é gravado em maiúsculas, para atender a normalização do RF-03. O valor continua único e igual ao Id.
- A coluna Sku tem tamanho nvarchar(50), alinhado ao limite de RF-02.
- Produtos são gravados na tabela Produtos, mapeada em ProdutoMapping.
- Os projetos DevIO.Business.Tests e DevIO.Api.Tests existentes são usados para os testes desta demanda; a constitution está desatualizada nesse ponto.
- Premissa adotada sem confirmação: o PO não aceita testes de integração com SQL Server e não indicou outra evidência para CA-06, CA-07, CA-08 e a parte de banco de CA-15; adota-se verificação manual em banco SQL Server de homologação, com a migration aplicada, revertida e reaplicada, e registro anexado à spec.

## Riscos

- Preencher SKU com o Id não tem significado comercial para o fornecedor; o código real precisará de processo próprio depois.
- Um novo cadastro do mesmo fornecedor com SKU igual ao texto do Id de um produto existente será rejeitado como duplicado. Aceito pelo PO, mas precisa ser comunicado.
- Tornar sku obrigatório faz o POST responder 400 a clientes que não enviam o campo. Sem consumidores externos confirmados pelo PO, o impacto é interno.
- Sem endpoint de atualização, RN-04 e RF-09 só são exercitados por teste de serviço até outra demanda criar o PUT.
- Validação no serviço não basta sozinha em concorrência; o índice cobre, mas o erro precisa ser traduzido (RNF-01, CA-15).
- O AutoMapper 10.1.1 falha no host de testes net10 (comentário em ProdutosControllerTests). Por decisão do PO, os critérios HTTP são verificados manualmente.
- Sem testes automatizados de integração com SQL Server, uma regressão na migration ou no índice não é detectada automaticamente; depende da execução manual registrada (RNF-06).
- Os fakes de IProdutoRepository nos dois projetos de teste precisam do novo método.
- A constitution diz que não há projetos de teste, mas o repositório já tem DevIO.Business.Tests e DevIO.Api.Tests.

## Perguntas respondidas

- **Produtos já cadastrados não têm SKU. Confirma o preenchimento proposto (texto do próprio Id do produto, único por construção), ou há outra origem para o código?** Sim — Paula (PO)
- **A demanda pede regra na atualização, mas ProdutosController não tem endpoint de atualização. Criar um PUT nesta entrega, com contrato novo a aprovar, ou manter a regra só no serviço até outra demanda?** manter só no serviço — Paula (PO)
- **Com sku obrigatório, o POST passa a responder 400 sem o campo e o GET passa a incluí-lo. Há consumidores externos da API, e a mudança aditiva com essa obrigatoriedade é aprovada?** Não ha consumidores externos, aprovado — Paula (PO)
- **Confirma o limite de 50 caracteres e a ausência de formato obrigatório para o SKU?** Sim — Paula (PO)
- **Armazenar o SKU já normalizado (sem espaços extras e em maiúsculas) ou manter como digitado? Recomendamos normalizado, porque a unicidade do banco passa a coincidir com a regra independentemente da collation.** Sim, normalizado — Paula (PO)
- **Aceitam-se testes de integração contra SQL Server real, em projeto separado e com banco descartável, para verificar CA-06, CA-07, CA-08 e o cenário concorrente de CA-15? RNF-05 proíbe banco real só nos testes unitários. Se não forem aceitos, qual evidência de homologação o PO aceita para esses critérios?** Não aceita, sem testes integração — Paula (PO)
- **Os critérios que exigem resposta HTTP (CA-01, CA-03, CA-12 e CA-15) devem ser verificados por testes de ProdutosController nesta entrega, com a falha do AutoMapper 10.1.1 no host net10 corrigida antes? Ou podem ser verificados manualmente, com evidência anexada à spec?** manualmente — Paula (PO)
- **Na atualização pelo serviço, é permitido trocar o FornecedorId de um produto existente? Se sim, a unicidade é avaliada no novo fornecedor (RN-06 e CA-13). Se não, o serviço deve rejeitar a troca.** não — Paula (PO)

## Assinaturas

| Papel | Pessoa | Data (UTC) | Comentário |
|---|---|---|---|
| TechLead | Tiago (Tech Lead) | 2026-12-23 13:41 | Verificado |
| Architecture | Arnaldo (Arquitetura) | 2026-12-23 13:42 | Aprovado |
| Security | Sofia (Segurança) | 2026-12-23 13:42 | Aprovado |
