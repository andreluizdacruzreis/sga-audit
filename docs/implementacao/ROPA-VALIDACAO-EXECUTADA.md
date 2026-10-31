# Verificações executadas no ambiente de preparação

**Passou:** parse de arquivos SAP UI5 XML existentes, parse de `manifest.json`, verificação de sintaxe `node --check` nos JS alterados, teste com Node.js de permissões e transformação de categorias (`tests/RopaChecks/frontend.cjs`).

**Não executados aqui:** `dotnet restore`, `dotnet build`, execução dos testes C# de regras, `npm ci` e build SAP UI5, migração EF Core em PostgreSQL, testes end-to-end HTTP/autorização, deploy na Azure. O ambiente de preparação não tinha SDK .NET nem acesso a serviços Azure. O primeiro `dotnet build` na máquina do usuário e o CI são **portões obrigatórios**.

**Segurança:** o pacote contém apenas arquivos-fonte; não incluir tokens, configurações locais, chaves ou arquivos .env. Antes de qualquer push, executar Gitleaks na árvore alterada e conferir as diferenças no Git.
