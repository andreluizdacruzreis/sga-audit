# SGA 1.28.0-rc.1 — Não conformidades e planos de ação

## O que muda
Uma avaliação da Matriz confirmada como **Parcialmente atendido** ou **Não atendido** pode originar uma tratativa em **Problemas e Ações Corretivas**. O vínculo preserva a avaliação, o ciclo e a referência de integridade da submissão original.

Não são criadas tratativas automaticamente no deploy nem ao selecionar um resultado proposto. A proposta precisa ter sido confirmada pelo revisor; registrar o desvio é uma ação explícita. Cada avaliação admite uma tratativa vinculada, protegida por índice único no banco. Repetir a mesma solicitação autorizada não cria outro problema.

## Permissões e confidencialidade
- Para registrar e acompanhar o vínculo pela Matriz, a pessoa precisa de **Auditoria** e **Problemas**, além da visibilidade do controle.
- O responsável, o revisor, o coordenador habilitado ou o administrador podem registrar a tratativa de um controle ativo que podem consultar.
- Responsável pela investigação e verificador devem ser pessoas diferentes, ativas, com Problemas e pertencentes ao departamento do controle. Não precisam receber Auditoria apenas para trabalhar na tratativa.
- Uma conta apenas com Auditoria pode saber que há vínculo, mas não recebe descrições, andamento ou navegação da tratativa pela Matriz.
- A equipe de Problemas consulta o caso conforme seu módulo/departamento. Sem Auditoria e visibilidade específica na Matriz, não recebe o título, o código ou o link do controle de origem. Recebe apenas a etapa operacional necessária ao acompanhamento.

No cadastro, há confirmação explícita de compartilhamento das descrições com a equipe de Problemas do departamento. Critério esperado, situação encontrada, impacto e justificativa são textos informados conscientemente pelo usuário. Não há cópia automática dos anexos, vínculos de evidência ou justificativa da avaliação original para o problema.

Use descrições suficientes para o tratamento, sem CPF, senha, dados médicos, detalhes desnecessários de desligamentos ou dados pessoais de clientes. As evidências existentes continuam protegidas pelas permissões dos seus módulos de origem.

## Registrar a não conformidade
1. Abra a avaliação confirmada na **Matriz de Controles**.
2. Selecione **Não conformidades e tratativas**.
3. Clique em **Registrar não conformidade desta avaliação**.
4. Informe título, critério esperado, situação encontrada, impacto, prazo global e justificativa.
5. Escolha o responsável pela investigação e outro usuário como verificador da eficácia.
6. Confira o compartilhamento das descrições e registre.

Também é possível registrar a partir de uma avaliação anterior, desde que o controle esteja ativo e a avaliação tenha resultado confirmado com desvio. Isso não edita a avaliação histórica. O painel de tratativas mostra os vínculos de todos os ciclos do controle, paginados em 20 itens por página.

Exemplo de descrição a adaptar ao critério aprovado:

- Esperado: as concessões da amostra devem ter autorização e referência documental verificáveis.
- Observado: parte da amostra não apresenta a referência exigida pelo procedimento.
- Impacto: dificuldade de demonstrar autorização e revisar a necessidade dos acessos.

A conclusão sobre suficiência da amostra e enquadramento do desvio continua sendo uma avaliação humana.

## Investigar, executar e verificar
Use **Abrir tratativa**. O SGA abre o problema correto e seleciona a origem **Não conformidades de controles**. Também é possível escolher esse filtro diretamente no módulo Problemas.

O fluxo reutiliza os controles existentes:

1. **Investigação:** causa raiz, evidência da análise, correção/contorno imediato e lições/prevenção de recorrência.
2. **Plano de ações:** uma ou mais ações com descrição do que será feito, critério de eficácia, responsável, verificador independente e prazo próprio.
3. **Execução:** responsável inicia a ação e apresenta evidências.
4. **Verificação:** outra pessoa avalia a eficácia; ação ineficaz precisa ser retomada.
5. **Monitoramento do conjunto:** somente após as ações do ciclo terem sido verificadas como eficazes, com data para a verificação final.
6. **Encerramento da tratativa:** o verificador atribuído confirma a eficácia do conjunto, na data permitida e com evidência. O responsável não pode verificar a própria execução.

