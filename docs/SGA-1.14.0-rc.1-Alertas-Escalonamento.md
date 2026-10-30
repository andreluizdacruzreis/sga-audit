# SGA — Alertas internos e escalonamento de SLA

Versão 1.14.0-rc.1, 23/10/2026. Base 1.13.0-rc.1 validada em homologação.

## Entrega

Fila operacional de alertas, contador pessoal no cabeçalho, leitura individual, gestor de referência por departamento e varredura automática na API. Os avisos são internos ao SGA, sem envio de e-mail, Teams, SMS ou integração externa nesta versão. Escalonar significa ampliar a visibilidade do atraso ao gestor e registrar o nível, sem trocar automaticamente responsável, prioridade, estado ou prazo do chamado.

O menu Alertas de SLA é liberado ao módulo Chamados. Operadores consultam os alertas do próprio departamento; administradores têm visão global. Solicitantes e observadores não ganham acesso à fila operacional nem às notas internas por terem aberto ou acompanhado um chamado. O acesso ao módulo e as roles continuam reconstituídos a partir do banco por requisição, sem confiar em privilégios antigos do JWT.

## Configuração na regra de SLA

A regra passa a ter habilitação de avisos, antecedência e atraso para escalonamento. Os intervalos são inteiros de 1 a 525600 minutos de atendimento. Nas regras anteriores, a habilitação permanece falsa; nenhum chamado anterior recebe alertas automaticamente pela migration.

Ao abrir um chamado ou reaplicar SLA explicitamente na triagem, o sistema registra essas opções no snapshot do chamado. Alterações posteriores da regra não ativam nem desativam silenciosamente avisos já registrados. Para aplicar a configuração a um chamado existente, use a triagem com justificativa, retomando antes qualquer pausa ativa.

Há metas separadas para primeira resposta e resolução:

| Nível | Condição | Destinatários |
| --- | --- | --- |
| Próximo do vencimento | Tempo de atendimento restante menor ou igual à antecedência configurada; dentro da janela de expediente | Responsável autorizado |
| Vencido | Instante atual posterior à meta, enquanto ela não foi atendida | Responsável e gestor autorizados |
| Escalado | Tempo de atendimento em atraso atinge o intervalo configurado | Responsável e gestor autorizados, com novo nível e novo aviso pessoal |

Com calendário, a antecedência e o atraso para escalonamento contam somente tempo de expediente, excluindo fechamentos. Avisos preventivos não são gerados fora da janela de atendimento. Uma meta já vencida pode ser sinalizada fora do expediente; o avanço para escalado aguarda o tempo de atendimento em atraso. Sem calendário, o cálculo é 24 × 7.

A primeira resposta deixa de gerar avisos assim que registrada. A resolução não gera avisos durante uma pausa explícita autorizada. Pendente isoladamente não suspende avisos. Chamados resolvidos/fechados encerram as condições atuais. Reabertura, retomada de pausa e aplicação explícita de SLA iniciam um novo ciclo de avaliação; os prazos seguem as regras já aprovadas, sem reinício automático do relógio.

Atribuir responsável ou iniciar normalmente o primeiro atendimento não cria outro ciclo de resolução. Não há repetição do mesmo aviso em cada varredura.

## Gestor e destinatários

Administração → Gestores para escalonamento permite atualizar o campo Gestor do departamento, com justificativa e verificação de edição concorrente. Não é uma concessão de módulo ou permissão. Escolha o gestor real do departamento.

Um destinatário precisa estar ativo, ter login liberado (sem troca obrigatória de senha pendente) e possuir o módulo Chamados no departamento do chamado, ou ser administrador geral. Um gestor de outro departamento sem administração não ganha acesso ao chamado por esse vínculo.

Se faltar responsável, se ele estiver indisponível, ou se faltar gestor autorizado nos níveis de atraso, os administradores ativos e autorizados recebem os casos por fallback. A fila apresenta os motivos em Revisar destinatários. Se não existir nenhum destinatário autorizado, o alerta é preservado com essa pendência, sem concessão implícita de acesso.

