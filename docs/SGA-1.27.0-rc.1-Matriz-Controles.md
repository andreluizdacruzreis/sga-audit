# SGA 1.27.0-rc.1 — Matriz de Controles e Evidências

## Objetivo e acesso
A matriz registra o que será avaliado, por quem, quando e quais referências sustentam a decisão. Abra **Governança e Segurança → Matriz de Controles** ou o botão correspondente na Central de Conformidade.

Utiliza a permissão existente **Auditoria**. Não concede os demais módulos. Para consultar uma fonte e confirmar sua evidência, cada pessoa também precisa da permissão e da visibilidade exigidas pelo módulo de origem.

| Papel | Operações |
|---|---|
| Responsável ativo com Auditoria | Cria controles sob sua responsabilidade, prepara evidências, submete e inicia novos ciclos |
| Revisor ativo com Auditoria | Consulta os controles atribuídos, confere as fontes e confirma ou devolve a avaliação |
| Coordenador ativo com Auditoria | Consulta controles do seu departamento, atribui controles a outras pessoas, reatribui e arquiva com justificativa |
| Administrador | Consulta os departamentos, cadastra, reatribui e arquiva; não substitui o responsável ou o revisor nas decisões |

Responsável e revisor devem ser pessoas diferentes, ativas, com login, Auditoria e pertencentes ao mesmo departamento ativo do controle. A consulta normal é limitada aos controles em que a pessoa participa ou ao seu papel de coordenador. Apenas o administrador consulta todos. Ter acesso a um controle não permite consultar chamados confidenciais ou arquivos sem a autorização de origem.

## Preparar o primeiro controle
1. Clique em **Novo controle**.
2. Informe nome e objetivo/critério de avaliação, sem dados pessoais desnecessários.
3. Selecione a categoria: acessos, admissão/desligamento, patrimônio ou políticas.
4. Defina periodicidade mensal, trimestral, semestral, anual ou sob demanda.
5. Selecione responsável, revisor independente e prazo inicial.

Operadores comuns criam sob sua própria responsabilidade. O coordenador e o administrador podem atribuir a outras pessoas. A seleção do revisor é limitada ao departamento do responsável. Não existem controles criados ou classificados automaticamente pelo pacote.

Exemplos para adaptação à política aprovada da empresa:

| Controle | Critério a definir | Referências possíveis |
|---|---|---|
| Revisão periódica de acessos | Acessos revisados pelo responsável, com decisões e acompanhamento | Política e campanha de revisão |
| Desligamento seguro | Tratativa de RH executada e obrigações patrimoniais acompanhadas | Política, chamado de desligamento e termo assinado |
| Devolução patrimonial | Recebimento real, documentação e tratamento do equipamento conferidos | POP, chamado e termo de devolução |
| Revisão de políticas | Versão efetiva, responsável e revisão documentada | Versão da política/POP e chamado que registra a tratativa |

O critério deve explicitar o escopo e a amostra que a empresa pretende avaliar. O sistema não determina se uma amostra é suficiente para uma auditoria.

## Evidências
Na avaliação em preparação, o responsável usa **Vincular evidência** e pesquisa registros autorizados:

- **Política/POP:** uma versão publicada e já efetiva. A evidência identifica a versão; a navegação abre o documento e suas versões.
- **Chamado:** somente os chamados que o usuário pode consultar, incluindo as restrições dos processos de RH.
- **Campanha:** campanhas sob sua revisão, do seu departamento ou disponíveis ao administrador, com módulo Acessos.
- **Termo patrimonial:** pesquisa pelo patrimônio ou número de série. O vínculo identifica o documento exato; a navegação abre os documentos da custódia. Para comprovar assinatura, selecione o arquivo assinado correspondente, não apenas o PDF original.

Chamados e termos exigem pesquisa, para evitar listar indiscriminadamente registros pessoais. São apresentados até 50 resultados por consulta e permitidas até 20 referências ativas por avaliação. Explique como cada evidência sustenta o critério. A retirada de um vínculo durante a preparação exige justificativa e preserva sua referência histórica no banco.

Não há cópia dos anexos para a matriz, upload independente, download em lote ou integração externa. Confira na origem a versão, o arquivo e o conteúdo que realmente sustentam a conclusão.

## Submissão e revisão independente
O responsável propõe **Atendido**, **Parcialmente atendido**, **Não atendido** ou **Não aplicável**, com justificativa de pelo menos 20 caracteres. Exceto para Não aplicável, é necessária ao menos uma evidência verificável. Não aplicável também exige revisão independente e uma justificativa de escopo; não é um atalho para omitir obrigações.

