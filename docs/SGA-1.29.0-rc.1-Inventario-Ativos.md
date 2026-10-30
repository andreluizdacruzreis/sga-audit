# SGA 1.29.0-rc.1 — Inventário de ativos e governança

## Escopo

Primeira etapa do inventário central de ativos físicos. Evolui o cadastro existente: notebooks, desktops, monitores, celulares/telefones, tablets, periféricos e outros equipamentos. Sistemas e licenças continuam na Gestão de Acessos.

O responsável pela gestão administra o ativo; o responsável em custódia é quem recebeu o equipamento. São papéis distintos e não alteram as permissões dos usuários.

Campos novos: departamento gestor, responsável ativo pela gestão, criticidade (não avaliada, baixa, média, alta, crítica) e classificação da informação tratada (não classificada, pública, interna, confidencial, restrita). As classificações devem seguir as políticas internas. Não representam uma análise automática de risco ou certificação.

Ativos antigos mantêm IDs, patrimônios, séries, custódias e termos. Novos campos iniciam sem responsável/departamento e como não classificados, com card de pendências. Um gestor que se torne inativo passa a gerar pendência; substitua-o ao editar o cadastro. Campos de governança opcionais permitem regularização gradual, sem bloquear todo o estoque existente.

## Operação

1. Acesse **Patrimônio → Inventário de Ativos**.
2. Edite um ativo existente ou cadastre um equipamento; complete a governança e, ao editar, informe a justificativa.
3. Combine busca, situação, tipo, departamento e governança a completar. Os cards e a distribuição por tipo representam o inventário completo visível, não só o resultado do filtro. O filtro por usuário limita aos equipamentos presentes no histórico desse usuário.
4. Use Histórico para custódias e termos; Trilha do ativo mostra autor, data, ação e justificativa das alterações e movimentações auditadas como Notebook, em páginas de 20. Reservas, documentos, chamados e conferências mantêm suas trilhas específicas nos módulos de origem. A trilha não é armazenamento imutável contra administradores do banco.

Situações operacionais: disponível, manutenção, baixado e extraviado. Em uso e reservado são calculados pela custódia e pelo chamado, sem edição manual. Aguardando liberação identifica um ativo operacionalmente disponível que ainda possui conferência de retorno sem liberação registrada. A tela impede nova entrega até regularizar pelo recolhimento ou atualização de disponibilidade. Regras existentes de concorrência, reserva, devolução, termos e tratamento de dados continuam aplicadas no servidor.

Esta etapa não adiciona ordem de manutenção, garantia, inventário por agente, leitura de rede, baixa com descarte certificado ou sanitização universal de todas as devoluções. Os controles de tratamento de dados existentes no desligamento foram preservados; a classificação nova não substitui esses controles.

## Permissões e privacidade

O módulo Patrimônio usa a permissão existente Notebooks; administradores mantêm acesso. Sem essa permissão, a consulta pessoal conserva só os equipamentos e custódias próprios e oculta departamento gestor, responsável pela gestão, criticidade e classificação. As novas opções de cadastro e a trilha exigem a permissão no servidor. Não coloque senhas, dados de clientes ou dados sensíveis nas observações/justificativas; os operadores autorizados de Patrimônio consultam esses registros.

## Instalação na homologação

Base necessária de código: **1.28.0-rc.1 completa**. Este ZIP é uma atualização incremental com arquivos completos alterados; extraia na raiz C:\projetos\SGA_Corporativo, substituindo os arquivos correspondentes. Não publique este ZIP de fontes diretamente na Azure.

Faça cópia de segurança do banco de homologação. Migration nova: **20261025122827_AddAssetInventoryGovernance**. Escolha apenas uma rota para atualizar o banco:

- SQL manual: execute o arquivo inteiro `docs/SGA-1.29.0-rc.1-Migration.sql` se o banco já tem a 1.28. Se houver versões anteriores faltantes, use `docs/SGA-1.29.0-rc.1-Atualizacao-Acumulada.sql` em vez do delta. Ambos são idempotentes, transacionais e UTF-8 sem BOM. Se houver erro, execute ROLLBACK separadamente e investigue o primeiro erro.
- EF com a conexão de homologação já configurada: na pasta backend execute `dotnet ef database update --project src/SGA.Infrastructure --startup-project src/SGA.Api`. A migração já acompanha o pacote: **não execute migrations add**.

Confirme a migration em public."__EFMigrationsHistory". Depois, na raiz do projeto:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\Publish-Azure.ps1 -Slot homolog
```

Use o comando de deploy e o ZIP de publicação informados pelo script. Acesse homologação, atualize o navegador e confirme **1.29.0-rc.1**. Somente após aprovação, promova o mesmo artefato de publicação para o outro ambiente.

## Roteiro de homologação

- Confira quantidades e histórico de ativos antigos antes/depois; nenhuma custódia ou termo deve ser recriada.
- Classifique um monitor, defina departamento e responsável pela gestão; entregue para outra pessoa ativa. Os responsáveis devem aparecer separados.
- Teste filtros combinados, contagens e distribuição. Um ativo sem governança deve aparecer na pendência.
- Abra a trilha, altere com justificativa e confirme autor, data e nova entrada.
- Valide reserva pelo chamado, entrega, devolução e bloqueio de entrega duplicada. Um ativo reservado não pode ser entregue manualmente.
- Valide recolhimento de desligamento: tratamento de dados/documentos pendentes continuam bloqueando liberação. Conclua a conferência pelo fluxo existente.
- Um usuário sem Patrimônio deve continuar vendo apenas seu histórico próprio, sem os novos dados gerenciais. Um usuário com módulo deve conseguir gerir os ativos.
- Edite em duas sessões: a segunda gravação desatualizada deve ser recusada.

## Verificações da entrega

A compilação, os testes automatizados e o SQL serão registrados no LEIA-ME após validação. A execução real das migrations no PostgreSQL Azure, o acabamento visual e o fluxo completo dependem da homologação. Não foi realizado deploy nesta entrega.
