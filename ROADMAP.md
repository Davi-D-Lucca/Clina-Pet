# Roadmap — API ClinaPet

> Plano prático para transformar o projeto atual em uma API de clínica veterinária funcional e demonstrável. Siga as fases em ordem e marque `[x]` ao concluir cada item.
>
> **Escopo MVP assumido:** cadastro de tutores, animais, serviços e agendamentos. Funcionalidades como pagamentos, prontuário clínico completo e notificações ficam fora do primeiro corte.

## Estado atual observado

- Projeto ASP.NET Core em .NET 10, com PostgreSQL/Npgsql referenciado.
- Existem modelos iniciais de `Dono`, `Animal` e `Servicos`, um enum de categoria e um `AppDbContext`.
- Ainda não há controllers/endpoints de negócio nem migrations no projeto.
- O `Program.cs` ainda não registra/configura o `AppDbContext`.
- O arquivo `ClinaPet.http` ainda chama `weatherforecast`, não endpoints da ClinaPet.
- Os estudos anteriores já cobriram DTOs, validação, EF Core, relações 1:N, paginação, async/await e códigos HTTP; use isso como base, sem antecipar extras antes de concluir o fluxo principal.

## Fase 1 — Fechar o escopo e modelar o domínio

**Estudar:** entidades e responsabilidades, relações 1:N e N:1, chaves estrangeiras, nulabilidade e regras de negócio.

- [ ] Definir o MVP: `Dono`, `Animal`, `Servico` e `Agendamento`.
- [ ] Escrever as regras principais: um animal pertence a um tutor; um agendamento referencia um animal e um serviço; definir estados como `Agendado`, `Concluido` e `Cancelado`.
- [ ] Adicionar a entidade `Agendamento` com data/hora, estado e observação opcional.
- [ ] Rever os modelos existentes: nomes no singular (`Servico`), campos obrigatórios e limites de tamanho.
- [ ] Ajustar a navegação de `Animal` para não criar um `Dono` automaticamente quando não informado; manter a FK explícita e a navegação nullable/gerenciada pelo EF.
- [ ] Definir se o preço do serviço no agendamento será o preço atual ou uma cópia do preço no momento da marcação.
- [ ] Configurar relações e restrições no `AppDbContext` (convenções ou Fluent API, escolhendo conscientemente).

**Pronto quando:** o modelo representa as regras do MVP sem depender de dados criados implicitamente e as relações estão explícitas.

## Fase 2 — Conectar o banco e criar o primeiro ciclo de persistência

**Estudar:** configuração por ambiente, User Secrets, `DbContext` scoped, migrations, `ModelSnapshot` e consultas EF assíncronas.

- [ ] Configurar a connection string do PostgreSQL com User Secrets localmente e variável de ambiente fora do ambiente local; não salvar segredos no Git.
- [ ] Registrar `AppDbContext` com Npgsql no `Program.cs`.
- [ ] Criar a migration inicial, revisar o que ela cria e aplicá-la ao banco.
- [ ] Confirmar que uma alteração posterior no modelo gera uma migration pequena e compreensível.
- [ ] Usar `AsNoTracking` nas consultas somente de leitura e materializar a consulta com `ToListAsync`/`FirstOrDefaultAsync` no ponto adequado.

**Pronto quando:** a aplicação conecta ao PostgreSQL, cria o schema a partir de migrations e persiste/recupera um registro de teste.

## Fase 3 — Implementar a API REST do MVP

**Estudar:** controllers, rotas, DTOs, validação, `ActionResult<T>`, códigos HTTP e fluxo `DTO → entidade → banco → DTO`.

- [ ] Criar endpoints de tutores (`api/donos`): listar, buscar por id, cadastrar, atualizar e excluir conforme as regras escolhidas.
- [ ] Criar endpoints de animais (`api/animais`): CRUD e listagem por tutor.
- [ ] Criar endpoints de serviços (`api/servicos`): listar, buscar, cadastrar, atualizar e desativar/remover.
- [ ] Criar endpoints de agendamentos (`api/agendamentos`): criar, buscar/listar, reagendar e cancelar/concluir.
- [ ] Criar DTOs de entrada e saída para cada recurso; nunca aceitar/devolver diretamente as entidades do EF.
- [ ] Validar campos obrigatórios, comprimentos, valores positivos e datas/estados válidos.
- [ ] Ao criar agendamento, validar que animal e serviço existem e que não há conflito de horário para o mesmo animal.
- [ ] Usar respostas HTTP consistentes: `201 Created` com `Location` ao criar, `200` para leitura/atualização com corpo, `204` quando não houver corpo, `400` para entrada inválida, `404` para recurso inexistente e `409` para conflito de regra.
- [ ] Manter operações de banco assíncronas e evitar carregar listas completas sem necessidade.