Uma pessoa que seja responsável e gestor recebe apenas um aviso por nível. Ao trocar responsável ou permissões, os destinatários são reconciliados na próxima varredura. Avisos diretos de quem deixou de ser destinatário são retirados da sua caixa corrente; a visibilidade da fila continua obedecendo às permissões atuais do departamento. Se a mesma pessoa voltar ao mesmo aviso/nível, a leitura anterior é preservada.

## Duplicação, leitura e histórico

Existe no máximo um alerta por chamado, ciclo e meta; e um aviso por alerta, destinatário e nível. Ao subir de nível, há um novo aviso pessoal, sem apagar a leitura do nível anterior. Se a API esteve parada e a condição já está escalada quando for detectada, o sistema registra esse nível diretamente, sem inventar horários de avisos anteriores.

Marcar como lido é pessoal e idempotente. Não confirma solução, não encerra o alerta, não altera os demais destinatários e não muda o estado do chamado. O contador do cabeçalho mostra avisos pessoais não lidos nas condições atuais, com atualização periódica. Uma falha no contador não encerra a sessão; a fila mostra sua própria situação de processamento.

A opção Incluir histórico mostra o último nível registrado em cada ciclo, inclusive ciclos encerrados. Os níveis anteriores e as leituras permanecem na auditoria e nos registros de entrega; não há exclusão automática. Motivos de encerramento incluem atendimento da meta, pausa, novo ciclo, mudança de prazo ou desativação explícita dos avisos no snapshot.

Os eventos operacionais adicionados ao histórico do chamado são internos à equipe. Não são copiados para incidentes nem compartilhados com observadores. Leituras, alterações de destinatário, níveis, encerramentos, alterações de gestor e varreduras manuais são auditados.

## Processamento e operação Azure

O worker está dentro da mesma API .NET, com tentativas periódicas de 60 segundos e lotes de até 200 chamados. A seleção prioriza os menos recentemente verificados; com muitos chamados, a latência pode abranger várias varreduras. Não há garantia de entrega no segundo exato do vencimento.

Um lock transacional PostgreSQL coordena instâncias que usam o mesmo banco, e os índices únicos reforçam a deduplicação. Cada chamado é bloqueado durante sua avaliação. Falhas isoladas de regra/cadastro salvam a situação de falha do lote e deixam indicação para investigação nos logs; o processamento não depende de uma página aberta no navegador.

O painel mostra a última varredura concluída, quantos chamados foram avaliados e quantas falhas ocorreram. Falta de sucesso recente (mais de cinco minutos) ou falha parcial é sinalizada. Administradores podem acionar Processar agora; isso executa um lote, respeitando o mesmo lock e as mesmas regras, sem simular passagem de tempo.

A API precisa estar em execução para o worker funcionar. Verifique Always On no slot de homologação e depois no outro ambiente. Se a aplicação parar ou reiniciar, a próxima varredura avalia as condições vigentes e preserva os registros já criados. Esta entrega não usa Azure Functions, fila externa ou WebJob separado.

```powershell
az webapp config show --resource-group sga --name sga-audit --slot homolog --query alwaysOn -o tsv
```

Se estiver falso e o plano suportar a opção:

```powershell
az webapp config set --resource-group sga --name sga-audit --slot homolog --always-on true
```

Não é necessário configurar SMTP nem credenciais adicionais. As conexões e os segredos existentes continuam externos ao código. Backups permanecem pausados.

## Implantação em homologação