O prazo global registrado na abertura e os prazos individuais das ações são informações diferentes. A primeira etapa e as retomadas usam o prazo global na Central de Trabalho; as ações usam seus próprios prazos. O prazo global desta primeira versão é preservado, sem edição posterior.

Com o filtro de origem, os cards de Problemas também mostram os prazos de tratativa vencidos e os casos que aguardam reavaliação. Os gráficos, estados e indicadores das ações usam o mesmo escopo/filtro. O detalhe deixa clara a etapa da não conformidade, distinguindo encerramento do problema de conclusão do acompanhamento do controle.

## Reavaliar o controle
Encerrar o problema **não modifica** a classificação original, não provisiona acessos, não conclui campanhas e não altera outros registros de origem.

Depois da verificação de eficácia:

1. Abra o controle atual pela tratativa e peça ao responsável uma nova avaliação, usando o fluxo de novo ciclo da Matriz.
2. Prepare as evidências e confirme essa nova avaliação com o revisor independente.
3. No painel de tratativas do controle, o **revisor atual do controle**, com Auditoria e Problemas, usa **Vincular reavaliação confirmada**.
4. Selecione uma avaliação do mesmo controle, em ciclo posterior ao original, confirmada após o encerramento verificado do problema, e justifique o acompanhamento.

O servidor confere o estado do problema, as ações eficazes do ciclo atual, a habilitação dos responsáveis, a ordem dos ciclos, a data da revisão e as revisões de concorrência. Não permite usar uma avaliação anterior à verificação de eficácia, uma avaliação não confirmada, de outro controle ou substituir o acompanhamento por um ciclo mais antigo.

A justificativa do vínculo também fica no histórico da tratativa. A avaliação original permanece com seu resultado e sua referência de integridade. O vínculo registra a nova decisão separadamente; não reescreve o passado.

## Quando o desvio continua
Se a nova avaliação ainda for Parcialmente atendido ou Não atendido, o painel indica **Desvio persiste** e a Central de Trabalho encaminha uma pendência ao responsável pelo problema. Use a rotina de recorrência para nova investigação e novas ações.

A recorrência preserva as ações anteriores. Uma confirmação de acompanhamento do ciclo anterior não encerra automaticamente o novo ciclo. Uma nova verificação de eficácia exige novas ações e, depois, outra avaliação posterior à nova conclusão.

Uma tratativa cancelada não é considerada resolvida. Para tratativas vinculadas a controles, o responsável/verificador autorizado pode retomá-la explicitamente com evidência, gerando novo ciclo. Essa possibilidade não foi estendida a problemas comuns cancelados.

**Atendido** ou **Não aplicável** em uma nova avaliação gera o estado **Reavaliação registrada**, com o resultado exibido. Não aplicável exige a justificativa e a revisão do fluxo da Matriz; não representa correção técnica automática de uma falha. Nenhum desses estados certifica a organização nem comprova conformidade integral.

O controle não pode ser arquivado enquanto existir tratativa sem acompanhamento concluído. Depois de um critério ser arquivado, novas ocorrências devem ser avaliadas em um controle vigente; a retomada da antiga tratativa vinculada fica bloqueada, preservando o histórico do critério retirado.

## Histórico e limites
O vínculo tem histórico na Matriz, no Problema e na trilha de auditoria. As referências de banco usam exclusão restrita; não há exclusão automática de casos, evidências ou dados pessoais. A referência de integridade preserva a submissão usada como origem, não é assinatura digital nem armazenamento imutável contra administradores de banco.

Esta entrega usa o departamento do controle como departamento executor da tratativa. Não adiciona tratamento entre departamentos, exportação de dossiê de auditoria, alertas por e-mail ou um catálogo oficial de requisitos normativos. Esses pontos permanecem evoluções futuras.

## Instalação e banco
Pré-requisito de **fontes**: versão 1.27.0-rc.1 completa. Copie todas as pastas do pacote incremental sobre a raiz do projeto, substituindo os arquivos.

Nova migration, já incluída com Designer e snapshot:
`20261025111733_AddControlFindings`

