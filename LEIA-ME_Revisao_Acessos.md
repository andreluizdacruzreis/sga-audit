# SGA — Revisão periódica de acessos, primeira versão

Este pacote contém somente os arquivos novos e alterados, completos, com os caminhos da versão enviada em SGA_Corporativo.zip. Extraia sobre C:\projetos\SGA_Corporativo depois de fazer uma cópia dos arquivos que serão substituídos. As configurações e credenciais do ambiente não estão neste pacote.

## Aplicação — PowerShell

Pare a API antes de substituir os arquivos. Na pasta do projeto:

```powershell
cd C:\projetos\SGA_Corporativo\backend
dotnet build SGA.slnx
```

Se compilar, gere a migração usando o histórico atual do seu projeto:

```powershell
dotnet ef migrations add AddAccessReviewCampaigns --project src/SGA.Infrastructure --startup-project src/SGA.Api --output-dir Persistence/Migrations
dotnet ef migrations script --idempotent --project src/SGA.Infrastructure --startup-project src/SGA.Api --output access-review-campaigns.sql
```

Revise o SQL: a alteração esperada cria `sga.access_review_campaigns` e acrescenta campos e índice em `sga.access_reviews`. Não deve remover tabelas nem colunas existentes. Gere e aplique primeiro em desenvolvimento, com backup conforme o processo do projeto.

```powershell
dotnet ef database update --project src/SGA.Infrastructure --startup-project src/SGA.Api
dotnet run --project src/SGA.Api
```

Em outro terminal:

```powershell
cd C:\projetos\SGA_Corporativo\frontend
npm run build
npm start
```

Use a configuração de banco já existente no seu ambiente. Não foi incluída uma migração gerada neste pacote: o SDK .NET 10 não está disponível no ambiente de preparação. O comando acima gera a migração e o snapshot juntos, a partir do histórico enviado. Não inicie a nova versão da API antes da atualização do banco.

## Como usar

1. Entre com SGA.Admin ou SGA.AccessManager e abra **Gestão de Acessos (SGA) → Revisão de Acessos**.
2. Clique **Nova revisão**, informe nome, responsável ativo e prazo. Departamento e sistema são opcionais; quando ambos são definidos, o escopo é a interseção dos filtros.
3. A campanha inclui os vínculos de acesso ativos e vigentes na criação. Inclui também vínculos de usuários inativos, para que sejam avaliados. Acessos concedidos depois não entram automaticamente nessa campanha.
4. O responsável ou um administrador registra **Manter** ou **Solicitar revogação**, com justificativa obrigatória. Uma decisão registrada não pode ser sobrescrita.
5. O administrador ou gestor de acessos executa a revogação pendente. A operação usa a mesma regra `UserAccess.Revoke` do fluxo existente, com gravação do item e auditoria na mesma operação de banco.
6. Conclua a campanha quando todos os itens tiverem decisão. As revogações solicitadas podem continuar pendentes de execução; a lista mostra a quantidade mesmo depois da conclusão.

A revogação desativa o vínculo no banco do SGA. Esta versão não remove contas ou permissões diretamente do Microsoft 365, Azure ou sistemas de terceiros.

## Permissões

| Ação | Quem pode executar |
| --- | --- |
| Criar campanha e escolher escopo | SGA.Admin, SGA.AccessManager |
| Consultar todas as campanhas | SGA.Admin, SGA.AccessManager, SGA.Auditor |
| Consultar campanhas atribuídas | Usuário autenticado indicado como responsável |
| Decidir e concluir | Responsável indicado ou SGA.Admin |
| Executar revogação | SGA.Admin, SGA.AccessManager |

O responsável usa a claim `user_account_id` da autenticação local atual. Seu cadastro precisa estar associado à conta de login para que ele decida. Um gestor de acessos que não seja o responsável pode executar revogações, mas não registrar decisões em nome do responsável. A API verifica essas permissões, além dos controles da tela.

## Evidências e indicadores

São preservados nome do usuário, sistema, perfil, escopo e ambiente do vínculo no momento da criação. Cada decisão guarda justificativa, ator e timestamp; cada execução guarda ator e timestamp. Criação, decisão, conclusão e execução geram eventos na auditoria existente. `LastReviewedAt` é atualizado quando há decisão.

Os itens usam `AccessReviews`, por isso entram nos indicadores de revisões vencidas e próximas do dashboard existente. As decisões concluídas deixam de contar como pendência de revisão. A lista de campanhas apresenta total, decisões pendentes e revogações pendentes.

A captura é do vínculo e dos nomes do perfil; não é uma cópia de cada permissão ou exceção efetiva. Exportação de evidências, notificações, recorrência, cancelamento e revisão individual de permissões ficam para uma etapa posterior.

## Validação no seu ambiente

- Crie uma campanha em um escopo com acesso vigente; confirme os itens e os contadores.
- Tente um escopo sem acessos e prazo passado: a API deve recusar sem criar campanha.
- Entre com o responsável e registre Manter com justificativa; confirme o histórico e LastReviewedAt.
- Solicite uma revogação; confira que o vínculo continua ativo até a execução.
- Execute a revogação e confirme o vínculo inativo em detalhes do usuário.
- Tente decidir novamente o mesmo item: a API deve responder conflito.
- Tente concluir com decisões pendentes: deve ser recusado.
- Teste um usuário não responsável e um auditor: ambos devem ser impedidos de decidir.
- Confirme eventos da revisão na auditoria e contadores no dashboard.

Verificações realizadas na preparação: sintaxe JavaScript, parsing de todas as views XML e coerência das rotas. Compilação .NET, migração PostgreSQL, build UI5 e testes integrados com login/banco precisam ser realizados no ambiente do projeto.

## Reversão

Restaure os arquivos anteriores e mantenha inicialmente as novas colunas e tabela: a versão anterior não as utiliza. Não execute rollback da migração depois de registrar campanhas sem avaliar a perda das evidências com a equipe responsável pelo banco. Nenhuma operação de Git foi executada.
