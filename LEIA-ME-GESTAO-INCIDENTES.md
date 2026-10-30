# SGA — Sistema de Gestão e Auditoria
## 1.4.0-rc.1 — Gestão de Incidentes

Complemento para 1.3.0-rc.2 já validada localmente. A publicação na Azure permanece para a etapa combinada.

## Instalação local

Pare a API e o frontend. Extraia o ZIP na raiz C:\projetos\SGA_Corporativo, substituindo os arquivos completos. Migrations e snapshot anteriores são preservados.

```powershell
cd C:\projetos\SGA_Corporativo\backend
dotnet build
dotnet ef migrations add AddIncidentManagement --project src/SGA.Infrastructure --startup-project src/SGA.Api --output-dir Persistence/Migrations
```

Envie AddIncidentManagement.cs para revisão antes de atualizar. Esperado: adicionar Incidents boolean NOT NULL DEFAULT FALSE em sga.auth_module_access e criar security_incidents, incident_timeline e incident_evidence, com índices, verificações e vínculos. Não deve recriar tabelas anteriores nem remover estruturas existentes.

Após revisão, com a conexão apontando para o banco LOCAL:

```powershell
dotnet ef database update --project src/SGA.Infrastructure --startup-project src/SGA.Api
$env:ASPNETCORE_ENVIRONMENT="Development"
dotnet run --project src/SGA.Api --urls "http://localhost:5080"
```

No outro terminal, na pasta frontend, npm start. Atualize o navegador com Ctrl+F5 e confirme 1.4.0-rc.1. Administradores recebem o módulo automaticamente; outros usuários precisam da liberação Gestão de Incidentes.

## Registro

Cadastro de título, categoria, severidade, responsável ativo, fatos conhecidos, escopo afetado, início conhecido, impactos de confidencialidade/integridade/disponibilidade, dados pessoais e avaliação de comunicação. É possível relacionar um sistema/recurso existente, um usuário e uma versão publicada de política/POP. O escopo textual aceita descrição de outros recursos e usuários afetados.

O código é gerado pelo sistema. A data de registro é a do servidor. O início conhecido não pode ser posterior ao registro. O responsável pode ser qualquer usuário de negócio ativo; para operar o módulo ele também precisa de login e permissão.

Vínculos documentais apontam à versão, preservando a referência quando outra versão é publicada. O módulo Incidentes oferece os dados mínimos para seleção/referência; não libera os módulos Usuários, Acessos ou Políticas. Para consultar o acervo completo de documentos é necessária permissão específica.

## Prazos internos sugeridos

Se os prazos forem deixados em branco no cadastro:

| Severidade | Resposta | Resolução |
| --- | --- | --- |
| Crítica | 15 minutos | 4 horas |
| Alta | 1 hora | 8 horas |
| Média | 4 horas | 24 horas |
| Baixa | 8 horas | 72 horas |

São sugestões desta aplicação, não requisitos de ISO, prazos legais ou SLA já aprovado pela empresa. Ajuste os prazos ao processo interno. No cadastro são contados da data do registro; os prazos calculados aparecem nos detalhes. Alterações posteriores exigem justificativa e preservam os dados anteriores na auditoria/linha do tempo. Alterar severidade na tela não recalcula automaticamente prazos já preenchidos.

A primeira resposta é registrada quando o incidente entra em Triagem. Atraso de resposta conta incidentes em tratamento sem primeira resposta cujo prazo venceu. Atraso de resolução conta incidentes ainda em tratamento após o prazo de resolução. Resolvido e Encerrado saem da contagem de abertos.

## Fluxo

Novo → Triagem → Contido → Em recuperação → Resolvido → Encerrado.

Cada avanço exige descrição da ação e resultado. Use o campo para registrar o que foi executado e referenciar as evidências. O sistema não executa contenção nem recuperação na infraestrutura.

Para resolver, preencha causa raiz, ações corretivas e responsáveis, lições aprendidas e referência da evidência de resolução. Com dados pessoais envolvidos, registre antes a avaliação de comunicação no cadastro (por exemplo, avaliação do responsável por privacidade/DPO, decisão, data e referência). O sistema não determina obrigação legal nem envia notificações.

