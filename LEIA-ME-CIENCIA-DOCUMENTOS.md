# SGA — Sistema de Gestão e Auditoria
## 1.5.0-rc.1 — Ciência de políticas e procedimentos

Complemento para 1.4.0 estável. Instalação e testes primeiro no ambiente LOCAL. Não publicar na Azure nesta etapa.

## Instalação

Pare a API e o frontend. Extraia o ZIP na raiz C:\projetos\SGA_Corporativo, substituindo os arquivos completos. Migrations e snapshot anteriores não são substituídos.

```powershell
cd C:\projetos\SGA_Corporativo\backend
dotnet build
dotnet ef migrations add AddDocumentAcknowledgements --project src/SGA.Infrastructure --startup-project src/SGA.Api --output-dir Persistence/Migrations
```

Envie AddDocumentAcknowledgements.cs para revisão antes de atualizar o banco. Esperado: criar somente sga.document_audiences e sga.document_acknowledgements, com índices, vínculos e restrições. Não deve recriar tabelas ou remover estruturas anteriores.

Após revisão, com conexão apontando para o banco LOCAL:

```powershell
dotnet ef database update --project src/SGA.Infrastructure --startup-project src/SGA.Api
$env:ASPNETCORE_ENVIRONMENT="Development"
dotnet run --project src/SGA.Api --urls "http://localhost:5080"
```

Em outro terminal, na pasta frontend, npm start. Atualize com Ctrl+F5 e confira 1.5.0-rc.1.

## Distribuição e acompanhamento

Como administrador ou operador de Políticas e Procedimentos, abra o documento → Distribuir e acompanhar ciência. Só é possível distribuir a versão atualmente publicada.

Escolha usuários ou um departamento e informe prazo de 1 a 365 dias e justificativa. São elegíveis usuários de negócio ativos com conta de login. O prazo vence no fim do dia indicado, em Brasília. Há limite de 2000 destinatários ativos por documento.

O departamento seleciona as pessoas elegíveis naquele momento; não cria um vínculo dinâmico com o departamento. Novos integrantes exigem outra distribuição. Mudanças posteriores de departamento não retiram destinatários automaticamente: o operador deve revisar o público.

Uma distribuição repetida não duplica uma ciência vigente da mesma versão e não altera seu prazo original. O prazo configurado no destinatário passa a valer para publicações futuras. Se uma atribuição anterior foi cancelada, uma nova distribuição pode criar outra pendência, preservando o cancelamento antigo no histórico.

A tela mostra os indicadores da versão publicada atual: destinatários vigentes, confirmadas, pendentes, atrasadas e percentual. O percentual usa confirmadas / (confirmadas + pendentes), excluindo canceladas/substituídas. O histórico mostra colaborador, versão, prazo, data de consulta/confirmação e declaração. O relatório exibe até 2000 linhas, com aviso; seus indicadores consideram todos os registros vigentes da publicação atual.

## Área pessoal

Minhas ciências aparece no menu e na página inicial para usuários autenticados, ativos e sem troca de senha pendente. Não exige acesso ao módulo Políticas e Procedimentos e não libera outros módulos administrativos. Um usuário sem módulos administrativos pode usar somente esse serviço pessoal e os serviços de autenticação já existentes.

O colaborador vê apenas suas atribuições. Abra o registro, consulte o link e/ou PDF aprovado, leia o documento e marque a declaração para confirmar. O servidor registra a declaração da aplicação, vinculada ao titular e à versão; o cliente não escolhe o usuário confirmado. Nem o administrador pode confirmar por outra pessoa por essa API.

A confirmação é uma declaração pessoal de leitura, não assinatura digital nem prova técnica de compreensão. A abertura dos detalhes registra uma consulta; não comprova que o conteúdo foi lido. Download e confirmação são eventos distintos na auditoria. Acesso ao link externo depende das permissões do repositório de origem.

