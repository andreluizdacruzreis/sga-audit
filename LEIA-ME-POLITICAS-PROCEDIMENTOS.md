# SGA — Sistema de Gestão e Auditoria
## 1.3.0-rc.1 — Políticas e Procedimentos

Complemento para 1.2.0-rc.2 testada localmente. Publicação na Azure somente na etapa combinada.

## Instalação local

Pare a API e o frontend. Extraia o ZIP na raiz C:\projetos\SGA_Corporativo, substituindo os arquivos completos. Migrations existentes e snapshot não são substituídos.

```powershell
cd C:\projetos\SGA_Corporativo\backend
dotnet build
dotnet ef migrations add AddGovernanceDocuments --project src/SGA.Infrastructure --startup-project src/SGA.Api --output-dir Persistence/Migrations
```

Antes de atualizar o banco, envie AddGovernanceDocuments.cs para revisão. Esperado: adicionar Documents boolean NOT NULL DEFAULT FALSE a sga.auth_module_access e criar governance_documents, governance_document_versions e governance_document_files, com índices e vínculos. Não deve recriar estruturas de Backups/Evidências nem remover tabelas existentes.

Após a revisão, com conexão apontando para o banco LOCAL:

```powershell
dotnet ef database update --project src/SGA.Infrastructure --startup-project src/SGA.Api
$env:ASPNETCORE_ENVIRONMENT="Development"
dotnet run --project src/SGA.Api --urls "http://localhost:5080"
```

No outro terminal, na pasta frontend, npm start. Atualize o navegador e confira 1.3.0-rc.1. O administrador recebe o módulo automaticamente. Para Ana e outros usuários, libere Políticas e Procedimentos na tela de permissões de módulos.

## Conceitos

- Política define diretrizes; POP descreve uma atividade. Também há Norma, Plano, Manual e Instrução de trabalho.
- Código e tipo identificam permanentemente o documento. Há versões numéricas sequenciais e no máximo uma em elaboração/aprovação e uma publicada por documento.
- Cada versão tem título, categoria, escopo, classificação, responsável, aprovador, política de referência opcional, vigência, revisão, link e descrição das alterações.
- Link oficial deve usar HTTPS sem credenciais. Para enviar à aprovação é necessário link ou PDF; ambos podem coexistir.
- PDF até 10 MiB e 100 páginas. Substituições no rascunho preservam PDFs anteriores, disponíveis no histórico (até 20 PDFs por versão). Não há exclusão automática.
- Classificação é metadado. Todos os operadores deste módulo consultam todo o acervo, inclusive versões antigas e PDFs substituídos. Não há permissão individual por documento. O acesso ao link externo segue as permissões do repositório de origem.
- O conteúdo de um link externo pode mudar no repositório; use o PDF anexado para preservar a cópia documental aprovada.

## Fluxo

1. Cadastre e salve o rascunho. Abra os detalhes para editar ou anexar PDF.
2. Envie para aprovação com justificativa. O aprovador deve ser ativo, ter login e acesso ao módulo.
3. O aprovador indicado rejeita (retorno ao rascunho) ou aprova/publica. Ele deve ser diferente do responsável e de quem enviou. Mesmo o administrador não aprova em lugar do usuário indicado.
4. A data de vigência já deve ter chegado para publicar. A versão anterior torna-se obsoleta na mesma transação; a nova fica protegida contra edição.
5. Alterações de conteúdo publicado exigem nova versão e aprovação. A anterior permanece publicada enquanto a nova está em elaboração/aprovação.
6. Também é possível tornar a publicação obsoleta com justificativa ou retirar um envio da aprovação para corrigir o rascunho.

Revisão vencida gera um indicador, sem obsolescência automática. Assinatura digital, aceite/ciência de colaboradores, notificações e tarefas automáticas não fazem parte desta entrega.

## Testes locais

- Libere somente Políticas e Procedimentos para Ana, para testar isolamento.
- Como administrador, crie POL-SI-001 / Política: você como responsável, Ana como aprovadora, vigência hoje, revisão futura, link HTTPS e PDF.
- Abra e baixe o PDF. Substitua por outro ainda no rascunho e confira que o anterior permanece disponível com autor/data/hash.
- Envie para aprovação. Como responsável, você não deve poder aprovar.
- Como Ana, rejeite com justificativa. Como administrador, confira a decisão e reenvie. Como Ana, aprove e publique.
- Confira que a versão publicada não permite edição. Crie uma nova versão e repita a aprovação: a anterior deve ficar obsoleta no histórico.
- Crie um POP vinculado à política e use o botão para consultar a política de referência.
- Confira pesquisa, filtros e cards. Cards consideram a pesquisa carregada; filtros de tipo/estado restringem somente a lista.
- Sem o módulo, o usuário não deve ver menu/card nem acessar /api/v1/documents.
- Na Auditoria, confira CREATE_GOVERNANCE_DOCUMENT, EDIT_DOCUMENT_DRAFT, ATTACH_DOCUMENT_PDF, SUPERSEDE_DRAFT_DOCUMENT_PDF, DOCUMENT_SUBMIT, DOCUMENT_REJECT, DOCUMENT_APPROVE, SUPERSEDE_DOCUMENT_VERSION e DOWNLOAD_DOCUMENT_PDF, conforme as ações realizadas.

## Validação técnica

Compilação sem erros/avisos; testes do fluxo de estados, segregação de aprovação, URLs, preservação de PDFs, modelo EF/índices/relações, tradução SQL e proteção das rotas. Matriz de permissões dos cinco módulos e ações da interface verificadas com simulação. Integração real com PostgreSQL e navegador será confirmada no ambiente local.
