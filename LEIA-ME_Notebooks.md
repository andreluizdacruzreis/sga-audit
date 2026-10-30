# Notebooks e Custódia — validação local

Extraia este pacote na raiz C:\projetos\SGA_Corporativo, substituindo os arquivos completos incluídos. O pacote foi montado sobre o SGA_Codigo_Atualizado.zip enviado em 15/10/2026. Não altera credenciais ou configurações de conexão.

## Instalação local

1. Pare a API local. Mantenha a conexão local em seus User Secrets; não configure a conexão Azure neste terminal.
2. Na pasta backend, compile:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet build
```

3. Se compilou, gere a migration:

```powershell
dotnet ef migrations add AddNotebookCustody --project src/SGA.Infrastructure --startup-project src/SGA.Api --output-dir Persistence/Migrations
```

Envie a migration para revisão antes de aplicar. Deve criar sga.notebooks e sga.notebook_custodies, índices e chaves; não remover tabelas existentes. O snapshot será atualizado pelo EF local.

4. Após a revisão, aplique na base LOCAL:

```powershell
dotnet ef database update --project src/SGA.Infrastructure --startup-project src/SGA.Api
```

5. Inicie a API local em http://localhost:5080 e o frontend com npm start. Atualize o navegador com Ctrl+F5. Menu: Gestão de Ativos > Notebooks e Custódia.

## Funcionalidades

- Patrimônio e série obrigatórios, únicos, normalizados em maiúsculas e imutáveis nesta primeira versão. Fabricante e modelo obrigatórios; hostname e observações opcionais.
- Administrador cadastra/edita; administrador ou SGA.AccessManager entrega, devolve e transfere; SGA.Auditor consulta tudo; demais usuários consultam somente as próprias custódias. As regras são aplicadas na API.
- Situações: disponível, em uso (calculada), manutenção, baixado e extraviado. Para alterar situação de notebook em custódia, primeiro registre a devolução.
- Datas de entrega/devolução até hoje (Brasília); previsão opcional e não anterior à entrega. Não permite data anterior ao último encerramento. Transferência pode ocorrer no mesmo dia, sem sobrepor custódias abertas.
- Uma única custódia aberta por notebook, garantida também no PostgreSQL por índice único parcial. Usuário pode receber vários notebooks.
- Movimentações usam bloqueio de linha e revisão para impedir sobrescritas entre operadores. Transferência encerra e abre custódias na mesma transação, com auditoria.
- História preserva o nome e e-mail no momento da entrega, condições, acessórios, observações e operador. Não há exclusão de custódias.
- Filtro por usuário lista todos os notebooks já recebidos. Histórico do notebook lista responsáveis e períodos. Atalho no detalhe do usuário.
- Responsável que foi desligado continua com custódia aberta até a devolução física: sinalização no inventário e filtro de pendências. Não encerra custódia automaticamente.
- Auditoria: CREATE_NOTEBOOK, UPDATE_NOTEBOOK, DELIVER_NOTEBOOK, RETURN_NOTEBOOK, TRANSFER_NOTEBOOK. Justificativa obrigatória nas alterações e movimentações.
- Trata-se de responsabilidade/posse registrada. Não coleta logins no Windows e não se integra ao Intune nesta etapa. Sem termos/anexos ainda.

## Testes de aceitação local

1. Admin: cadastrar NB-TESTE-001, série SERIE-TESTE-001; tentar duplicar patrimônio/série: deve recusar.
2. Entregar à Ana com condições e acessórios; inventário mostra Ana e situação Em uso. Ação Entregar desaparece.
3. Em outra aba manter uma versão antiga; depois de movimentar na primeira, tentar movimentar na segunda: deve recusar e pedir atualização.
4. Transferir Ana > outro usuário ativo: Ana ganha encerramento, novo usuário custódia aberta; histórico do mesmo notebook mostra ambos.
5. Tentar transferência para o mesmo responsável ou com data anterior à entrega: deve recusar.
6. Devolver com condição, acessórios recebidos e justificativa: notebook volta a disponível. Histórico mantém as custódias encerradas.
7. Dar dois notebooks ao mesmo usuário: permitido. Abrir detalhe do usuário > Histórico de notebooks e conferir ambos.
8. Alterar notebook disponível para manutenção: entrega indisponível. Retornar a disponível com justificativa.
9. Ana: consulta suas próprias custódias; não vê cadastrar/editar/movimentar, nem histórico de terceiros. Auditor: consulta geral sem mutações. Gestor: movimenta sem cadastro/edição.
10. Com notebook em custódia, desligar usuário de teste: pendência física aparece no inventário. Registrar devolução continua permitido para gestor/admin.
11. Conferir eventos na auditoria com antes/depois e justificativa.

## Publicação posterior

Não publique este pacote na Azure antes de validar localmente. Depois da aceitação, gerar script SQL idempotente da migration nova e executar na homologação, seguido da geração do ZIP completo pelo script Publish-Azure.ps1 já corrigido para Linux. A pasta de publicação é recriada; as tabelas novas devem existir antes da nova versão iniciar uso do módulo.

## Verificação realizada aqui

Sintaxe de todos os JS, parsing de todos os XMLs, manifesto e rotas; testes de busca com acentos, filtros de situação, inventário histórico por usuário, pendências e datas. O ambiente não dispõe do SDK .NET nem de acesso ao banco local; compilação, geração da migration e testes transacionais precisam ser realizados localmente.
