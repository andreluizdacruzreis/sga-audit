# SGA 1.15.0-rc.1 — Cards e gráficos dos chamados

Esta entrega substitui a lista vertical de barras por cards de estado e gráficos compactos em Gestão de chamados e Meus chamados. É incremental sobre a 1.14.0-rc.1; não altera schema nem exige nova migration.

## Indicadores

- Estados: Novos, Em atendimento, Pendentes, Resolvidos e Fechados. Clique no card aplica o filtro; clique novamente no card ativo remove apenas o estado, preservando a pesquisa.
- SLA: abertos, resolução atrasada, pausados, aguardando primeira resposta, resposta fora do prazo e respondidos no prazo. São indicadores de consulta; não prometem filtros de SLA ainda inexistentes na API.
- Distribuição por estado: quantidades e percentuais calculados sobre os totais retornados pela API nos filtros atuais. A soma considera todos os registros acessíveis, além dos 50 da página.
- Cumprimento da resolução: percentual já calculado pela API. Reabertura, pausas, legados e permissões seguem as regras anteriores.
- Aguardando resposta e resposta fora do prazo podem se sobrepor; os cards não representam categorias somáveis.
- Gráficos sem dependências externas. Textos de chamados e nomes de pessoas não são inseridos no HTML dos gráficos: só rótulos fixos e números validados.
- O layout usa cards com quebra de linha e gráficos lado a lado em telas maiores, empilhados no celular.
- Não há gráfico de evolução temporal nesta entrega: a consulta atual não fornece a série histórica necessária.

## Roteiro de homologação

1. Confirmar versão 1.15.0-rc.1 no cabeçalho após o deploy.
2. Abrir Gestão de chamados; conferir os cinco cards contra os estados existentes e a legenda do gráfico.
3. Clicar em Pendentes; conferir filtro ativo, lista e gráficos restritos a esse estado. Clicar novamente para remover.
4. Combinar pesquisa por código/assunto com um estado; usar Limpar filtros para restaurar a visão.
5. Conferir cenário sem resultados: todos os estados com zero, gráfico neutro, SLA sem base indicado por travessão.
6. Em base com mais de 50 chamados, conferir que o gráfico não muda para apenas os itens da próxima página.
7. Abrir Meus chamados com usuário sem administração; conferir que os indicadores seguem somente os registros autorizados pela API.
8. Conferir resolução no prazo de um chamado conhecido e as métricas de pausados/atrasados.
9. Conferir navegação para chamado, abertura, comentários, filtros, paginação e alertas de SLA.
10. Conferir largura de celular: cards e gráficos quebram em linhas sem exigir rolagem horizontal para os indicadores.

## Verificações de engenharia

Sintaxe dos JavaScripts, parsing do XML/JSON, manipuladores referenciados na view e nove verificações de cálculo, estados vazios, percentuais, normalização de números, clique/toggle, bloqueio durante carga, limpeza e agregados fora da página. XMLs SVG gerados também foram conferidos.

Não foi executado build completo .NET/UI5 nem teste de navegador integrado nesta entrega. O pacote anterior recuperado contém arquivos incrementais, sem a árvore completa de dependências. A publicação pelo script executará o build na sua estrutura completa; a validação do aplicativo ocorrerá em homologação na Azure.
