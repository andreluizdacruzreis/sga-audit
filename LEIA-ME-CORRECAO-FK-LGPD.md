# SGA 1.40.x — Correção da migration AddLgpdActionPlans

Este pacote contém apenas o arquivo de migration C# corrigido.
Foram corrigidas as seis chamadas `table.ForeignKey` para usar os argumentos nomeados
`principalSchema`, `principalTable` e `principalColumn`.

**Não executar o SQL gerado antes desta correção**.

1. Confirmar que está na pasta local `C:\projetos\SGA_LGPD`.
2. Fazer backup do arquivo de migration anterior.
3. Extrair este ZIP na raiz do projeto (sobrescrevendo somente a migration).
4. Compilar o backend e gerar um **novo SQL** pelo Entity Framework.
5. Validar se a migration não foi parcialmente aplicada ao banco exclusivo de homologação.
6. Executar SQL revisado somente após confirmar backup e ambiente.

Não altera API, frontend, snapshot ou banco.