A proposta fica **Aguardando revisão**. Os gráficos de resultados só consideram a classificação depois da confirmação pelo revisor atribuído. O administrador não pode aprovar no lugar dele, nem o responsável confirmar sua própria submissão.

O sistema registra referências de integridade das fontes e o contexto da submissão. Na confirmação, compara novamente as fontes na leitura da operação. Uma fonte alterada desde a submissão, indisponível ou inacessível ao revisor impede a confirmação. O revisor deve devolver para o responsável conferir, corrigir os vínculos e submeter novamente.

A impressão digital é um recurso de rastreabilidade dos dados usados na conferência; não é assinatura digital, carimbo do tempo ou verificação automática da suficiência do conteúdo. Para termos, usa metadados de integridade do arquivo de origem; para versões, chamados e campanhas, usa suas referências de revisão e, nas campanhas, as revisões dos itens. Alterações posteriores não apagam uma decisão histórica: a tela sinaliza diferença ou falta de acesso.

Prefira evidências estáveis, como chamados concluídos, quando adequadas ao critério. Uma fonte em andamento pode mudar e exigir nova conferência. O sistema não encerra os chamados nem conclui campanhas por causa da classificação do controle.

## Ciclos, periodicidade e reatribuição
Cada controle inicia no ciclo 1. Uma avaliação confirmada fica preservada. Use **Iniciar novo ciclo** para uma nova análise com prazo e justificativa; os vínculos não são copiados automaticamente e a classificação começa pendente.

A periodicidade calcula um lembrete a partir do prazo da avaliação concluída. O próximo prazo é confirmado na abertura do novo ciclo; atrasos podem fazer o lembrete já aparecer vencido. O sistema não cria ciclos nem presume avaliações automaticamente. A Central de Trabalho e a Conformidade exibem a preparação/revisão pendente e o lembrete da próxima avaliação.

Coordenador ou administrador pode reatribuir as pessoas habilitadas com justificativa. Uma proposta pendente volta à preparação e precisa ser submetida novamente. Se a avaliação já foi confirmada, a reatribuição exige um novo prazo e cria outro ciclo, preservando o anterior. Esse caminho também permite resolver perda de habilitação ou saída de um responsável.

**Arquivar controle** exige coordenador/administrador e justificativa. O histórico continua consultável; arquivar não equivale a declarar atendimento ou não aplicabilidade e não elimina evidências. Definições de nome/objetivo/periodicidade não são editadas nesta primeira versão: para mudança de critério, preserve o controle anterior e cadastre o novo explicitamente.

## Cards e gráficos
A lista usa cards, pesquisa e filtro por categoria, com 24 controles por página. Os indicadores consideram todo o filtro autorizado, não apenas a página. Os resultados confirmados do ciclo atual excluem controles arquivados e propostas pendentes. Um novo ciclo fica pendente mesmo que o anterior tenha sido atendido.

Há consulta de ciclos anteriores e paginação do histórico de cada ciclo, com 30 eventos por página. Resultados, responsáveis pelas decisões, horários e referências da submissão são preservados. Na Conformidade, cada avaliação/lembrete conta como etapa operacional, não como certificação ou pontuação ISO/LGPD.

## Segurança da informação e privacidade
- Sessão autenticada, conta ativa e permissão Auditoria são verificadas no servidor; as permissões de módulo são reconstituídas do banco a cada requisição.
- Fonte restrita não revela seu título ou referência de navegação pela matriz. A disponibilidade da fonte é reavaliada a cada consulta.
- Alterações do mesmo controle são serializadas, exigem revisão de concorrência e registram autoria e justificativa.
- Avaliações anteriores, decisões e retiradas de vínculos são preservadas. Não há expurgo ou anonimização automática.
- Respostas usam `Cache-Control: no-store`; erro/revogação limpa os cards anteriores. Os gráficos só interpolam rótulos definidos no código e contagens numéricas.

Não insira CPF, senha, dados médicos, detalhes desnecessários de desligamentos ou dados de clientes no nome/objetivo/justificativas. Use as referências de origem e conceda o menor acesso necessário para a conferência. Formalize os critérios, os responsáveis, a retenção e as regras de auditoria com as áreas competentes.

O histórico da aplicação não equivale a armazenamento imutável contra administradores de banco. Proteção da infraestrutura e dos logs, gestão de segredos e recuperação continuam sendo responsabilidades operacionais. A matriz não é um catálogo oficial das normas, uma certificação ou uma avaliação integral da LGPD.