Os cards mostram pendências, atrasos e confirmações de todo o histórico do titular. A lista exibe até 2000 registros, com pendências primeiro e aviso de limite. O filtro inicial mostra pendências; selecione todos os registros ou confirmadas para consultar o histórico.

## Novas versões e retiradas

Na mesma transação que publica uma nova versão, a aplicação encerra as pendências anteriores como substituídas e cria novas pendências para destinatários ativos, com cadastro ativo e login. O prazo é calculado da nova publicação em Brasília, usando os dias configurados por destinatário.

Confirmações anteriores não são apagadas e não atendem à nova versão. Quem ainda não confirmou a versão antiga deve confirmar somente a nova versão. Usuários inativos ou sem login não recebem nova atribuição naquela publicação. Usuários cadastrados depois exigem distribuição manual.

Tornar uma publicação obsoleta sem substituta encerra suas pendências, sem novas atribuições. As configurações de destinatários permanecem para eventual publicação futura.

Retirar destinatário exige justificativa, cancela as pendências deste documento e interrompe convocações futuras. Confirmações anteriores continuam no histórico. Para reativar o destinatário, faça outra distribuição da versão publicada.

Pendências canceladas/substituídas ficam no histórico pessoal, sem acesso ao conteúdo por aquela atribuição. Confirmações já realizadas permitem consultar a cópia histórica confirmada. Usuário de negócio inativo não acessa a aplicação.

## Roteiro de testes

1. Use uma política já publicada. Distribua sua versão para Ana, com prazo de 10 dias e justificativa. Confira uma pendência no acompanhamento.
2. Repita o envio para Ana: deve informar registro já vigente, sem duplicação ou mudança do prazo.
3. Entre como Ana, inclusive sem o módulo Políticas e Procedimentos. Abra Minhas ciências pelo menu e pela página inicial. Não deve enxergar o acervo administrativo ou outros módulos não liberados.
4. Abra a atribuição, consulte o documento/link e tente confirmar sem marcar a declaração: deve ser bloqueado. Marque e confirme. Confira estado e histórico.
5. Como operador, confira o percentual e a data da confirmação de Ana.
6. Distribua também para outro usuário que deixará a ciência pendente. Crie nova versão, anexe o PDF e conclua sua aprovação pelo fluxo existente. Ana e o outro destinatário ativo devem receber novas pendências; a confirmação anterior de Ana permanece e a pendência antiga do outro usuário fica substituída.
7. Como Ana, confira que a nova versão exige nova confirmação. Consulte a versão antiga confirmada pelo histórico.
8. Retire um destinatário com justificativa: pendências devem ser canceladas e novas versões não devem convocá-lo. Redistribua se desejar reativar, conferindo a preservação do cancelamento.
9. Teste distribuição por departamento e confira os usuários ativos com login selecionados naquele momento.
10. Confira na Auditoria DISTRIBUTE_DOCUMENT_SCIENCE, VIEW_ASSIGNED_DOCUMENT, DOWNLOAD_ASSIGNED_DOCUMENT, CONFIRM_DOCUMENT_SCIENCE, RENEW_DOCUMENT_SCIENCE, RETIRE_DOCUMENT_SCIENCE e REMOVE_DOCUMENT_AUDIENCE, conforme as operações.

## Escopo e validação

Não há envio automático de e-mails, assinatura digital, integração com RH, aceite coletivo ou migração automática das confirmações entre versões. O conteúdo de links externos pode mudar; anexe o PDF à versão antes de publicar para preservar a cópia aprovada.

Compilação .NET sem erros/avisos; verificados modelo/índices, estados, regras de acesso pessoal, declaração, restrições de conteúdo cancelado, tradução SQL, autorização das rotas, matriz de permissões, rotas do menu e fluxos simulados da interface. A execução integrada com PostgreSQL e navegador, inclusive publicação com renovação, será validada localmente pelo roteiro acima.
