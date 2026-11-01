# SGA 1.39.1-rc.1 — Correção de navegação LGPD / ROPA

## Diagnóstico
Na versão 1.39, `Ropa.view.xml` possuía quatro ocorrências de agregação XML de `sap.ui.layout.Grid` com `<content>` no namespace `sap.m`, em vez de `<grid:content>`. O SAP UI5 exige que a agregação use o mesmo namespace do controle pai. Isso pode causar falha ao instanciar a tela ROPA; o hash da rota muda mas a tela anterior (dashboard) permanece.

## Correções
- `Ropa.view.xml`: altera **somente** as quatro agregações para `<grid:content>`.
- Painel: botão **Cadastrar tratamento** visível na barra superior; orientação e botão na tela vazia.
- Navegação: `#/privacy/ropa?action=new` abre o formulário de novo registro após carregar as listas de apoio.
- Ajusta o rótulo "Escopo de acesso" para evitar `LABEL_COLON` em algumas localizações.
- Atualiza versão para 1.39.1-rc.1 e inclui teste estático de regressão.

## Instalação
Este ZIP deve ser aplicado sobre o projeto local **1.39.0-rc.1**. Não substitui o projeto inteiro. Faça backup ou cópia isolada antes de sobrescrever os arquivos.

## Validação
```powershell
cd C:\projetos\SGA_LGPD
node .\tests\RopaChecks\rota_e_xml_1391.cjs
cd .\frontend
npm run build
```
Depois gere o pacote via script habitual e publique **somente no slot homolog**. Verifique navegador: no dashboard clique em **Cadastrar tratamento**; o inventário deve carregar com o formulário aberto. Faça um teste de salvar rascunho e atualizar indicadores.

## Segurança
Nenhum endpoint, migração, permissão ou banco foi alterado. Não execute migration por causa deste pacote. Este hotfix foi preparado com base nos fontes da versão 1.39 enviados anteriormente; se já tiver aplicado a versão 1.40 localmente, **não sobrescreva** com esse ZIP, para não regredir arquivos da versão 1.40. Solicite adaptação para a base 1.40.