## Banco e instalação
Pré-requisito de **fontes**: projeto completo 1.26.0-rc.1. Copie o pacote incremental inteiro sobre a raiz, preservando as pastas.

Migration incluída:
`20261025010354_AddComplianceControlMatrix`

Ela adiciona quatro tabelas de controles, avaliações, evidências e histórico, com índices, referências e verificações. Os arquivos C#, Designer e snapshot já estão no pacote. **Não execute migrations add.**

Faça uma cópia de segurança do banco de homologação e escolha somente um caminho:

- Banco atualizado até AddOffboardingChecklists (1.25; a 1.26 não alterou o banco): execute integralmente `SGA-1.27.0-rc.1-Migration.sql`.
- Banco novo ou com versões anteriores pendentes: execute integralmente `SGA-1.27.0-rc.1-Atualizacao-Acumulada.sql`.

Os SQLs são transacionais e idempotentes pelo histórico oficial do EF, gravados em UTF-8 sem BOM. O acumulado não repara schema ou histórico alterados manualmente. Em caso de erro, execute `ROLLBACK;`, registre o primeiro erro e corrija a causa; não insira a migration manualmente no histórico.

Confira:
```sql
SELECT "MigrationId", "ProductVersion"
FROM public."__EFMigrationsHistory"
WHERE "MigrationId" = '20261025010354_AddComplianceControlMatrix';
```

Na raiz do projeto Windows:
```powershell
cd C:\projetos\SGA_Corporativo
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\Publish-Azure.ps1 -Slot homolog
```
Execute o comando de deploy indicado pelo script com o ZIP de publicação gerado por ele. O pacote desta entrega é de **fontes**, não de publicação. Renove o login, use Ctrl+F5 e confirme 1.27.0-rc.1. Após aprovação, promova o mesmo pacote validado para o outro ambiente.

## Roteiro de homologação Azure
1. Use duas contas de teste ativas no mesmo departamento, com login e Auditoria. Libere os módulos necessários para as evidências utilizadas; não amplie permissões de produção apenas para o teste.
2. Crie um controle com responsável e revisor diferentes, objetivo, periodicidade e prazo. Confira a negativa para a mesma pessoa nos dois papéis.
3. Vincule uma versão publicada de política e uma campanha/chamado/termo de teste. Confira a justificativa, o vínculo e a abertura da origem correta. Confirme que uma conta sem o módulo de origem não recebe seu título ou botão de abertura.
4. Submeta como Atendido. Confira que a classificação permanece proposta e não aparece como resultado confirmado no gráfico. Com o responsável, tente confirmar: a operação não deve ser oferecida nem autorizada pela API.
5. Com o revisor, confira a origem e confirme com justificativa. Confira autor, data, resultado, referência da submissão e histórico.
6. Em outra avaliação, mude a fonte após a submissão e antes da confirmação. O revisor deve ser impedido de confirmar e conseguir devolver; o responsável ajusta e submete novamente.
7. Teste Não aplicável sem justificativa suficiente e sem revisão: não deve ser confirmado. Teste também Parcialmente atendido e Não atendido com evidências.
8. Abra novo ciclo. Confira a preparação sem vínculos copiados, gráfico atual pendente, próximo lembrete e consulta ao ciclo anterior somente para leitura.
9. Com coordenador/administrador, reatribua uma proposta pendente e confira o retorno à preparação. Reatribua uma avaliação concluída com novo prazo e confira a preservação do ciclo anterior.
10. Confira limites departamentais, usuário sem Auditoria, pessoa fora da atribuição, revogação de permissão, URLs diretas, histórico paginado, busca, cards e tela pequena.
11. Arquive um controle com justificativa. Confira consulta histórica e ausência de novas operações; os registros e anexos de origem devem continuar preservados.
12. Compare a pendência atribuída no menu Matriz, na Central de Trabalho e na Conformidade. Atualizações repetidas dos gráficos não devem duplicar suas barras.

## Validações e limites desta entrega
Foram exercitados o domínio, as consultas e sua tradução para PostgreSQL, escopos, evidências, impressões digitais, ciclos, índices, elegibilidade e o middleware real com concessão/revogação do módulo Auditoria. A interface foi testada com API simulada, incluindo criação, vínculo, revisão, histórico e tela pequena. As suítes anteriores de admissão, desligamento e patrimônio também foram executadas.

A aplicação do SQL em PostgreSQL Azure e o fluxo ponta a ponta com as contas e dados da equipe ainda dependem da homologação acima. Exportações de auditoria, catálogo de referências normativas e mapeamento integral dos controles das normas permanecem evoluções futuras.
