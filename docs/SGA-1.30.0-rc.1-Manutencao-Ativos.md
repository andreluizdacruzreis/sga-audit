# SGA 1.30.0-rc.1 — Garantia e manutenção de ativos

## O que foi acrescentado

No inventário, o cadastro ganha fornecedor, referência documental da compra, data da aquisição, custo opcional em reais e vencimento da garantia. Os campos são opcionais, preservando dados antigos. O sistema aceita custos não negativos com até duas casas decimais e não aceita aquisição futura ou garantia anterior à compra. Garantia sem compra conhecida pode ser informada; o campo de garantia desconhecido permanece vazio.

O inventário mostra garantias vencendo nos próximos 30 dias, incluindo o dia atual e o trigésimo dia, e quantidade de ativos com manutenção aberta. Os indicadores abrangem o inventário completo visível; o histórico e os filtros existentes permanecem disponíveis.

A tela de Manutenções tem cards de casos abertos, aguardando conferência, atrasos e custo registrado; o gráfico apresenta até cinco ativos por maior custo e a quantidade de registros de manutenção de cada um. Os totais abrangem o filtro de ativo/chamado inteiro; o filtro de situação afeta os registros exibidos. Histórico em páginas de 20, sem excluir as manutenções concluídas ou canceladas.

## Fluxo

1. Abra um chamado e coloque-o **Em atendimento** ou **Pendente**, com responsável ativo atribuído.
2. Registre a devolução formal do equipamento, se estiver em custódia. Cancele/conclua qualquer reserva pelo fluxo existente.
3. No detalhe do chamado, clique em **Manutenção de ativos vinculada ao chamado**, ou acesse **Patrimônio → Inventário de Ativos → Manutenções**. Também há botão por ativo.
4. Clique em Iniciar manutenção, selecione chamado e ativo, informe início, previsão e defeito (mínimo 20 caracteres). Você será o responsável inicial. O início não pode anteceder a última devolução ou conferência de manutenção anterior. A gravação revalida disponibilidade e proteção de informações.
5. O ativo muda para **Em manutenção**, impedindo reserva, entrega e alteração manual para outra situação enquanto houver manutenção aberta. Chamados com manutenção pendente não podem ser resolvidos/fechados.
6. O responsável registra diagnóstico, assistência técnica ou execução interna, serviço realizado, referência de evidência, custo total e data do serviço. O registro passa a **Aguardando conferência**; o ativo continua indisponível.
7. **Outro operador autorizado**, diferente do responsável e do executor que enviou o serviço, registra os testes e a decisão. Aprovar conclui a manutenção e disponibiliza o ativo se não houver reserva, custódia, preservação ou conferência de dados pendente. Reprovar volta para execução, sem disponibilizar.
8. No retrabalho, o responsável corrige e reenvia para nova conferência. Outro operador pode assumir a execução com justificativa, útil em trocas de equipe. A data do retrabalho não pode anteceder a conferência anterior. O custo informado em cada envio é o **total atualizado da mesma manutenção**, não uma parcela adicional; os valores anteriores permanecem na auditoria.
9. Depois da conclusão, resolva/feche o chamado pelo fluxo habitual. Os registros de manutenção são históricos e não podem ser silenciosamente sobrescritos ou reabertos; outro atendimento gera nova manutenção.

Um cancelamento exige justificativa e é permitido somente em execução, antes de registrar qualquer serviço. Não é possível cancelar um serviço enviado/reprovado para contornar a conferência. O cancelamento **mantém o equipamento em manutenção**; a posterior disponibilização sem serviço exige atualização explícita do cadastro, com justificativa e conferências existentes. Cancelamento não comprova reparo.

Uma garantia próxima do vencimento é um indicador, sem abertura automática de chamado ou contato com fornecedor. Não foram adicionados e-mails, integrações externas, contabilidade/depreciação, arquivos de nota fiscal, descarte certificado ou ordem de compra. A referência documental e a evidência são textos/referências informados pelo operador; anexos permanecem no chamado conforme suas permissões. Uma referência não valida automaticamente o conteúdo do documento.

## Acesso e segurança da informação

Consulta técnica e financeira exige o módulo **Patrimônio (Notebooks)**. A consulta pessoal dos equipamentos próprios não recebe fornecedor, compra, garantia, custo ou registros de manutenção. A manutenção é um registro patrimonial, compartilhado com os operadores de Patrimônio. Não copie dados pessoais de RH, senhas ou dados de clientes nos textos; o chamado original não é copiado automaticamente.