Não execute `migrations add`. A migration adiciona a tabela de vínculos e seus índices/referências; não cria problemas ou muda avaliações existentes.

Faça uma cópia de segurança do banco de homologação e escolha apenas um caminho:

- Banco atualizado até 1.27: execute o arquivo inteiro `SGA-1.28.0-rc.1-Migration.sql`.
- Banco novo ou com versões anteriores pendentes: execute o arquivo inteiro `SGA-1.28.0-rc.1-Atualizacao-Acumulada.sql`.

Os dois arquivos são transacionais e idempotentes pelo histórico do EF, em UTF-8 sem BOM. Foram conferidos por parser PostgreSQL. O acumulado não repara schema ou histórico modificados manualmente. Em caso de erro, execute `ROLLBACK;` separadamente e investigue o primeiro erro; não insira a linha de histórico manualmente.

Confira:
```sql
SELECT "MigrationId", "ProductVersion"
FROM public."__EFMigrationsHistory"
WHERE "MigrationId" = '20261025111733_AddControlFindings';
```

Na raiz Windows:
```powershell
cd C:\projetos\SGA_Corporativo
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\Publish-Azure.ps1 -Slot homolog
```
Execute o comando de deploy indicado pelo script, com o ZIP de publicação gerado. O ZIP desta entrega é de fontes, não de publicação. Renove o login, use Ctrl+F5 e confirme 1.28.0-rc.1. Após aprovação, promova o mesmo pacote validado ao outro ambiente.

## Roteiro de homologação Azure
1. Use contas de teste no mesmo departamento. Prepare uma avaliação confirmada Parcialmente atendido e outra Não atendido. Uma proposta ainda não revisada não deve permitir registrar a não conformidade.
2. Registre uma tratativa com esperado, observado, impacto, pessoas diferentes, prazo e confirmação de compartilhamento. Confira os textos em Problemas e a ausência de anexos/justificativas copiados da avaliação.
3. Atualize e tente registrar novamente para a mesma avaliação: deve aparecer o vínculo existente, sem criar outro problema.
4. Teste conta apenas com Auditoria, conta apenas com Problemas, usuário não atribuído e outro departamento, inclusive pelas URLs diretas. Confira o que cada um pode consultar e a ausência de informações de origem não autorizadas.
5. Abra a tratativa pela Matriz e confira o filtro de origem. Na conta com visibilidade da Matriz, teste o retorno pelo link de origem e a abertura do ciclo original correto.
6. Faça investigação, plano, execução e verificação das ações. Tente verificar a própria ação ou encerrar sem ações eficazes/data/evidência: deve ser impedido.
7. Encerre pelo verificador. Confira que a Matriz mantém a avaliação original e mostra que falta reavaliar o controle.
8. Faça uma nova avaliação confirmada depois da verificação de eficácia. O revisor atual do controle vincula a reavaliação com justificativa. Teste a negativa para avaliação anterior à eficácia, outro controle, proposta não confirmada e usuário sem atribuição.
9. Faça a nova avaliação também apresentar desvio. Confira a pendência de retomada em Problemas, registre recorrência e confirme que ações/reavaliações anteriores não satisfazem o novo ciclo.
10. Cancele uma tratativa inicial como administrador e retome-a com justificativa/evidência. Confira novo ciclo e preservação do anterior; problema comum cancelado mantém sua regra anterior.
11. Confira cards, filtro, gráficos sem duplicação em atualizações sucessivas, paginação, pop-ups em desktop/celular e histórico nas três telas.

## Verificações internas e pendências
Os testes cobrem domínio, classificação original preservada, ordem temporal da reavaliação, recorrência, escopos, proteção por módulo, confirmação de compartilhamento, índices/referências e tradução das consultas/agrupamentos para PostgreSQL. Foram executadas também as suítes anteriores de admissão, desligamento e patrimônio.

O frontend passou por compilação UI5 e conferência estática de JavaScript, dependências AMD e XML. A verificação visual interativa não foi executada neste ambiente. A aplicação do SQL e a validação ponta a ponta com PostgreSQL e contas reais continuam pendentes na homologação Azure conforme o roteiro acima.
