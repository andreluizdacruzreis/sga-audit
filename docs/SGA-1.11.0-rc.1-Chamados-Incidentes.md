# SGA — Categorias e incidentes vinculados

Versão 1.11.0-rc.1, 23/10/2026.

## Organização do atendimento

Departamento determina a equipe de atendimento. Categoria classifica o relato e pode disparar a criação de um incidente. Uma entidade organizacional é um conceito distinto; esta entrega não introduz segregação entre empresas ou unidades.

Administradores cadastram categorias globais ou vinculadas a um departamento, com nome único, orientação para o solicitante, ordem, situação e regra opcional de incidente. Inativação preserva o histórico. Alterações exigem justificativa e controle de revisão para evitar sobrescrita concorrente.

A regra define tipo, severidade inicial e responsável pelo incidente. O responsável precisa estar ativo, possuir login e autorização em Incidentes ou ser administrador. Se ele perder essa condição, a abertura automatizada será bloqueada até o administrador corrigir a categoria. Nenhum chamado ou incidente parcial é confirmado nessa operação.

## Vínculo e ciclo de vida

- A abertura em uma categoria configurada cria chamado e incidente na mesma transação, com auditoria e registros de histórico.
- Uma chave por formulário evita duplicação por reenvio da mesma abertura. Uma nova abertura em outro formulário é um novo chamado.
- Existe no máximo um incidente originado automaticamente por chamado. Reclassificar novamente preserva o vínculo anterior.
- Reclassificação explícita de um chamado aberto pode criar o incidente. Chamados resolvidos ou fechados precisam ser reabertos antes.
- Editar a regra não converte chamados antigos em massa. Também não atualiza automaticamente tipo, severidade ou responsável dos incidentes anteriores.
- Trocar para uma categoria comum ou inativar a categoria preserva o incidente existente.
- Encerrar chamado e encerrar incidente são ações independentes. Cada módulo conserva suas exigências de tratamento e evidências.
- O horário inicial do incidente corresponde à abertura do chamado e deve ser confirmado na triagem. Impactos, dados pessoais e avaliação de comunicação precisam ser apurados pela equipe.
- A prioridade e o prazo do chamado continuam seguindo a regra existente. Esta entrega não implementa novo mecanismo de SLA, calendário ou pausa de relógio.

## Conteúdo e permissões

O formulário informa que o relato inicial será compartilhado com a equipe autorizada de incidentes. O incidente recebe resumo, referência e acesso ao relato inicial completo pela seção Origem. Notas, anexos e lista de observadores não são copiados.

O solicitante recebe apenas indicação genérica de encaminhamento. Código, estado e botão de abertura do incidente são retornados somente a quem possui autorização em Incidentes ou é administrador. O vínculo não concede permissão a nenhum módulo.

O botão de retorno ao chamado aparece somente se o usuário já puder consultá-lo pelas regras existentes de solicitante, departamento, administração ou observador. A equipe de incidentes pode consultar o relato inicial compartilhado mesmo quando não possui acesso ao restante do chamado.

## Banco de dados

Migration incluída: `20261023104843_AddTicketIncidentCategories`.

Cria categorias e referências opcionais para preservar dados anteriores, índice único de origem de incidente e identidade de reenvio do chamado. Inclui seis categorias comuns: Suporte técnico, Acessos, Equipamentos, Sistemas, Administrativo e Outros. Não cria uma automação com responsável fictício.

Na pasta backend:

```powershell
dotnet build
dotnet ef database update --project src/SGA.Infrastructure --startup-project src/SGA.Api
```

Não crie outra migration para esta entrega. O SQL incremental idempotente em `docs/SGA-1.11.0-rc.1-Migration.sql` pressupõe banco atualizado até `AddCompanyApplications`, inclusive. Em banco vazio, use `database update` para aplicar toda a cadeia. Preserve conexão e credenciais nas configurações externas habituais.

## Roteiro de aceite local

| Cenário | Resultado esperado |
| --- | --- |
| Administrador cria categoria comum | Chamado sem incidente |
| Categoria automática com responsável autorizado | Chamado e incidente vinculados, com histórico |
| Categoria com departamento definido | Formulário seleciona esse departamento |
| Reenvio da mesma abertura | Mesmo chamado; sem segundo incidente |
| Solicitante sem Incidentes | Indicação genérica; sem botão ou acesso ao incidente |
| Operador reclassifica chamado aberto | Criação do vínculo, com justificativa |
| Reclassificação posterior para categoria comum | Incidente anterior preservado |
| Encerramento de um dos registros | Outro mantém seu estado |
| Responsável perde autorização | Abertura bloqueada até correção da regra |
| Categoria inativa | Não aparece em novas aberturas; histórico preservado |
| Incidente sem acesso ao chamado completo | Relato inicial disponível; sem notas/anexos copiados |

## Verificação executada

Compilação .NET 10 e build SAPUI5 concluídos. Suíte de 59 verificações com EF InMemory, metadados do modelo e tradução de consultas PostgreSQL. Seis verificações de interface em navegador com APIs simuladas: listagem, configuração de automação, seleção de departamento, vínculo genérico e navegação nos dois sentidos. Esses testes não substituem a aplicação da migration e a validação transacional em PostgreSQL real nem o teste integrado na Azure.

Suíte reproduzível, na raiz do projeto:

```powershell
dotnet run --project tests/TicketIncidents/Tests.csproj
```

Backups e seu deploy permanecem pausados. A numeração 1.11.0 segue a inclusão compatível de funcionalidade; `rc.1` indica versão candidata à homologação.

## Próximas entregas sugeridas

Após o aceite desta integração: matriz de impacto e urgência, SLAs com calendário e escalonamento, filas de atendimento, catálogo de serviços, aprovações e indicadores de satisfação. Esses itens ainda não estão implementados nesta versão.