Encerramento exige validação descrita pelo operador. Resolvidos e encerrados podem ser reabertos para Triagem com justificativa. Reabertura preserva a primeira resposta, os dados históricos e o contador; limpa os marcos atuais de resolução/encerramento. Os prazos permanecem os anteriores até alteração justificada. Os dados da resolução anterior continuam preservados na linha do tempo; os campos da última resolução podem ser revistos na próxima resolução.

Incidentes em tratamento permitem editar responsável, impacto, vínculos e prazos. Resolvido bloqueia essa edição, permitindo confirmar evidências/registrar ações e encerrar ou reabrir. Encerrado fica somente para consulta e reabertura. Não há exclusão de incidentes ou alteração de entradas antigas da linha do tempo: correções são novas ações.

## Evidências

Abra os detalhes → Arquivos de evidência. PDF, PNG, JPG/JPEG, TXT/LOG e CSV; até 10 MiB por arquivo, 20 arquivos e 100 MiB por incidente, contando invalidados. Arquivos ficam no PostgreSQL, com autor, data, descrição e SHA-256. O conteúdo é validado conforme o formato e o hash é conferido no download. Invalidação exige justificativa e preserva o arquivo. Duplicatas válidas de conteúdo no mesmo incidente são recusadas.

Após encerramento, não é possível anexar ou invalidar evidências sem reabrir. Download histórico continua disponível. A validação de formato/hash não substitui antivírus, cadeia de custódia formal, assinatura digital ou controles de acesso da infraestrutura. Não inclua senhas/segredos nos campos ou anexos.

## Indicadores

Cards: em tratamento, críticos abertos, atrasos de resposta/resolução, incidentes abertos com dados pessoais e tempo médio de resolução em horas. O tempo médio considera incidentes atualmente resolvidos/encerrados com resolução nos últimos 30 dias, da data de registro até a resolução atual. Reabertos sem nova resolução deixam essa métrica até serem resolvidos novamente.

O gráfico mostra o total por categoria e a quantidade em tratamento. Pesquisa por código/título/escopo delimita os dados dos cards e gráfico. Filtros de estado/severidade restringem somente a lista. Há limite de 1000 incidentes carregados, com aviso de truncamento; os indicadores representam esse conjunto. Datas de exibição usam Brasília; datas digitadas usam o fuso do navegador.

## Teste inicial

1. Abra Gestão de Incidentes pelo menu lateral. Registre um incidente fictício de falha de backup, com você como responsável, início agora e escopo preenchido. Deixe prazos em branco para conferir a sugestão.
2. Relacione uma versão publicada de política/POP e confira a referência nos detalhes.
3. Registre uma ação e anexe/baixe um TXT ou PDF. Tente duplicar; invalide e confira a preservação.
4. Avance: Triagem, Contido, Em recuperação. Confira a linha do tempo e primeira resposta.
5. Resolva preenchendo causa raiz, ações corretivas, lições e evidência; encerre com a validação.
6. Confira que não há edição nem novos anexos quando encerrado. Reabra com justificativa e verifique o histórico, contador e edição.
7. Libere somente Gestão de Incidentes para Ana e confirme suas operações. Sem esse módulo, o usuário não deve visualizar menu/card nem acessar /api/v1/incidents.
8. Confira a Auditoria: CREATE_SECURITY_INCIDENT, EDIT_SECURITY_INCIDENT, NOTE_SECURITY_INCIDENT, TRANSITION_SECURITY_INCIDENT, ATTACH_INCIDENT_EVIDENCE, DOWNLOAD_INCIDENT_EVIDENCE e VOID_INCIDENT_EVIDENCE.

## Validação técnica

Compilação sem erros/avisos. Verificados fluxo de estados e reabertura, timestamps, preservação de evidência, modelo/índices/relações, tradução SQL, proteção das 11 rotas, justificativas extensas, matriz de permissões, navegação dos menus e fluxos simulados da interface/anexos. A integração real com PostgreSQL e navegador será validada no ambiente local acima.