Para iniciar, assumir, enviar serviço, cancelar ou conferir, o operador também precisa de **Chamados (Tickets)** e permissão de atendimento no departamento atual do chamado (ou administração). As permissões são reavaliadas no servidor a cada requisição. Código do chamado fica oculto na listagem se o usuário não puder consultar o chamado original. As notas geradas automaticamente no chamado são **internas** e indicam apenas ativo, ação e identificador de manutenção; os detalhes técnicos/financeiros ficam no Patrimônio.

A conferência requer pelo menos duas pessoas autorizadas. Se existir só um operador, habilite outro operador para conferir; o sistema não permite autoaprovação nem mesmo para administradores. Se o responsável pelo chamado ficar inativo, reatribua o chamado antes de prosseguir. O responsável da manutenção pode ser substituído por outro operador autorizado através de Assumir manutenção, com justificativa, enquanto estiver em execução.

São preservados índices de custódia e reserva únicas, proteção de devoluções de desligamento e tratamento de informações. O banco adiciona unicidade de manutenção aberta por ativo, concorrência por revisão, referências restritivas e validações de estado, custo, datas e conferente independente. As trilhas registram ações e decisões; não são armazenamento imutável contra administradores do banco nem certificação automática ISO/LGPD.

Os cadastros antigos de situação Em manutenção permanecem como estavam e não geram manutenção fictícia. Se desejar formalizar, registre um novo caso vinculado ao chamado conforme as datas reais.

## Instalação em homologação

Este ZIP é uma **atualização incremental sobre o código completo 1.29.0-rc.1**. Extraia na raiz `C:\projetos\SGA_Corporativo`, substituindo os arquivos. Não publique o ZIP de fontes diretamente no App Service.

Faça backup do banco de homologação e escolha uma forma de atualização:

- Banco já na 1.29: execute o arquivo inteiro `docs/SGA-1.30.0-rc.1-Migration.sql`.
- Banco com migrações anteriores faltantes: use `docs/SGA-1.30.0-rc.1-Atualizacao-Acumulada.sql` em vez do delta.
- Alternativamente, com a conexão de homologação configurada, na pasta backend: `dotnet ef database update --project src/SGA.Infrastructure --startup-project src/SGA.Api`.

Migration nova: **20261025125335_AddAssetMaintenance**. Ela já acompanha o pacote com Designer e snapshot. **Não execute migrations add** nem preencha `__EFMigrationsHistory` manualmente. Os SQL são transacionais e UTF-8 sem BOM. Em caso de erro, execute ROLLBACK separadamente e investigue o primeiro erro.

Na raiz, gere a publicação e execute o comando de deploy indicado pelo script:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\Publish-Azure.ps1 -Slot homolog
```

Confirme a versão **1.30.0-rc.1** e valide o roteiro abaixo. Promova o mesmo ZIP de publicação para o outro ambiente somente depois da aprovação. Não há novas variáveis de ambiente para esta entrega.

## Roteiro de homologação

- Confira preservação dos ativos, custódias, termos e chamados antigos.
- Cadastre compra e garantia de um ativo; teste data futura, custo negativo e garantia anterior à aquisição. Valide o card com garantia em até 30 dias.
- Com operador de Chamados e Patrimônio, inicie atendimento de um chamado, atribua responsável e inicie manutenção de ativo livre. Confira situação e nota interna.
- Tente reservar/entregar o ativo, alterar para Disponível e resolver o chamado. As operações devem ser recusadas enquanto houver manutenção aberta.
- Informe serviço, evidência e custo. O executor não deve conseguir aprovar sua própria conferência.
- Com outro operador autorizado, reprove, confira manutenção mantida e faça retrabalho; depois aprove com testes e decisão. O ativo deve ficar disponível, com histórico/custo preservados, e o chamado poderá ser finalizado.
- Teste duas sessões tentando iniciar manutenção do mesmo ativo: apenas uma deve ser criada. A segunda operação com revisão antiga deve ser recusada.
- Teste cancelamento antes de serviço: o ativo deve permanecer em manutenção. Teste tentativa de cancelamento após serviço: deve ser recusada.
- Confira usuário sem Chamados: pode consultar manutenção se tiver Patrimônio, mas não tratar nem consultar código de chamado sem visibilidade. Usuário apenas com consulta pessoal não recebe dados gerenciais novos.
- Valide devolução/desligamento com preservação ou conferência de dados pendente: não deve ser liberado através da manutenção.
- Compare cards, filtro de situação, histórico e gráfico; custos de retrabalho representam o total atualizado do caso.

## Limites de validação

A compilação, os testes automatizados, a geração das migrações e a análise de sintaxe SQL são verificados na entrega. A aplicação real da migration no PostgreSQL Azure, o acabamento visual e o fluxo completo entre operadores dependem de homologação. Nenhum deploy foi realizado automaticamente.