1. Extraia o pacote na raiz C:\projetos\SGA_Corporativo sobre a versão 1.13.0-rc.1.
2. No pgAdmin, conectado ao banco da homologação, execute integralmente `docs/SGA-1.14.0-rc.1-Migration.sql`. Pré-requisito: `20261023152830_AddTicketBusinessCalendars`. O script é incremental, transacional e idempotente. Se falhar, interrompa e execute ROLLBACK antes de investigar; não insira somente uma linha no histórico.
3. Gere o pacote na raiz do projeto:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\Publish-Azure.ps1 -Slot homolog
```

4. Execute o comando de deploy exibido pelo publicador com `--slot homolog`, usando o novo ZIP versionado. Abra https://sga-audit-homolog.azurewebsites.net em janela anônima e confira 1.14.0-rc.1.
5. Confira o status da varredura na fila. Configure gestor, regra de teste e destinatários conforme o roteiro abaixo.
6. Após aprovação, aplique o mesmo SQL no banco do outro ambiente se ele for separado. Publique o MESMO ZIP aprovado no `sga-audit`, retirando apenas `--slot homolog`. Não reconstrua o pacote durante a promoção.

Se os ambientes usam o mesmo banco, schema, regras, destinatários, histórico e processamento são compartilhados; o slot não fornece isolamento de dados. A configuração real dos bancos não foi acessada nesta execução.

Conferência da migration:

```sql
SELECT "MigrationId", "ProductVersion"
FROM public."__EFMigrationsHistory"
WHERE "MigrationId" = '20261023171546_AddTicketSlaAlerts';
```

## Aceite rápido na Azure

Use categoria e regra específicas de homologação, sem alterar as metas gerais da equipe. Para não depender do expediente durante esse teste, escolha 24 × 7. Configure prioridade Normal, primeira resposta de 2 minutos, resolução de 4 minutos, aviso com 2 minutos restantes e escalonamento após 1 minuto de atraso. Habilite os avisos, salve e abra um chamado NOVO nessa categoria. Atribua um responsável ativo; configure também o gestor do departamento.

| Cenário | Resultado esperado |
| --- | --- |
| Chamado sem início de atendimento | Aviso preventivo de primeira resposta; após 2 minutos, vencido; após 3 minutos, escalado |
| Chamado com início de atendimento imediato | Avisos de primeira resposta encerrados; resolução entra em prevenção perto de 2 minutos, vence perto de 4 e escala perto de 5 |
| Repetir Processar agora no mesmo nível | Sem duplicação do aviso/entrega |
| Responsável marca aviso como lido | Contador pessoal diminui; alerta continua ativo |
| Avançar de vencido para escalado | Novo aviso pessoal; leitura anterior preservada |
| Mesmo responsável e gestor | Uma entrega por nível para essa pessoa |
| Remover gestor ou responsável | Pendência de destinatário e fallback aos administradores |
| Trocar responsável | Novo destinatário recebe o nível atual; aviso direto anterior é retirado |
| Revogar módulo/alterar departamento | Fila e contador obedecem ao acesso atual, sem ganho de permissão por ser gestor |
| Pausar resolução antes do vencimento | Alerta de resolução sai da fila corrente; retomada cria novo ciclo com o prazo já recalculado |
| Resolver/fechar o chamado | Condição encerrada; registros continuam no histórico |
| Calendário com fim de semana/fechamento | Prevenção e atraso de escalonamento usam minutos de atendimento; pausa explícita é respeitada |
| Regra anterior sem habilitação | Nenhum aviso gerado até nova abertura com regra habilitada ou aplicação explícita na triagem |
| Reiniciar API e processar novamente | Avisos persistidos e sem repetição do mesmo nível/destinatário |

Os tempos são avaliados na varredura, não exatamente na virada do minuto. Processar agora ajuda a conferir a situação após cada intervalo. Iniciar atendimento registra primeira resposta: não faça isso no chamado usado para testar atraso dessa meta. Use outro chamado para resolução e pausas.

## Verificação técnica

Compilação .NET sem avisos/erros; build SAPUI5; 162 verificações internas com EF InMemory, metadados e tradução de consultas PostgreSQL, incluindo processamento repetido, destinatários, leitura, calendário, pausas e o middleware de permissões para usuários não administradores. Seis verificações em navegador com a aplicação real e APIs simuladas, incluindo contador, leitura, gestor e configuração da regra.

O SQL e o worker não foram executados contra um PostgreSQL real nesta execução. O lock, as transações e o fluxo integrado precisam ser confirmados na homologação Azure. Não foi feito deploy pelo assistente. A entrega não exige validação funcional local do usuário.

Referências: [GLPI — níveis de serviço e escalonamento](https://help.glpi-project.org/documentation/modules/configuration/service_levels) e [Microsoft — execução contínua em App Service e Always On](https://learn.microsoft.com/en-us/azure/app-service/webjobs-create). O mecanismo implementado aqui é um HostedService da API, com decisões próprias de destinatários e leitura.