**Pronto quando:** os fluxos principais podem ser executados do começo ao fim pela API, com relações válidas e respostas previsíveis.

## Fase 4 — Erros, documentação e testes manuais

**Estudar:** validação automática de `[ApiController]`, `ProblemDetails`, exception handling e OpenAPI.

- [ ] Padronizar erros com `ProblemDetails` e configurar tratamento global de exceções (por exemplo, `IExceptionHandler`).
- [ ] Não retornar detalhes internos, stack trace ou dados sensíveis em erros de produção.
- [ ] Descrever endpoints e respostas no OpenAPI/Swagger e mantê-lo disponível apenas nos ambientes apropriados.
- [ ] Reescrever `ClinaPet.http` com exemplos reais para cadastro de tutor, animal, serviço e agendamento, incluindo casos inválidos e inexistentes.
- [ ] Testar manualmente os códigos `201`, `200`, `204`, `400`, `404` e `409`.

**Pronto quando:** outra pessoa consegue entender e experimentar a API pelo OpenAPI e pelos exemplos `.http`, inclusive os erros esperados.

## Fase 5 — Testes automatizados e qualidade

**Estudar:** testes unitários vs. integração, `WebApplicationFactory`, isolamento do banco e regras de negócio testáveis.

- [ ] Criar projeto de testes e cobrir ao menos uma regra de negócio (ex.: impedir conflito de horário).
- [ ] Criar testes de integração dos fluxos essenciais: POST e GET de tutor/animal/agendamento.
- [ ] Testar entradas inválidas, IDs inexistentes e conflito de agendamento.
- [ ] Preferir banco de teste isolado (por exemplo, PostgreSQL de teste em container) para validar comportamento do EF/Npgsql; não depender de um banco pessoal.
- [ ] Fazer os testes rodarem com um único comando e confirmar build limpo.

**Pronto quando:** os fluxos essenciais e regras críticas têm testes repetíveis e passam sem depender do banco de desenvolvimento.

## Fase 6 — Segurança e execução reproduzível

**Estudar:** autenticação vs. autorização, Identity/JWT, hashing de senha, CORS, configuração por ambiente e Docker Compose.

- [ ] Se a API for usada por clientes reais ou exposta na rede, implementar autenticação com credenciais armazenadas com hash seguro (não senha em texto puro) e JWT ou mecanismo equivalente.
- [ ] Proteger operações de escrita e definir autorização por papel/permissão; não confiar em `IdDono` enviado pelo cliente sem verificar acesso.
- [ ] Guardar chaves e connection strings em User Secrets/variáveis de ambiente, nunca no repositório.
- [ ] Criar `Dockerfile` da API e `docker-compose.yml` para subir API + PostgreSQL, com configuração e volume adequados.
- [ ] Confirmar que migrations e aplicação sobem em ambiente limpo conforme a estratégia escolhida.
- [ ] Configurar CORS de origem explícita somente se houver frontend separado; não usar liberação irrestrita como solução padrão.

**Pronto quando:** a API roda em ambiente reproduzível e as rotas protegidas não permitem acesso anônimo ou acesso a dados de outro tutor.

## Critérios finais de conclusão

- [ ] Build sem erros e migrations aplicáveis a um banco novo.
- [ ] CRUD e regras do MVP cobertos por testes automatizados.
- [ ] OpenAPI e `ClinaPet.http` refletem as rotas atuais.
- [ ] Configuração segura fora do código-fonte.
- [ ] Inicialização documentada, incluindo como configurar o banco e executar testes.
- [ ] Pelo menos um fluxo demonstrável: cadastrar tutor → cadastrar animal → cadastrar serviço → criar e consultar agendamento.

## Deixar para depois do MVP

Estes tópicos aparecem nos estudos, mas não devem bloquear a primeira versão funcional:

- HATEOAS/REST nível 3; primeiro estabilize rotas, DTOs e semântica HTTP.
- Reflection para registrar serviços automaticamente; registre dependências explicitamente enquanto o projeto é pequeno.
- Envio de e-mail/webhook e integrações externas; adicione após os testes e tratamento de falha estarem prontos.
- CAPTCHA, paralelismo e otimizações prematuras.
- Frontend separado; só então implemente CORS para a origem específica.
- Pagamentos, prontuário clínico completo, estoque e múltiplos veterinários — ampliar o domínio depois de validar o MVP.

## Sugestão de rotina de estudo

Para cada fase, estude o conceito necessário, implemente uma fatia pequena, teste os casos de sucesso e erro, registre no `DIARIO.md` o que ficou claro/dúvidas, e faça um commit por entrega. A ordem recomendada é **domínio → banco → endpoints → erros/documentação → testes → segurança/execução**.
