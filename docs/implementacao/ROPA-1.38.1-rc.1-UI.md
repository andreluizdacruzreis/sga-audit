# SGA 1.38.1-rc.1 — Correção de interface LGPD/ROPA

## O que muda

- Formulário ROPA dividido em quatro grupos: identificação, dados e base legal, segurança/retenção, transferências/menores.
- Grade responsiva com duas colunas em desktop e uma em telas menores. Todos os Inputs, Selects e TextAreas ocupam a largura disponível.
- Lista com comportamento de pop-in em telas menores, texto quebrando linhas, barra de ações e cabeçalhos separados.
- Descrições curtas de preenchimento e foco no cuidado com dados pessoais.
- Versão do SGA atualizada de `1.38.0-rc.1` para `1.38.1-rc.1`.

## O que NÃO muda

- Nenhum controller JavaScript foi alterado: CRUD, fluxos de aprovação, histórico, exportação e permissões permanecem com os mesmos handlers e bindings.
- Nenhum endpoint, entidade, migration ou tabela PostgreSQL foi modificado.
- Nenhuma configuração Azure ou GitHub foi modificada.

## Como aplicar sem sobrescrever outros módulos

1. Faça backup dos **quatro** arquivos que serão substituídos (view ROPA, manifest e os 2 release.json). O CSS `ropa.css` é novo e isolado: `style.css` não será sobrescrito.
2. Extraia o ZIP diretamente em `C:\projetos\SGA_LGPD` mantendo a estrutura de pastas, depois compile o frontend e o backend.
3. Compile e faça deploy manual apenas em `homolog`, usando o processo ZIP que você já utiliza.
4. Verifique no navegador: pesquisar, criar rascunho, editar, salvar, reabrir, enviar à revisão, histórico, aprovação e a visualização em tela reduzida.

## Conferências antes de publicar

- `cd C:\projetos\SGA_LGPD\frontend; npm run build`
- `cd C:\projetos\SGA_LGPD; dotnet build .\backend\SGA.slnx -c Release`
- Confirmar que as credenciais do slot de homologação não apontam para produção.
- Guardar cópia recuperável do pacote atualmente publicado, antes de realizar o deploy.

**A geração deste ZIP não aplica as alterações no computador, GitHub ou Azure.**
